using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Runs one held job from its claim to its end (04 §4): it prepares the package, says the worker starts, starts it, reports its progress, renews its lease, stops it when asked and writes how it ended to the outbox.
    /// <para>Lease and resume-limit arithmetic is done on the monotonic clock only (16 §7): the worker is kept while the server cannot be reached, until the server can no longer take the job back.</para>
    /// <para>The methods are thread-safe. One request of the job is in flight at a time, apart from an <c>abandon</c>, which never waits behind another one.</para>
    /// </summary>
    public class NodeJobSupervisor : IDisposable
    {
        // The lines a job may queue while its reports do not get through.
        private const int QueuedLogLines = 200;

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;

        private readonly Lock @lock = new();

        private readonly LinkedList<string> logLines = new();

        private readonly NodeJobChannel nodeJobChannel;

        private readonly NodeJobStore nodeJobStore;

        private readonly NodeJobToken nodeJobToken;

        private readonly INodeMachine nodeMachine;

        private readonly NodeOutboxStore nodeOutboxStore;

        private readonly INodeWorkerHost nodeWorkerHost;

        private readonly TimeProvider timeProvider;

        private readonly CancellationTokenSource cancellationTokenSource_Prepare = new();

        private long? abandonedAt;

        private long cancelAt;

        private NodeJobReason cancelReason;

        private string? checkpointJson;

        private long? checkpointSentAt;

        private int checkpointSeq;


        private long? current;

        // Raised by every abandon: the answer of a request sent before it says nothing anymore.
        private int epoch;

        private long failedAt;

        private int failures;

        private long? heldAt;

        private bool isDirty;

        private bool isEnded;

        private bool isHandBack;

        private bool isInterrupted;

        private bool isKilled;

        private bool isLogBroken;

        private bool isLost;

        private bool isPrepared;

        private bool isResumePending;

        private bool isStartAccepted;

        private bool isStopped;

        private long killedAt;

        private string? message;

        private NodeJobClaimResult nodeJobClaimResult;

        private INodeWorker? nodeWorker;

        private long renewedAt;

        private long reportedAt;

        private int seq;

        private TaskCompletionSource taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private Task<NodeWorkerOutcome?>? task_Prepare;

        private Task? task_Request;

        private Task<INodeWorker?>? task_Start;

        private long? total;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobSupervisor"/> class.
        /// </summary>
        /// <param name="nodeWorkerHost">The part that runs packages.</param>
        /// <param name="nodeJobChannel">The requests to the server.</param>
        /// <param name="nodeMachine">The computer, for the live load of the reports.</param>
        /// <param name="nodeJobStore">The journal of the held jobs.</param>
        /// <param name="nodeOutboxStore">The waiting final transitions.</param>
        /// <param name="nodeJobClaimResult">The claimed job.</param>
        /// <param name="leaseTimestamp">The timestamp of the clock at which the claim or the resume was sent.</param>
        /// <param name="isResumed">Whether the worker continues a job that was interrupted, which is said at its first report.</param>
        /// <param name="timeProvider">The clock.</param>
        /// <param name="delayAsync">How to wait between two looks.</param>
        public NodeJobSupervisor(
            INodeWorkerHost nodeWorkerHost,
            NodeJobChannel nodeJobChannel,
            INodeMachine nodeMachine,
            NodeJobStore nodeJobStore,
            NodeOutboxStore nodeOutboxStore,
            NodeJobClaimResult nodeJobClaimResult,
            long leaseTimestamp,
            bool isResumed,
            TimeProvider timeProvider,
            Func<TimeSpan, CancellationToken, Task> delayAsync)
        {
            this.nodeWorkerHost = nodeWorkerHost;
            this.nodeJobChannel = nodeJobChannel;
            this.nodeMachine = nodeMachine;
            this.nodeJobStore = nodeJobStore;
            this.nodeOutboxStore = nodeOutboxStore;
            this.nodeJobClaimResult = nodeJobClaimResult;
            nodeJobToken = new NodeJobToken(nodeJobClaimResult.JobToken);
            this.timeProvider = timeProvider;
            this.delayAsync = delayAsync;

            renewedAt = leaseTimestamp;
            reportedAt = leaseTimestamp;
            checkpointSeq = nodeJobClaimResult.CheckpointSeq;
            isResumePending = isResumed;
        }

        /// <summary>
        /// Occurs when what the window shows about the job changed. It is raised on any thread.
        /// </summary>
        public event EventHandler? Changed;

        /// <summary>
        /// Occurs when the job was taken up again after a restart, a sleep or a lost connection, with the text that says so. It is raised on any thread.
        /// </summary>
        public event EventHandler<string>? Resumed;

        /// <summary>
        /// Gets the claim that holds the job now.
        /// </summary>
        public Guid ClaimId
        {
            get
            {
                lock (@lock)
                {
                    return nodeJobClaimResult.ClaimId;
                }
            }
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId => nodeJobClaimResult.JobId;

        /// <summary>
        /// Gets the claimed job.
        /// </summary>
        public NodeJobClaimResult NodeJobClaimResult
        {
            get
            {
                lock (@lock)
                {
                    return nodeJobClaimResult;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the running worker uses the graphics processor.
        /// </summary>
        public bool UsesGpu
        {
            get
            {
                lock (@lock)
                {
                    return nodeWorker?.UsesGpu == true;
                }
            }
        }

        /// <summary>
        /// Gets whether the job has given its result and only its outputs are still taken.
        /// </summary>
        public bool IsCollecting
        {
            get
            {
                lock (@lock)
                {
                    return nodeWorker?.IsCollecting == true;
                }
            }
        }

        /// <summary>
        /// Gets whether the package lets the job run on battery. A job whose worker did not start yet says true.
        /// </summary>
        public bool AllowOnBattery
        {
            get
            {
                lock (@lock)
                {
                    return nodeWorker?.AllowOnBattery != false;
                }
            }
        }

        /// <summary>
        /// Stops the job because it was canceled: the worker gets 10 seconds to stop by itself, then it is killed; an operator's stop kills at once.
        /// </summary>
        /// <param name="nodeJobReason">Why the job is canceled.</param>
        public void Cancel(NodeJobReason nodeJobReason)
        {
            Stop(nodeJobReason, false);
        }

        /// <summary>
        /// Gives the job back to the queue at the machine: the worker is stopped, its newest checkpoint is reported and the job is abandoned with <see cref="NodeJobReason.HandedBack"/>.
        /// </summary>
        public void HandBack()
        {
            Stop(NodeJobReason.HandedBack, true);
        }

        /// <summary>
        /// Releases what the supervisor holds, after <see cref="RunAsync"/> ended.
        /// </summary>
        public void Dispose()
        {
            cancellationTokenSource_Prepare.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Ends the job without a report, because this machine was removed: the worker is killed and the job forgotten.
        /// </summary>
        public void Drop()
        {
            INodeWorker? nodeWorker_Temp;
            lock (@lock)
            {
                isStopped = true;
                epoch++;
                nodeWorker_Temp = nodeWorker;
                Signal();
            }

            Kill(nodeWorker_Temp);
            CancelPrepare();
            nodeJobStore.Release(JobId);
        }

        /// <summary>
        /// Gets the job as the window and the tray show it now.
        /// </summary>
        /// <returns>The description.</returns>
        public NodeJobInfo Info()
        {
            lock (@lock)
            {
                NodeJobOwner? nodeJobOwner = nodeJobClaimResult.JobOwner;
                bool isStopping = cancelReason != NodeJobReason.Undefined;
                bool isOffline = isInterrupted || failures > 0;

                return new NodeJobInfo(
                    nodeJobClaimResult.JobId,
                    Query.JobName(nodeJobClaimResult),
                    current,
                    total,
                    message,
                    nodeJobOwner?.MaskedEmail,
                    nodeJobOwner is not null && !nodeJobOwner.IsNodeOwner,
                    nodeJobClaimResult.Execution?.Idempotent == true && !isStopping,
                    isOffline,
                    isStopping)
                {
                    NodeSandboxMode = nodeWorker?.NodeSandboxMode ?? NodeSandboxMode.Undefined,
                    TimeLeft = isOffline ? TimeLeft() : null
                };
            }
        }

        /// <summary>
        /// Gives the job up for now with <c>abandon</c>, which is waited for at most 2 seconds. Without a live worker the worker is killed, the job stays in the journal and this supervisor ends; with one it stays frozen until <see cref="Wake"/> or the next renewal.
        /// </summary>
        /// <param name="nodeJobReason">Why the job is given up.</param>
        /// <param name="workerAlive">Whether the worker is kept, as before sleep.</param>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>A task that ends when the worker is killed or the answer arrived.</returns>
        public async Task InterruptAsync(NodeJobReason nodeJobReason, bool workerAlive, CancellationToken cancellationToken = default)
        {
            Guid claimId;
            INodeWorker? nodeWorker_Temp;
            lock (@lock)
            {
                // A finished job is delivered, not given up.
                if (isEnded || isStopped || nodeWorker?.Completion.IsCompleted == true)
                {
                    return;
                }

                epoch++;
                abandonedAt = timeProvider.GetTimestamp();
                heldAt = abandonedAt;
                isInterrupted = true;
                isStopped = !workerAlive;
                claimId = nodeJobClaimResult.ClaimId;
                nodeWorker_Temp = nodeWorker;
                Signal();
            }

            if (!workerAlive)
            {
                CancelPrepare();
            }

            NodeWebAPIResult<NodeJobStateResult>? nodeWebAPIResult = null;

            using CancellationTokenSource cancellationTokenSource_Timeout = new(Timing.Abandon, timeProvider);
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationTokenSource_Timeout.Token);
            try
            {
                NodeJobAbandonRequest nodeJobAbandonRequest = new(claimId, nodeJobReason, workerAlive, null);

                nodeWebAPIResult = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.AbandonJobAsync(JobId, nodeJobAbandonRequest, token, cancellationToken_Request), cancellationTokenSource.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
            {
                // The lease expiry gets the job to the same state.
            }
            finally
            {
                if (!workerAlive)
                {
                    Kill(nodeWorker_Temp);
                }

                Changed?.Invoke(this, EventArgs.Empty);
            }

            if (!workerAlive && nodeWebAPIResult is not null)
            {
                bool isGone = nodeWebAPIResult.StatusCode is 404 or 409 || (nodeWebAPIResult.IsSuccess && nodeWebAPIResult.Value!.Status is NodeJobStatus.Expired or NodeJobStatus.Canceled or NodeJobStatus.Failed or NodeJobStatus.Succeeded or NodeJobStatus.Queued);
                if (isGone)
                {
                    nodeJobStore.Release(JobId, claimId);
                }
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: job {JobId} was given up ({Reason}, status {Status})", nameof(NodeJobSupervisor), JobId, nodeJobReason, nodeWebAPIResult?.StatusCode ?? 0);
        }

        /// <summary>
        /// Runs the job until it ends, is given up or the token is cancelled. The worker is disposed at the end.
        /// </summary>
        /// <param name="cancellationToken">The token that ends the job with the tray.</param>
        /// <returns>A task that ends with the job.</returns>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (!cancellationTokenSource_Prepare.IsCancellationRequested)
                {
                    task_Prepare = Task.Run(() => PrepareAsync(cancellationTokenSource_Prepare.Token), CancellationToken.None);
                    Watch(task_Prepare);
                }

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    Task task_Signal = NextSignal();

                    await StepAsync(cancellationToken).ConfigureAwait(false);
                    if (isEnded)
                    {
                        break;
                    }

                    using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    Task task_Delay = delayAsync(Timing.JobTick, cancellationTokenSource.Token);
                    await Task.WhenAny(task_Signal, task_Delay).ConfigureAwait(false);
                    await cancellationTokenSource.CancelAsync().ConfigureAwait(false);
                }
            }
            finally
            {
                lock (@lock)
                {
                    isEnded = true;
                }

                await cancellationTokenSource_Prepare.CancelAsync().ConfigureAwait(false);

                // A preparation that was still writing when the job was released kept its files from being deleted.
                if (task_Prepare is not null)
                {
                    _ = task_Prepare.ContinueWith(_ => nodeJobStore.DeleteReleased(JobId), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
                }

                // A worker whose start was still running is ended too.
                if (nodeWorker is null && task_Start is not null)
                {
                    _ = task_Start.ContinueWith(x => x.Result?.Dispose(), CancellationToken.None, TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.Default);
                }

                // A tray that stops does not leave a worker behind.
                Kill(nodeWorker);
                nodeWorker?.Dispose();
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Says that the computer woke up or the connection is back: an interrupted job is resumed at once.
        /// </summary>
        public void Wake()
        {
            lock (@lock)
            {
                heldAt = null;
                failures = 0;
                Signal();
            }
        }

        private static void Kill(INodeWorker? nodeWorker_Kill)
        {
            if (nodeWorker_Kill is null || nodeWorker_Kill.Completion.IsCompleted)
            {
                return;
            }

            try
            {
                nodeWorker_Kill.Kill();
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: a worker could not be killed", nameof(NodeJobSupervisor));
            }
        }

        // Ends what still prepares or starts; after the job ended there is nothing left to end.
        private void CancelPrepare()
        {
            try
            {
                cancellationTokenSource_Prepare.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
        }

        // Puts back lines whose report did not get through, the oldest first.
        private void Requeue(List<string> lines)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                logLines.AddFirst(lines[i]);
            }

            while (logLines.Count > QueuedLogLines)
            {
                logLines.RemoveFirst();
            }
        }

        private void Fail()
        {
            failures++;
            failedAt = timeProvider.GetTimestamp();
        }

        private TimeSpan Elapsed(long timestamp)
        {
            return timeProvider.GetElapsedTime(timestamp);
        }

        // Ends the supervisor with what the outbox gets; false when it could not be written and is tried again.
        private bool End(NodeOutboxEntry nodeOutboxEntry)
        {
            if (!nodeOutboxStore.Write(nodeOutboxEntry))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the end of job {JobId} could not be written to the outbox", nameof(NodeJobSupervisor), JobId);
                return false;
            }

            lock (@lock)
            {
                isEnded = true;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: job {JobId} ended ({Kind}, {Reason})", nameof(NodeJobSupervisor), JobId, nodeOutboxEntry.Kind, nodeOutboxEntry.Reason);

            return true;
        }

        private async Task FinishAsync(NodeWorkerOutcome? nodeWorkerOutcome, CancellationToken cancellationToken)
        {
            // A finished result goes to the disk before anything is waited for: an exit cannot lose it, and the server takes it from any claim of the job.
            if (nodeWorkerOutcome?.Kind == NodeOutboxKind.Complete)
            {
                Guid claimId_Finished;
                bool isWanted;
                lock (@lock)
                {
                    claimId_Finished = nodeJobClaimResult.ClaimId;
                    isWanted = cancelReason is not (NodeJobReason.StoppedByOperator or NodeJobReason.CompletedElsewhere);
                }

                if (isWanted)
                {
                    if (End(Create.NodeOutboxEntry(JobId, claimId_Finished, nodeWorkerOutcome, timeProvider.GetUtcNow())) && task_Request is not null)
                    {
                        await task_Request.ConfigureAwait(false);
                    }

                    return;
                }
            }

            if (task_Request is not null)
            {
                await task_Request.ConfigureAwait(false);
            }

            Guid claimId;
            NodeJobReason nodeJobReason;
            bool handBack;
            lock (@lock)
            {
                // A killed worker says nothing worth reporting; a result it finished first is still delivered.
                if (isStopped && nodeWorkerOutcome?.Kind != NodeOutboxKind.Complete)
                {
                    return;
                }

                claimId = nodeJobClaimResult.ClaimId;
                nodeJobReason = cancelReason;
                handBack = isHandBack;
            }

            if (nodeJobReason == NodeJobReason.CompletedElsewhere)
            {
                // Another claim delivered the result: there is nothing to report.
                nodeOutboxStore.DiscardOutputs(JobId);
                nodeJobStore.Release(JobId, claimId);
                lock (@lock)
                {
                    isEnded = true;
                }

                return;
            }

            DateTimeOffset now = timeProvider.GetUtcNow();

            // A finished result is delivered even when the job was being stopped; only an operator's stop refuses it.
            bool isCanceled = nodeJobReason != NodeJobReason.Undefined && !(nodeWorkerOutcome?.Kind == NodeOutboxKind.Complete && nodeJobReason != NodeJobReason.StoppedByOperator);
            if (!isCanceled)
            {
                End(Create.NodeOutboxEntry(JobId, claimId, nodeWorkerOutcome, now));
                return;
            }

            if (nodeJobReason == NodeJobReason.HandedBack)
            {
                // The newest checkpoint goes with the job (15 §5.1); a report too soon after the last one is repeated.
                for (int i = 0; i < 3; i++)
                {
                    NodeWebAPIResult<NodeJobProgressResult>? nodeWebAPIResult = await ReportAsync(cancellationToken).ConfigureAwait(false);
                    if (nodeWebAPIResult is null || nodeWebAPIResult.StatusCode != 429)
                    {
                        break;
                    }

                    await delayAsync(DiGi.Node.Constants.Duration.Progress, cancellationToken).ConfigureAwait(false);
                }
            }

            End(new NodeOutboxEntry(JobId, claimId, handBack ? NodeOutboxKind.Abandon : NodeOutboxKind.Canceled, nodeJobReason, null, null, null, nodeWorkerOutcome?.Measures, now));
        }

        // Whether the next request of the job is due.
        private bool IsRequestDue()
        {
            if (heldAt is long heldAt_Value && Elapsed(heldAt_Value) < Timing.LeaseRenewal)
            {
                return false;
            }

            if (failures > 0)
            {
                return Elapsed(failedAt) >= Query.RetryDelay(failures, Timing.FirstOutboxRetry, Timing.LeaseRenewal);
            }

            if (isInterrupted)
            {
                return true;
            }

            TimeSpan since = Elapsed(reportedAt);

            return since >= Timing.LeaseRenewal || (isDirty && since >= Timing.Progress);
        }

        private Task NextSignal()
        {
            lock (@lock)
            {
                if (taskCompletionSource.Task.IsCompleted)
                {
                    taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
                }

                return taskCompletionSource.Task;
            }
        }

        private void OnReported(object? sender, NodeWorkerReport nodeWorkerReport)
        {
            List<string> lines_Taken = [];
            string? text_Resumed = null;
            lock (@lock)
            {
                current = nodeWorkerReport.Current ?? current;
                total = nodeWorkerReport.Total ?? total;
                message = nodeWorkerReport.Message ?? message;

                if (nodeWorkerReport.LogLines is List<string> lines)
                {
                    foreach (string line in lines)
                    {
                        if (line is not null)
                        {
                            string line_Taken = line.Length <= DiGi.Node.Constants.Limit.LogLineLength ? line : line[..DiGi.Node.Constants.Limit.LogLineLength];
                            logLines.AddLast(line_Taken);
                            lines_Taken.Add(line_Taken);
                        }
                    }

                    while (logLines.Count > QueuedLogLines)
                    {
                        logLines.RemoveFirst();
                    }
                }

                if (nodeWorkerReport.CheckpointJson is string text)
                {
                    if (Encoding.UTF8.GetByteCount(text) <= DiGi.Node.Constants.Limit.CheckpointJsonBytes)
                    {
                        checkpointJson = text;
                    }
                    else
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a checkpoint of job {JobId} is over 256 KiB and is dropped", nameof(NodeJobSupervisor), JobId);
                    }
                }

                isDirty = true;

                if (isResumePending && total > 0 && current is long current_Value && total is long total_Value)
                {
                    isResumePending = false;
                    text_Resumed = string.Format(CultureInfo.CurrentCulture, "Resumed '{0}' from {1} %", Query.JobName(nodeJobClaimResult), (int)Math.Clamp(current_Value * 100.0 / total_Value, 0, 100));
                }

                Signal();
            }

            if (lines_Taken.Count > 0)
            {
                WriteLog(lines_Taken);
            }

            if (text_Resumed is not null)
            {
                Resumed?.Invoke(this, text_Resumed);
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        private async Task<NodeWorkerOutcome?> PrepareAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await nodeWorkerHost.PrepareAsync(NodeJobClaimResult, nodeJobStore.JobDirectory(JobId), nodeJobToken, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the package of job {JobId} could not be prepared", nameof(NodeJobSupervisor), JobId);
                return new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.Crash, null, exception.GetType().Name, "The package could not be prepared.", null);
            }
        }

        // One report: progress and the lease renewal. Null when there was no answer to act on.
        private async Task<NodeWebAPIResult<NodeJobProgressResult>?> ReportAsync(CancellationToken cancellationToken)
        {
            List<string> lines = [];
            NodeJobProgressRequest nodeJobProgressRequest;
            string? checkpoint = null;
            int epoch_Sent;

            int? cpu = nodeMachine.CpuPercent();
            int? availableMemoryMiB = nodeMachine.AvailableMemoryMiB();

            lock (@lock)
            {
                while (lines.Count < DiGi.Node.Constants.Limit.ProgressLogLines && logLines.First is LinkedListNode<string> linkedListNode)
                {
                    lines.Add(linkedListNode.Value);
                    logLines.RemoveFirst();
                }

                // A job that waits for its worker to stop is never held back with its last checkpoint.
                if (checkpointJson is not null && (cancelReason == NodeJobReason.HandedBack || checkpointSentAt is not long sentAt_Checkpoint || Elapsed(sentAt_Checkpoint) >= Timing.Checkpoint))
                {
                    checkpoint = checkpointJson;
                    checkpointSeq++;
                }

                nodeJobProgressRequest = new NodeJobProgressRequest(nodeJobClaimResult.ClaimId, ++seq, current, total, message, lines, checkpoint, checkpointSeq, cpu, availableMemoryMiB);
                isDirty = logLines.Count > 0;
                epoch_Sent = epoch;
            }

            long sentAt = timeProvider.GetTimestamp();

            NodeWebAPIResult<NodeJobProgressResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ProgressJobAsync(JobId, nodeJobProgressRequest, token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

            lock (@lock)
            {
                if (epoch != epoch_Sent)
                {
                    return null;
                }

                reportedAt = timeProvider.GetTimestamp();

                if (result.IsSuccess)
                {
                    failures = 0;
                    heldAt = null;
                    renewedAt = sentAt;
                    nodeJobToken.Set(result.Value!.JobToken);

                    if (checkpoint is not null)
                    {
                        checkpointSentAt = reportedAt;
                        if (ReferenceEquals(checkpointJson, checkpoint))
                        {
                            checkpointJson = null;
                        }
                    }
                }
                else
                {
                    Requeue(lines);
                    isDirty = true;

                    if (result.StatusCode is not (404 or 409 or 429))
                    {
                        Fail();
                    }
                }
            }

            if (result.IsSuccess && result.Value!.Cancel)
            {
                Cancel(result.Value.Reason);
            }

            Changed?.Invoke(this, EventArgs.Empty);

            return result;
        }

        // The lease renewal: a report, or a resume once the server holds the job as interrupted.
        private async Task RenewAsync(CancellationToken cancellationToken)
        {
            bool resume;
            lock (@lock)
            {
                resume = isInterrupted;
            }

            if (!resume)
            {
                NodeWebAPIResult<NodeJobProgressResult>? nodeWebAPIResult = await ReportAsync(cancellationToken).ConfigureAwait(false);
                if (nodeWebAPIResult is null || nodeWebAPIResult.StatusCode is not (404 or 409))
                {
                    return;
                }

                lock (@lock)
                {
                    isInterrupted = true;
                }
            }

            await ResumeAsync(cancellationToken).ConfigureAwait(false);
        }

        // Takes the job back with the live worker (16 §7).
        private async Task ResumeAsync(CancellationToken cancellationToken)
        {
            Guid claimId;
            int epoch_Sent;
            lock (@lock)
            {
                claimId = nodeJobClaimResult.ClaimId;
                epoch_Sent = epoch;
            }

            long sentAt = timeProvider.GetTimestamp();

            NodeWebAPIResult<NodeJobResumeResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ResumeJobAsync(JobId, new NodeJobResumeRequest(claimId, true), token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

            NodeJobClaimResult? nodeJobClaimResult_Resumed = null;
            string? text_Resumed = null;
            lock (@lock)
            {
                if (epoch != epoch_Sent || isEnded)
                {
                    return;
                }

                if (result.IsSuccess)
                {
                    nodeJobClaimResult = Create.NodeJobClaimResult(nodeJobClaimResult, result.Value)!;
                    nodeJobClaimResult_Resumed = nodeJobClaimResult;
                    nodeJobToken.Set(nodeJobClaimResult.JobToken);

                    isInterrupted = false;
                    abandonedAt = null;
                    heldAt = null;
                    failures = 0;
                    renewedAt = sentAt;
                    reportedAt = timeProvider.GetTimestamp();

                    int? percent = current is long current_Value && total is long total_Value && total_Value > 0 ? (int)Math.Clamp(current_Value * 100.0 / total_Value, 0, 100) : null;
                    text_Resumed = percent is null ? string.Format(CultureInfo.CurrentCulture, "Resumed '{0}'", Query.JobName(nodeJobClaimResult)) : string.Format(CultureInfo.CurrentCulture, "Resumed '{0}' from {1} %", Query.JobName(nodeJobClaimResult), percent);
                }
                else if (result.StatusCode is not (404 or 409))
                {
                    Fail();
                }
            }

            if (nodeJobClaimResult_Resumed is not null)
            {
                nodeJobStore.Write(new NodeJournalEntry(JobId, nodeJobClaimResult_Resumed.ClaimId, nodeJobClaimResult_Resumed.Package?.Sha256, nodeJobStore.JobDirectory(JobId), timeProvider.GetUtcNow(), nodeJobClaimResult_Resumed.LeaseSeconds, nodeJobClaimResult_Resumed.ResumeLimitSeconds), nodeJobClaimResult_Resumed);
                Resumed?.Invoke(this, text_Resumed!);
            }
            else if (result.StatusCode is 404 or 409)
            {
                // A job that waits for its worker to stop cannot be resumed; the progress route says so.
                NodeWebAPIResult<NodeJobProgressResult>? nodeWebAPIResult = await ReportAsync(cancellationToken).ConfigureAwait(false);
                if (nodeWebAPIResult is not null && nodeWebAPIResult.StatusCode is 404 or 409)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: job {JobId} is no longer held by this machine (status {Status})", nameof(NodeJobSupervisor), JobId, nodeWebAPIResult.StatusCode);
                    lock (@lock)
                    {
                        isLost = true;
                    }
                }
                else if (nodeWebAPIResult is { IsSuccess: true })
                {
                    lock (@lock)
                    {
                        isInterrupted = false;
                    }
                }
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void Signal()
        {
            lock (@lock)
            {
                taskCompletionSource.TrySetResult();
            }
        }

        // The start route (04 §4): claimed → running, once the package is ready.
        private async Task StartRequestAsync(CancellationToken cancellationToken)
        {
            Guid claimId;
            int epoch_Sent;
            lock (@lock)
            {
                claimId = nodeJobClaimResult.ClaimId;
                epoch_Sent = epoch;
            }

            long sentAt = timeProvider.GetTimestamp();

            NodeWebAPIResult<NodeJobStateResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.StartJobAsync(JobId, new NodeJobRequest(claimId), token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

            NodeJobReason? nodeJobReason = null;
            lock (@lock)
            {
                if (epoch != epoch_Sent)
                {
                    return;
                }

                if (result.IsSuccess)
                {
                    failures = 0;
                    renewedAt = sentAt;

                    if (result.Value!.Status == NodeJobStatus.CancelRequested)
                    {
                        nodeJobReason = result.Value.Reason;
                    }
                    else
                    {
                        isStartAccepted = true;
                    }
                }
                else if (result.StatusCode is 404 or 409)
                {
                    isInterrupted = true;
                }
                else
                {
                    Fail();
                }
            }

            if (nodeJobReason is NodeJobReason nodeJobReason_Value)
            {
                Cancel(nodeJobReason_Value);
            }
        }

        private async Task<INodeWorker?> StartWorkerAsync(CancellationToken cancellationToken)
        {
            NodeJobClaimResult nodeJobClaimResult_Temp = NodeJobClaimResult;

            try
            {
                return await nodeWorkerHost.StartAsync(nodeJobClaimResult_Temp, nodeJobStore.JobDirectory(JobId), nodeJobClaimResult_Temp.CheckpointJson, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the worker of job {JobId} could not be started", nameof(NodeJobSupervisor), JobId);
                return null;
            }
        }

        // One look at the job: what ended is finished, what is due is started. No request is waited for here.
        private async Task StepAsync(CancellationToken cancellationToken)
        {
            bool isCompleted = nodeWorker?.Completion.IsCompleted == true;

            bool isExpired;
            lock (@lock)
            {
                if (isStopped && !(isCompleted && nodeWorker!.Completion is { IsCompletedSuccessfully: true, Result.Kind: NodeOutboxKind.Complete }))
                {
                    isEnded = true;
                    return;
                }

                isExpired = TimeLeft() <= TimeSpan.Zero;
            }

            if (!isCompleted && (isExpired || isLost))
            {
                Kill(nodeWorker);
                CancelPrepare();
                nodeJobStore.Release(JobId, ClaimId);

                lock (@lock)
                {
                    isEnded = true;
                }

                return;
            }

            if (isCompleted)
            {
                Task<NodeWorkerOutcome> task_Completion = nodeWorker!.Completion;
                await FinishAsync(task_Completion.IsCompletedSuccessfully ? task_Completion.Result : null, cancellationToken).ConfigureAwait(false);
                return;
            }

            if (cancelReason != NodeJobReason.Undefined)
            {
                if (nodeWorker is null)
                {
                    // Nothing runs, unless a start is still on its way.
                    if (task_Start is null || task_Start.IsCompleted)
                    {
                        await Attach().ConfigureAwait(false);
                        if (nodeWorker is null)
                        {
                            await FinishAsync(null, cancellationToken).ConfigureAwait(false);
                            return;
                        }
                    }
                }
                else if (!isKilled && Elapsed(cancelAt) >= Timing.CancelGrace && (!nodeWorker.IsCollecting || cancelReason == NodeJobReason.AtMachine))
                {
                    // A finished result is delivered, so its outputs get the time they need; the person at the machine is not kept waiting.
                    isKilled = true;
                    killedAt = timeProvider.GetTimestamp();
                    Kill(nodeWorker);
                }
                else if (isKilled && Elapsed(killedAt) >= Timing.CancelGrace)
                {
                    // A killed worker that never says it ended.
                    await FinishAsync(null, cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
            else
            {
                if (!isPrepared && task_Prepare?.IsCompletedSuccessfully == true)
                {
                    if (task_Prepare.Result is NodeWorkerOutcome nodeWorkerOutcome)
                    {
                        await FinishAsync(nodeWorkerOutcome, cancellationToken).ConfigureAwait(false);
                        return;
                    }

                    isPrepared = true;
                }

                if (isStartAccepted && task_Start is null)
                {
                    task_Start = Task.Run(() => StartWorkerAsync(cancellationTokenSource_Prepare.Token), CancellationToken.None);
                    Watch(task_Start);
                }

                if (nodeWorker is null && task_Start?.IsCompleted == true)
                {
                    await Attach().ConfigureAwait(false);
                    if (nodeWorker is null && cancelReason == NodeJobReason.Undefined)
                    {
                        await FinishAsync(new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.Crash, null, "WorkerStart", "The worker could not be started.", null), cancellationToken).ConfigureAwait(false);
                        return;
                    }
                }
            }

            if (task_Request?.IsCompleted == false)
            {
                return;
            }

            bool isStartDue;
            bool isRenewalDue;
            lock (@lock)
            {
                isStartDue = isPrepared && !isStartAccepted && !isInterrupted && cancelReason == NodeJobReason.Undefined && (failures == 0 || IsRequestDue());
                isRenewalDue = !isStartDue && IsRequestDue();
            }

            if (isStartDue || isRenewalDue)
            {
                task_Request = Task.Run(() => isStartDue ? StartRequestAsync(cancellationToken) : RenewAsync(cancellationToken), cancellationToken);
                Watch(task_Request);
            }
        }

        // Takes the worker of an ended start.
        private async Task Attach()
        {
            if (nodeWorker is not null || task_Start is null || !task_Start.IsCompletedSuccessfully || await task_Start.ConfigureAwait(false) is not INodeWorker nodeWorker_New)
            {
                return;
            }

            NodeJobReason nodeJobReason;
            string? text_Sandbox = Query.SandboxText(nodeWorker_New.NodeSandboxMode);
            lock (@lock)
            {
                nodeWorker = nodeWorker_New;
                nodeJobReason = cancelReason;

                if (text_Sandbox is not null)
                {
                    logLines.AddLast(text_Sandbox);
                    isDirty = true;
                }
            }

            if (text_Sandbox is not null)
            {
                WriteLog([text_Sandbox]);
            }

            // After the first line of the log.
            nodeWorker_New.Reported += OnReported;

            Watch(nodeWorker_New.Completion);

            if (nodeJobReason == NodeJobReason.StoppedByOperator)
            {
                Kill(nodeWorker_New);
            }
            else if (nodeJobReason != NodeJobReason.Undefined)
            {
                nodeWorker_New.Cancel();
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void Stop(NodeJobReason nodeJobReason, bool handBack)
        {
            INodeWorker? nodeWorker_Temp;
            lock (@lock)
            {
                // The first reason counts; only an operator's stop overrides it.
                if (isEnded || isStopped || (cancelReason != NodeJobReason.Undefined && (nodeJobReason != NodeJobReason.StoppedByOperator || cancelReason == nodeJobReason)))
                {
                    return;
                }

                cancelReason = nodeJobReason;
                isHandBack = handBack;
                cancelAt = timeProvider.GetTimestamp();
                nodeWorker_Temp = nodeWorker;
            }

            CancelPrepare();

            if (nodeJobReason == NodeJobReason.StoppedByOperator)
            {
                Kill(nodeWorker_Temp);
            }
            else
            {
                nodeWorker_Temp?.Cancel();
            }

            Signal();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        // How long the job may go on without the server; past this no server can take it back anymore (16 §7). Called under the lock.
        private TimeSpan TimeLeft()
        {
            TimeSpan resumeLimit = TimeSpan.FromSeconds(nodeJobClaimResult.ResumeLimitSeconds > 0 ? nodeJobClaimResult.ResumeLimitSeconds : 86400);
            TimeSpan lease = nodeJobClaimResult.LeaseSeconds > 0 ? TimeSpan.FromSeconds(nodeJobClaimResult.LeaseSeconds) : DiGi.Node.Constants.Duration.Lease;

            TimeSpan result = lease + resumeLimit - Elapsed(renewedAt);
            if (abandonedAt is long abandonedAt_Value && resumeLimit - Elapsed(abandonedAt_Value) < result)
            {
                result = resumeLimit - Elapsed(abandonedAt_Value);
            }

            return result < TimeSpan.Zero ? TimeSpan.Zero : result;
        }

        // The local copy of the log (08 §7), beside the folder the job can write to. One failure ends it: the server has the log too.
        private void WriteLog(IEnumerable<string> lines)
        {
            if (!isLogBroken)
            {
                isLogBroken = !Modify.TryAppendJobLog(Path.Combine(nodeJobStore.JobDirectory(JobId), FileName.JobLog), lines, timeProvider.GetUtcNow());
            }
        }

        // Wakes the loop when the task ends, and observes its failure.
        private void Watch(Task task)
        {
            _ = task.ContinueWith(
                x =>
                {
                    if (x.Exception is AggregateException aggregateException)
                    {
                        Serilog.Modify.Log(aggregateException, "{Type}: a task of job {JobId} failed", nameof(NodeJobSupervisor), JobId);
                    }

                    Signal();
                },
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }
    }
}
