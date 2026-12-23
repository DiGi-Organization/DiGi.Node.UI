using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The jobs of this machine: it claims them, supervises several at once, keeps their journal and outbox, takes them back after a restart and interrupts them when the machine asks for it.
    /// <para><see cref="RunAsync"/> calls <see cref="TickAsync"/> about every second. The methods are thread-safe and the events are raised on any thread. The delay is used between two looks, so a replacement must not end at once.</para>
    /// <para>Without a host of workers it claims nothing and runs nothing.</para>
    /// </summary>
    public class NodeJobManager : IDisposable
    {
        private readonly CancellationTokenSource cancellationTokenSource = new();

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;

        private readonly Func<NodeSettingOptions> func_NodeSettingOptions;

        // Why an interrupted job was given up, for the conditions of its resume.
        private readonly Dictionary<Guid, NodeJobReason> interrupts = [];

        private readonly Lock @lock = new();

        // The interrupted jobs whose package forbids battery: they wait for mains power whatever the settings say.
        private readonly HashSet<Guid> mainsOnly = [];

        private readonly NodeJobChannel nodeJobChannel;

        private readonly NodeJobStore nodeJobStore;

        private readonly INodeMachine nodeMachine;

        private readonly NodeOutboxSender nodeOutboxSender;

        private readonly NodeSession nodeSession;

        private readonly NodeOutboxStore nodeOutboxStore;

        private readonly string path_Benchmark;

        private readonly INodeRunTurn nodeRunTurn;

        private readonly INodeWorkerHost? nodeWorkerHost;

        private readonly Dictionary<Guid, (int Failures, long Timestamp)> resumeBackoffs = [];

        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);

        // In the order they started: the newest is the last.
        private readonly List<(NodeJobSupervisor NodeJobSupervisor, Task Task)> supervisors = [];

        private readonly TimeProvider timeProvider;

        private string? activity_Raised;

        private bool isJobAvailable;

        // The results that wait fill the disk space of the settings.
        private bool isOutboxFull;

        // Cancelled at the machine while no worker ran: a claim or resume still on its way must not start one.
        private readonly HashSet<Guid> canceled = [];
        private bool isRecovered;

        private long sandboxCheckedAt;

        private Task? task_SandboxCheck;

        // Since when everything lets the benchmark start.
        private long? benchmarkAllowedAt;

        private (long Timestamp, TimeSpan TimeSpan)? benchmarkPause;

        private CancellationTokenSource? cancellationTokenSource_Benchmark;

        private bool isBenchmarkRead;

        private bool isBenchmarkRequested;

        private NodeBenchmarkState? nodeBenchmarkState;

        private NodeSpecification? nodeSpecification;

        private Task? task_Benchmark;

        private bool isSlowed;

        private bool isStopping;

        private bool isDraining;

        private bool isTurnOver;

        private bool isWaitingForTurn;

        private long? lowMemoryAt;

        // The processor share the host was given last.
        private int? cpuPercent;

        private NodeBudget? nodeBudget;

        private long sweptAt;

        private TaskCompletionSource taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private long? turnTakenAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobManager"/> class.
        /// </summary>
        /// <param name="nodeWorkerHost">The part that runs packages, or null when this version has none.</param>
        /// <param name="nodeRunTurn">The turn of the Windows profiles; it is not disposed by the manager.</param>
        /// <param name="nodeMachine">The computer.</param>
        /// <param name="nodeSession">The session of the machine.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="func_NodeSettingOptions">Gives the settings in use; it is called on any thread.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">How to wait, or null to wait on the clock.</param>
        public NodeJobManager(
            INodeWorkerHost? nodeWorkerHost,
            INodeRunTurn nodeRunTurn,
            INodeMachine nodeMachine,
            NodeSession nodeSession,
            NodeWebAPIClient nodeWebAPIClient,
            string dataDirectory,
            Func<NodeSettingOptions> func_NodeSettingOptions,
            TimeProvider? timeProvider = null,
            Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.nodeWorkerHost = nodeWorkerHost;
            this.nodeRunTurn = nodeRunTurn;
            this.nodeMachine = nodeMachine;
            this.nodeSession = nodeSession;
            this.func_NodeSettingOptions = func_NodeSettingOptions;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            this.delayAsync = delayAsync ?? ((delay, cancellationToken) => Task.Delay(delay, this.timeProvider, cancellationToken));

            path_Benchmark = Path.Combine(dataDirectory, FileName.Benchmark);
            nodeJobChannel = new NodeJobChannel(nodeSession, nodeWebAPIClient);
            nodeJobStore = new NodeJobStore(dataDirectory);
            nodeOutboxStore = new NodeOutboxStore(dataDirectory, this.timeProvider);
            nodeOutboxSender = new NodeOutboxSender(nodeOutboxStore, nodeJobChannel, this.timeProvider, this.delayAsync);
            nodeOutboxSender.Changed += (s, e) => Signal();
            nodeSession.StateChanged += OnSessionStateChanged;
        }

        /// <summary>
        /// Occurs when what the heartbeat says about this machine changed: the held jobs, or why it claims nothing.
        /// </summary>
        public event EventHandler? ActivityChanged;

        /// <summary>
        /// Occurs when what the window and the tray show changed.
        /// </summary>
        public event EventHandler? Changed;

        /// <summary>
        /// Occurs when a job was taken up again, with the text that says so.
        /// </summary>
        public event EventHandler<string>? Resumed;

        /// <summary>
        /// Gets a value indicating whether a running job cannot be started again, so that ending its worker loses it.
        /// </summary>
        public bool HasUnrestartableJob => Supervisors().Exists(x => x.NodeJobClaimResult.Execution?.Idempotent != true);

        /// <summary>
        /// Gets a value indicating whether idle sleep must be held off: a job runs on mains power and the setting asks for it (16 §6.3).
        /// </summary>
        public bool IsKeepAwakeWanted => (IsRunning || nodeOutboxSender.IsAdvancing) && func_NodeSettingOptions().KeepAwakeWhileRunning && nodeMachine.IsOnBattery() != true;

        /// <summary>
        /// Gets a value indicating whether a job runs now.
        /// </summary>
        public bool IsRunning
        {
            get
            {
                lock (@lock)
                {
                    return supervisors.Count > 0;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the user asked for a measurement that did not end yet; it waits for the jobs and for mains power.
        /// </summary>
        public bool IsBenchmarkRequested
        {
            get
            {
                lock (@lock)
                {
                    return isBenchmarkRequested;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the speed of the computer is measured now (04 §3.2).
        /// </summary>
        public bool IsMeasuring
        {
            get
            {
                lock (@lock)
                {
                    return task_Benchmark is { IsCompleted: false };
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the running jobs are held to the processor share of a computer in use (D46).
        /// </summary>
        public bool IsSlowed
        {
            get
            {
                lock (@lock)
                {
                    return isSlowed;
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether an update waits for the running jobs (09 §5): they run to their end, and nothing is claimed, resumed or measured meanwhile. An interrupted job goes on after the update.
        /// </summary>
        public bool IsDraining
        {
            get
            {
                lock (@lock)
                {
                    return isDraining;
                }
            }

            set
            {
                lock (@lock)
                {
                    isDraining = value;
                }

                Signal();
            }
        }

        /// <summary>
        /// Gets a value indicating whether outputs of finished jobs are on their way to the server.
        /// </summary>
        public bool IsSending => nodeOutboxSender.IsSending;

        /// <summary>
        /// Gets a value indicating whether the end of a job still waits to be delivered. One with outputs does not count: its upload goes on after a restart.
        /// </summary>
        public bool IsResultWaiting => nodeOutboxStore.Entries().Exists(x => !(x.Outputs?.Count > 0));

        /// <summary>
        /// Gets a value indicating whether another Windows profile runs jobs, so this one claims nothing (15 §10).
        /// </summary>
        public bool IsWaitingForTurn
        {
            get
            {
                lock (@lock)
                {
                    return isWaitingForTurn || isTurnOver;
                }
            }
        }

        /// <summary>
        /// Gets the version of the runtime contract of the host, or null.
        /// </summary>
        public int? RuntimeApi => nodeWorkerHost?.RuntimeApi;

        /// <summary>
        /// Gets the result of the sandbox self-check, or null without a host or before a check.
        /// </summary>
        public bool? SandboxOk => nodeWorkerHost?.SandboxOk;

        /// <summary>
        /// Gets the version of the worker, or null.
        /// </summary>
        public string? WorkerVersion => nodeWorkerHost?.WorkerVersion;

        /// <summary>
        /// Takes what a heartbeat answered: whether a job waits and which held jobs are canceled.
        /// </summary>
        /// <param name="nodeHeartbeatResult">The answer of the server, or null.</param>
        /// <param name="nodeBudget">The budget the heartbeat was sent with, or null.</param>
        public void Accept(NodeHeartbeatResult? nodeHeartbeatResult, NodeBudget? nodeBudget)
        {
            if (nodeHeartbeatResult is null)
            {
                return;
            }

            lock (@lock)
            {
                isJobAvailable = nodeHeartbeatResult.JobAvailable && nodeHeartbeatResult.Code is null;
                this.nodeBudget = nodeBudget;
            }

            foreach (NodeJobCancellation nodeJobCancellation in nodeHeartbeatResult.NodeJobCancellations ?? [])
            {
                NodeJobSupervisor? nodeJobSupervisor = Supervisor(nodeJobCancellation.JobId);
                if (nodeJobSupervisor is not null)
                {
                    nodeJobSupervisor.Cancel(nodeJobCancellation.Reason);
                    continue;
                }

                if (nodeJobStore.Entry(nodeJobCancellation.JobId) is not NodeJournalEntry nodeJournalEntry || nodeOutboxStore.Contains(nodeJobCancellation.JobId))
                {
                    continue;
                }

                // An interrupted job has no worker to stop.
                if (nodeJobCancellation.Reason == NodeJobReason.CompletedElsewhere)
                {
                    nodeJobStore.Release(nodeJournalEntry.JobId, nodeJournalEntry.ClaimId);
                }
                else
                {
                    WriteCanceled(nodeJournalEntry, nodeJobCancellation.Reason);
                }
            }

            Signal();
        }

        /// <summary>
        /// Adds what the jobs know to the activity of the machine: an idle machine that waits for its turn or has no room is busy.
        /// </summary>
        /// <param name="nodeState">The state from the settings and the computer.</param>
        /// <param name="nodeBusyReason">The reason from the settings and the computer.</param>
        /// <returns>The state and the reason to report.</returns>
        public (NodeState NodeState, NodeBusyReason NodeBusyReason) Activity(NodeState nodeState, NodeBusyReason nodeBusyReason)
        {
            if (nodeState != NodeState.Idle || nodeWorkerHost is null)
            {
                return (nodeState, nodeBusyReason);
            }

            NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions();

            lock (@lock)
            {
                if (isDraining)
                {
                    return (NodeState.Updating, NodeBusyReason.Undefined);
                }

                if (isWaitingForTurn || isTurnOver)
                {
                    return (NodeState.Busy, NodeBusyReason.OtherWindowsUser);
                }

                return isOutboxFull || IsFull(nodeSettingOptions) ? (NodeState.Busy, NodeBusyReason.BudgetFull) : (nodeState, nodeBusyReason);
            }
        }

        /// <summary>
        /// Cancels a held job at the machine (04 §5): the server reads <see cref="NodeJobReason.AtMachine"/>.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>true when the job is held.</returns>
        public bool Cancel(Guid jobId)
        {
            NodeJobSupervisor? nodeJobSupervisor;
            lock (@lock)
            {
                nodeJobSupervisor = Supervisor(jobId);
                if (nodeJobSupervisor is null)
                {
                    canceled.Add(jobId);
                }
            }

            if (nodeJobSupervisor is not null)
            {
                nodeJobSupervisor.Cancel(NodeJobReason.AtMachine);
                return true;
            }

            if (nodeJobStore.Entry(jobId) is not NodeJournalEntry nodeJournalEntry || nodeOutboxStore.Contains(jobId))
            {
                return false;
            }

            WriteCanceled(nodeJournalEntry, NodeJobReason.AtMachine);
            Signal();

            return true;
        }

        /// <summary>
        /// Cancels every held job at the machine, waits for the workers to stop and posts the ends once. Nothing is claimed afterwards: it is what happens before an exit.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the wait; only a requested cancellation is thrown.</param>
        /// <returns>A task that ends when the jobs ended, or the time to wait ran out.</returns>
        public async Task CancelAllAsync(CancellationToken cancellationToken = default)
        {
            Stopping();

            // Cancelled at once, so that a resume on its way starts nothing. A claim on its way was never shown here: it is given back.
            foreach (Guid jobId in nodeJobStore.Entries().ConvertAll(x => x.JobId))
            {
                Cancel(jobId);
            }

            await IdleAsync(Timing.JobRequest, cancellationToken).ConfigureAwait(false);

            // A killed worker is given the grace period twice, and a last report may take as long as a request.
            await WaitAsync(Timing.CancelGrace + Timing.CancelGrace + Timing.JobRequest, cancellationToken).ConfigureAwait(false);

            using CancellationTokenSource cancellationTokenSource_Timeout = new(Timing.JobRequest, timeProvider);
            using CancellationTokenSource cancellationTokenSource_Linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationTokenSource_Timeout.Token);
            try
            {
                await DeliverAsync(true, cancellationTokenSource_Linked.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
            {
                // The outbox delivers at the next start.
            }

            Release();
        }

        /// <summary>
        /// Releases the lock and ends what still runs.
        /// </summary>
        public void Dispose()
        {
            nodeSession.StateChanged -= OnSessionStateChanged;
            cancellationTokenSource.Cancel();
            nodeOutboxSender.Dispose();
            semaphoreSlim.Dispose();
            nodeJobChannel.IsJobHeld = false;
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Ends every job without a report, because this machine was removed from the account (04 §5). The outbox stays.
        /// </summary>
        public void Drop()
        {
            foreach (NodeJobSupervisor nodeJobSupervisor in Supervisors())
            {
                nodeJobSupervisor.Drop();
            }

            foreach (NodeJournalEntry nodeJournalEntry in nodeJobStore.Entries())
            {
                nodeJobStore.Release(nodeJournalEntry.JobId);
            }

            lock (@lock)
            {
                isJobAvailable = false;
                interrupts.Clear();
                mainsOnly.Clear();
                resumeBackoffs.Clear();
            }

            Release();
            Raise();
        }

        /// <summary>
        /// Gives a running job back to the queue at the machine (D54). The window offers it only for a job that may be restarted.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>true when the job runs.</returns>
        public bool HandBack(Guid jobId)
        {
            NodeJobSupervisor? nodeJobSupervisor = Supervisor(jobId);
            nodeJobSupervisor?.HandBack();

            return nodeJobSupervisor is not null;
        }

        /// <summary>
        /// Asks for a measurement of the speed, for the button Measure again. It does not wait for other programs to be quiet, but for jobs and mains power as always.
        /// </summary>
        public void RequestBenchmark()
        {
            lock (@lock)
            {
                isBenchmarkRequested = true;
                benchmarkPause = null;
            }

            Signal();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Takes the computer as Windows describes it and adds its score. The benchmark follows a change of what is given here.
        /// </summary>
        /// <param name="nodeSpecification">The computer, or null when it is unknown.</param>
        /// <returns>The computer with its score, or null.</returns>
        public NodeSpecification? WithBenchmark(NodeSpecification? nodeSpecification)
        {
            BenchmarkSpecification? benchmarkSpecification;
            lock (@lock)
            {
                this.nodeSpecification = nodeSpecification;
                benchmarkSpecification = Query.BenchmarkSpecification(BenchmarkState(), nodeSpecification);
            }

            return nodeSpecification is null ? null : new NodeSpecification(nodeSpecification.Cpu, nodeSpecification.MemoryMiB, nodeSpecification.Gpus, nodeSpecification.FreeDiskGiB, nodeSpecification.OsVersion, nodeSpecification.OsBuild, nodeSpecification.OsUpdatedAt, nodeSpecification.DotNetRuntime, nodeSpecification.HasBattery, benchmarkSpecification);
        }

        /// <summary>
        /// Gets the jobs the heartbeat reports as held: every job of the journal.
        /// </summary>
        /// <returns>The jobs and their claims.</returns>
        public List<NodeHeldJob> HeldJobs()
        {
            return nodeJobStore.Entries().ConvertAll(x => new NodeHeldJob(x.JobId, x.ClaimId));
        }

        /// <summary>
        /// Gets the held jobs as the window shows them: the running ones in the order they started, then the interrupted ones.
        /// </summary>
        /// <returns>The descriptions.</returns>
        public List<NodeJobInfo> Jobs()
        {
            List<NodeJobSupervisor> nodeJobSupervisors = Supervisors();

            List<NodeJobInfo> result = nodeJobSupervisors.ConvertAll(x => x.Info());

            foreach (NodeJournalEntry nodeJournalEntry in nodeJobStore.Entries())
            {
                if (nodeJobSupervisors.Exists(x => x.JobId == nodeJournalEntry.JobId) || nodeOutboxStore.Contains(nodeJournalEntry.JobId))
                {
                    continue;
                }

                NodeJobClaimResult? nodeJobClaimResult = nodeJobStore.Claim(nodeJournalEntry.JobId);
                NodeJobOwner? nodeJobOwner = nodeJobClaimResult?.JobOwner;

                result.Add(new NodeJobInfo(nodeJournalEntry.JobId, Query.JobName(nodeJobClaimResult), null, null, "Interrupted: it continues when this computer can run it again.", nodeJobOwner?.MaskedEmail, nodeJobOwner is not null && !nodeJobOwner.IsNodeOwner, false, false, false) { IsInterrupted = true });
            }

            return result;
        }

        /// <summary>
        /// Runs until cancelled. A failure of one look is logged and the next look follows.
        /// </summary>
        /// <param name="cancellationToken">The token that ends the loop and the workers.</param>
        /// <returns>A task that ends only with the cancellation.</returns>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            using CancellationTokenRegistration cancellationTokenRegistration = cancellationToken.Register(cancellationTokenSource.Cancel);

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                Task task_Signal = NextSignal();
                try
                {
                    await TickAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: a look at the jobs failed", nameof(NodeJobManager));
                }

                using CancellationTokenSource cancellationTokenSource_Delay = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                Task task_Delay = delayAsync(Timing.JobTick, cancellationTokenSource_Delay.Token);
                await Task.WhenAny(task_Signal, task_Delay).ConfigureAwait(false);
                await cancellationTokenSource_Delay.CancelAsync().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Gives every running job up before the process or the Windows session ends (16 §6.3): <c>abandon</c> with at most 2 seconds, then the worker is killed. The journal keeps the jobs for the next start; nothing is claimed afterwards.
        /// </summary>
        /// <param name="nodeJobReason">Why the jobs are given up, such as <see cref="NodeJobReason.Shutdown"/>.</param>
        /// <param name="cancellationToken">The token that cancels the requests; only a requested cancellation is thrown.</param>
        /// <returns>A task that ends when the workers are killed.</returns>
        public async Task ShutdownAsync(NodeJobReason nodeJobReason, CancellationToken cancellationToken = default)
        {
            Stopping();

            // A claim or a resume on its way is given back meanwhile.
            Task task_Idle = IdleAsync(Timing.Abandon, cancellationToken);

            await Task.WhenAll(Supervisors().ConvertAll(x => x.InterruptAsync(nodeJobReason, false, cancellationToken)).Append(StopBenchmarkAsync())).ConfigureAwait(false);
            await task_Idle.ConfigureAwait(false);

            // A job that had just finished still writes its result to the outbox.
            await WaitAsync(Timing.Abandon, cancellationToken).ConfigureAwait(false);

            Release();
        }

        /// <summary>
        /// Gives every running job up before sleep (16 §6.3): <c>abandon</c> with a live worker, waited for at most 2 seconds.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the requests; only a requested cancellation is thrown.</param>
        /// <returns>A task that ends when the answers arrived or the time ran out.</returns>
        public async Task SuspendAsync(CancellationToken cancellationToken = default)
        {
            await Task.WhenAll(Supervisors().ConvertAll(x => x.InterruptAsync(NodeJobReason.Sleep, true, cancellationToken)).Append(StopBenchmarkAsync())).ConfigureAwait(false);
        }

        /// <summary>
        /// Takes one look: the outbox first, then the conditions of the machine, the turn, the interrupted jobs and the claim.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the requests; only a requested cancellation is thrown.</param>
        /// <returns>A task that ends with the look.</returns>
        public async Task TickAsync(CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (isStopping)
                {
                    return;
                }

                bool isSweepDue = !isRecovered || timeProvider.GetElapsedTime(sweptAt) >= TimeSpan.FromDays(1);
                if (isSweepDue)
                {
                    nodeOutboxStore.Sweep();
                    sweptAt = timeProvider.GetTimestamp();
                }

                // The outbox first: a result that finished just before a power cut is not computed again (16 §6.2).
                await DeliverAsync(false, cancellationToken).ConfigureAwait(false);

                if (!isRecovered)
                {
                    nodeJobStore.Clean();
                    nodeOutboxStore.Clean();

                    try
                    {
                        nodeWorkerHost?.DeleteLeftoverProfiles();
                    }
                    catch (Exception exception)
                    {
                        Serilog.Modify.Log(exception, "{Type}: the leftover sandbox profiles could not be deleted", nameof(NodeJobManager));
                    }

                    isRecovered = true;
                }

                if (isSweepDue)
                {
                    try
                    {
                        nodeWorkerHost?.Sweep();
                    }
                    catch (Exception exception)
                    {
                        Serilog.Modify.Log(exception, "{Type}: the package cache could not be tidied", nameof(NodeJobManager));
                    }
                }

                CheckSandbox(cancellationToken);

                NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions();

                // Nothing makes room for a new job but the delivery of what waits (06 §3.2).
                bool isOutboxFull_New = nodeOutboxStore.OutputBytes() >= nodeSettingOptions.MaxDataDiskGiB * 1024L * 1024L * 1024L;
                lock (@lock)
                {
                    isOutboxFull = isOutboxFull_New;
                }

                bool? onBattery = nodeMachine.IsOnBattery();
                TimeSpan? idleTime = nodeMachine.IdleTime();
                int? availableMemoryMiB = nodeMachine.AvailableMemoryMiB();

                await ApplyConditionsAsync(nodeSettingOptions, onBattery, idleTime, availableMemoryMiB, cancellationToken).ConfigureAwait(false);
                await ScheduleAsync(nodeSettingOptions, onBattery, idleTime, availableMemoryMiB, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                semaphoreSlim.Release();
                RaiseActivity();
            }
        }

        /// <summary>
        /// Says that the computer woke up, the connection is back or a setting changed: interrupted jobs are resumed at once.
        /// </summary>
        public void Wake()
        {
            lock (@lock)
            {
                resumeBackoffs.Clear();
            }

            foreach (NodeJobSupervisor nodeJobSupervisor in Supervisors())
            {
                nodeJobSupervisor.Wake();
            }

            Signal();
        }

        private static bool IsUserActive(NodeSettingOptions nodeSettingOptions, TimeSpan? idleTime)
        {
            return nodeSettingOptions.OnlyWhenIdle && (idleTime is null || idleTime.Value < TimeSpan.FromMinutes(nodeSettingOptions.IdleMinutes));
        }

        // Interrupts the running jobs the computer cannot carry now (08 §5.1, 06 §3.2).
        private async Task ApplyConditionsAsync(NodeSettingOptions nodeSettingOptions, bool? onBattery, TimeSpan? idleTime, int? availableMemoryMiB, CancellationToken cancellationToken)
        {
            List<NodeJobSupervisor> nodeJobSupervisors = Supervisors();

            // Before anything that can end this look: also a changed setting counts at once for the running jobs (24 §4).
            bool isUserActive = IsUserActive(nodeSettingOptions, idleTime);
            SetCpuPercent(isUserActive ? nodeSettingOptions.InUseCpuPercent : nodeSettingOptions.MaxCpuPercent);

            // A job that only hands over its outputs does not compute anymore: giving it up would throw its result away and free nothing.
            List<NodeJobSupervisor> nodeJobSupervisors_Computing = nodeJobSupervisors.FindAll(x => !x.IsCollecting);

            // A package that forbids battery is treated as if the setting were off (08 §5.1).
            List<NodeJobSupervisor> nodeJobSupervisors_MainsOnly = nodeSettingOptions.RunOnBattery ? nodeJobSupervisors_Computing.FindAll(x => !x.AllowOnBattery) : nodeJobSupervisors_Computing;
            if (nodeJobSupervisors_MainsOnly.Count > 0 && onBattery == true)
            {
                // A level that cannot be read counts as below the line.
                int? batteryPercent = nodeMachine.BatteryPercent();
                if (batteryPercent is null || batteryPercent <= nodeSettingOptions.StopOnBatteryPercent)
                {
                    await InterruptAsync(nodeJobSupervisors_MainsOnly, NodeJobReason.OnBattery, cancellationToken).ConfigureAwait(false);
                    return;
                }
            }

            if (nodeJobSupervisors_Computing.Count > 0 && availableMemoryMiB < nodeSettingOptions.MinFreeMemoryGiB * 1024 / 2)
            {
                lowMemoryAt ??= timeProvider.GetTimestamp();
                if (timeProvider.GetElapsedTime(lowMemoryAt.Value) >= Timing.LowMemoryInterrupt)
                {
                    lowMemoryAt = null;
                    await InterruptAsync([nodeJobSupervisors_Computing[^1]], NodeJobReason.LowMemory, cancellationToken).ConfigureAwait(false);
                    return;
                }
            }
            else
            {
                lowMemoryAt = null;
            }

            if (isUserActive)
            {
                // A graphics processor cannot be capped: its job is given up (D46).
                await InterruptAsync(nodeJobSupervisors_Computing.FindAll(x => x.UsesGpu), NodeJobReason.UserActive, cancellationToken).ConfigureAwait(false);
            }

            lock (@lock)
            {
                isSlowed = isUserActive && nodeJobSupervisors.Exists(x => !x.UsesGpu);
            }
        }

        private async Task ClaimAsync(NodeSettingOptions nodeSettingOptions, CancellationToken cancellationToken)
        {
            while (!isStopping && !cancellationToken.IsCancellationRequested)
            {
                lock (@lock)
                {
                    if (!isJobAvailable || isDraining || IsFull(nodeSettingOptions))
                    {
                        return;
                    }
                }

                long sentAt = timeProvider.GetTimestamp();

                NodeWebAPIResult<NodeJobClaimResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ClaimJobAsync(token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);
                if (!result.IsSuccess || result.Value!.JobId == Guid.Empty)
                {
                    // 204 is nothing to claim; anything else waits for the next heartbeat.
                    lock (@lock)
                    {
                        isJobAvailable = false;
                    }

                    return;
                }

                NodeJobClaimResult nodeJobClaimResult = result.Value;

                NodeOutboxEntry? nodeOutboxEntry = nodeOutboxStore.Entries().Find(x => x.JobId == nodeJobClaimResult.JobId);
                if (nodeOutboxEntry?.Kind == NodeOutboxKind.Complete || (nodeOutboxEntry is null && nodeOutboxStore.Contains(nodeJobClaimResult.JobId)))
                {
                    // The result of this job waits already: it is delivered and not computed again. So does an entry that could not be read just now; a new run would delete its outputs.
                    lock (@lock)
                    {
                        isJobAvailable = false;
                    }

                    return;
                }

                if (nodeOutboxEntry is not null)
                {
                    // An end of an earlier claim: the server would refuse it now.
                    nodeOutboxStore.Reject(nodeJobClaimResult.JobId);
                }

                lock (@lock)
                {
                    canceled.Remove(nodeJobClaimResult.JobId);
                }

                if (!nodeJobStore.Write(JournalEntry(nodeJobClaimResult), nodeJobClaimResult))
                {
                    await AbandonAsync(nodeJobClaimResult.JobId, nodeJobClaimResult.ClaimId, cancellationToken).ConfigureAwait(false);

                    lock (@lock)
                    {
                        isJobAvailable = false;
                    }

                    return;
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: job {JobId} claimed (attempt {Attempt})", nameof(NodeJobManager), nodeJobClaimResult.JobId, nodeJobClaimResult.Attempt);

                if (!Start(nodeJobClaimResult, sentAt, false))
                {
                    await GiveBackAsync(nodeJobClaimResult, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        // Gives back a job that cannot be run here.
        // Whether the server has the job no longer with this machine.
        private async Task<bool> AbandonAsync(Guid jobId, Guid claimId, CancellationToken cancellationToken)
        {
            NodeJobAbandonRequest nodeJobAbandonRequest = new(claimId, NodeJobReason.NodeExit, false, null);

            NodeWebAPIResult<NodeJobStateResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.AbandonJobAsync(jobId, nodeJobAbandonRequest, token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

            // An interrupted job stays with this machine and is resumed at the next start.
            return result.StatusCode is 404 or 409 || (result.IsSuccess && result.Value!.Status is NodeJobStatus.Expired or NodeJobStatus.Canceled or NodeJobStatus.Failed or NodeJobStatus.Succeeded or NodeJobStatus.Queued);
        }

        // A job that may not start here: cancelled with the claim that holds now, or given back.
        private async Task GiveBackAsync(NodeJobClaimResult nodeJobClaimResult, CancellationToken cancellationToken)
        {
            bool isCanceled;
            lock (@lock)
            {
                isCanceled = canceled.Contains(nodeJobClaimResult.JobId);
            }

            if (isCanceled)
            {
                WriteCanceled(JournalEntry(nodeJobClaimResult), NodeJobReason.AtMachine);
                Signal();
                return;
            }

            // Without an answer the journal keeps it and the next start asks.
            if (await AbandonAsync(nodeJobClaimResult.JobId, nodeJobClaimResult.ClaimId, cancellationToken).ConfigureAwait(false))
            {
                nodeJobStore.Release(nodeJobClaimResult.JobId, nodeJobClaimResult.ClaimId);
            }
        }

        // Waits, for so long at most, until the look in progress is over.
        private async Task IdleAsync(TimeSpan timeSpan, CancellationToken cancellationToken)
        {
            if (await semaphoreSlim.WaitAsync(timeSpan, cancellationToken).ConfigureAwait(false))
            {
                semaphoreSlim.Release();
            }
        }

        // A removed machine holds no job anymore. A key Windows cannot open says nothing about a removal.
        private void OnSessionStateChanged(object? sender, EventArgs e)
        {
            if (nodeSession.State == NodeSessionState.Refused && !nodeSession.IsKeyUnavailable)
            {
                Drop();
            }
        }

        private async Task DeliverAsync(bool all, CancellationToken cancellationToken)
        {
            foreach (NodeOutboxEntry nodeOutboxEntry in await nodeOutboxSender.DeliverAsync(all, cancellationToken).ConfigureAwait(false))
            {
                nodeJobStore.Release(nodeOutboxEntry.JobId, nodeOutboxEntry.ClaimId);

                lock (@lock)
                {
                    interrupts.Remove(nodeOutboxEntry.JobId);
                }
            }
        }

        private async Task InterruptAsync(List<NodeJobSupervisor> nodeJobSupervisors, NodeJobReason nodeJobReason, CancellationToken cancellationToken)
        {
            if (nodeJobSupervisors.Count == 0)
            {
                return;
            }

            lock (@lock)
            {
                foreach (NodeJobSupervisor nodeJobSupervisor in nodeJobSupervisors)
                {
                    interrupts[nodeJobSupervisor.JobId] = nodeJobReason;
                    if (!nodeJobSupervisor.AllowOnBattery)
                    {
                        mainsOnly.Add(nodeJobSupervisor.JobId);
                    }
                }
            }

            await Task.WhenAll(nodeJobSupervisors.ConvertAll(x => x.InterruptAsync(nodeJobReason, false, cancellationToken))).ConfigureAwait(false);

            List<Task> tasks = [];
            lock (@lock)
            {
                tasks.AddRange(supervisors.Where(x => nodeJobSupervisors.Contains(x.NodeJobSupervisor)).Select(x => x.Task));
            }

            using CancellationTokenSource cancellationTokenSource_Timeout = new(Timing.Abandon, timeProvider);
            await Task.WhenAny(Task.WhenAll(tasks), Task.Delay(System.Threading.Timeout.InfiniteTimeSpan, cancellationTokenSource_Timeout.Token)).ConfigureAwait(false);
        }

        // No room: as many jobs as the settings allow, or the reservations fill the budget (06 §3.2).
        private bool IsFull(NodeSettingOptions nodeSettingOptions)
        {
            if (supervisors.Count == 0)
            {
                return false;
            }

            if (nodeSettingOptions.MaxConcurrentJobs > 0 && supervisors.Count >= nodeSettingOptions.MaxConcurrentJobs)
            {
                return true;
            }

            int threads = 0;
            long memoryMiB = 0;
            foreach ((NodeJobSupervisor nodeJobSupervisor, _) in supervisors)
            {
                NodeJobReservation? nodeJobReservation = nodeJobSupervisor.NodeJobClaimResult.Reservation;
                threads += nodeJobReservation?.Threads ?? 0;
                memoryMiB += nodeJobReservation?.MemoryMiB ?? 0;
            }

            return (nodeBudget?.Threads is int threads_Budget && threads >= threads_Budget) || (nodeBudget?.MemoryMiB is int memoryMiB_Budget && memoryMiB >= memoryMiB_Budget);
        }

        private NodeJournalEntry JournalEntry(NodeJobClaimResult nodeJobClaimResult)
        {
            return new NodeJournalEntry(nodeJobClaimResult.JobId, nodeJobClaimResult.ClaimId, nodeJobClaimResult.Package?.Sha256, nodeJobStore.JobDirectory(nodeJobClaimResult.JobId), timeProvider.GetUtcNow(), nodeJobClaimResult.LeaseSeconds, nodeJobClaimResult.ResumeLimitSeconds);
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

        private void Raise()
        {
            Changed?.Invoke(this, EventArgs.Empty);
            RaiseActivity();
        }

        private void RaiseActivity()
        {
            string activity = string.Join(';', nodeJobStore.Entries().Select(x => x.JobId + ":" + x.ClaimId));

            lock (@lock)
            {
                activity += "|" + isWaitingForTurn + "|" + isTurnOver + "|" + isSlowed + "|" + isOutboxFull + "|" + nodeOutboxSender.IsSending + "|" + nodeOutboxSender.IsAdvancing + "|" + supervisors.Count + "|" + SandboxOk + "|" + nodeBenchmarkState?.BenchmarkSpecification?.MeasuredAt?.ToString("O", CultureInfo.InvariantCulture);
                if (activity == activity_Raised)
                {
                    return;
                }

                activity_Raised = activity;
            }

            ActivityChanged?.Invoke(this, EventArgs.Empty);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        // Gives the turn up and forgets what belonged to it.
        private void Release()
        {
            nodeRunTurn.Release();

            lock (@lock)
            {
                isTurnOver = false;
                isWaitingForTurn = false;
                turnTakenAt = null;
            }
        }

        // Takes a job back whose worker is gone: after a start of the tray, or when what interrupted it is over (16 §6.2).
        private async Task ResumeAsync(NodeJournalEntry nodeJournalEntry, CancellationToken cancellationToken)
        {
            Guid jobId = nodeJournalEntry.JobId;

            if (nodeJobStore.Claim(jobId) is not NodeJobClaimResult nodeJobClaimResult)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: job {JobId} cannot be started again without its claim", nameof(NodeJobManager), jobId);
                await AbandonAsync(jobId, nodeJournalEntry.ClaimId, cancellationToken).ConfigureAwait(false);
                nodeJobStore.Release(jobId, nodeJournalEntry.ClaimId);
                return;
            }

            long sentAt = timeProvider.GetTimestamp();

            NodeWebAPIResult<NodeJobResumeResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ResumeJobAsync(jobId, new NodeJobResumeRequest(nodeJournalEntry.ClaimId, false), token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

            if (result.IsSuccess)
            {
                NodeJobClaimResult nodeJobClaimResult_Resumed = Create.NodeJobClaimResult(nodeJobClaimResult, result.Value)!;

                // A journal that cannot be written is tried again: the server answers the same claim to a repeat.
                if (nodeJobStore.Write(JournalEntry(nodeJobClaimResult_Resumed), nodeJobClaimResult_Resumed))
                {
                    lock (@lock)
                    {
                        interrupts.Remove(jobId);
                        resumeBackoffs.Remove(jobId);
                    }

                    if (!Start(nodeJobClaimResult_Resumed, sentAt, true))
                    {
                        await GiveBackAsync(nodeJobClaimResult_Resumed, cancellationToken).ConfigureAwait(false);
                    }

                    return;
                }
            }
            else if (result.StatusCode is 404 or 409)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: job {JobId} cannot be taken back (status {Status})", nameof(NodeJobManager), jobId, result.StatusCode);
                nodeJobStore.Release(jobId, nodeJournalEntry.ClaimId);

                lock (@lock)
                {
                    interrupts.Remove(jobId);
                    resumeBackoffs.Remove(jobId);
                }

                return;
            }

            lock (@lock)
            {
                int failures = resumeBackoffs.TryGetValue(jobId, out (int Failures, long Timestamp) backoff) ? backoff.Failures + 1 : 1;
                resumeBackoffs[jobId] = (failures, timeProvider.GetTimestamp());
            }
        }

        // The check runs beside the loop: the outbox does not wait for it, and without a true answer nothing is claimed.
        private void CheckSandbox(CancellationToken cancellationToken)
        {
            if (nodeWorkerHost is null || nodeWorkerHost.SandboxOk == true)
            {
                return;
            }

            if (task_SandboxCheck is not null && (!task_SandboxCheck.IsCompleted || timeProvider.GetElapsedTime(sandboxCheckedAt) < (nodeWorkerHost.SandboxOk == false ? Timing.SandboxRecheck : Timing.SandboxRetry)))
            {
                return;
            }

            sandboxCheckedAt = timeProvider.GetTimestamp();
            task_SandboxCheck = Task.Run(checkAsync, CancellationToken.None);

            async Task checkAsync()
            {
                try
                {
                    await nodeWorkerHost.CheckSandboxAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the sandbox check failed", nameof(NodeJobManager));
                }

                Signal();
            }
        }

        // The turn, then the interrupted jobs, then the claim: a resume comes before any claim (16 §3).
        private async Task ScheduleAsync(NodeSettingOptions nodeSettingOptions, bool? onBattery, TimeSpan? idleTime, int? availableMemoryMiB, CancellationToken cancellationToken)
        {
            if (nodeWorkerHost is null)
            {
                return;
            }

            bool sandboxOk = nodeWorkerHost.SandboxOk == true;
            bool userActive = IsUserActive(nodeSettingOptions, idleTime);
            bool canRun = sandboxOk && !(onBattery == true && !nodeSettingOptions.RunOnBattery) && !(availableMemoryMiB < nodeSettingOptions.MinFreeMemoryGiB * 1024);

            List<NodeJobSupervisor> nodeJobSupervisors = Supervisors();
            List<NodeJournalEntry> nodeJournalEntries_Suspended = nodeJobStore.Entries().FindAll(x => !nodeJobSupervisors.Exists(y => y.JobId == x.JobId) && !nodeOutboxStore.Contains(x.JobId));

            List<NodeJournalEntry> nodeJournalEntries_Resumable = [];
            bool canMeasure;
            bool wantsClaim;
            bool needsTurn;
            lock (@lock)
            {
                if (canRun && !isDraining)
                {
                    nodeJournalEntries_Resumable = nodeJournalEntries_Suspended.FindAll(x =>
                        !(onBattery == true && mainsOnly.Contains(x.JobId))
                        && !(userActive && interrupts.GetValueOrDefault(x.JobId) == NodeJobReason.UserActive)
                        && !(resumeBackoffs.TryGetValue(x.JobId, out (int Failures, long Timestamp) backoff) && timeProvider.GetElapsedTime(backoff.Timestamp) < Query.RetryDelay(backoff.Failures, Timing.FirstOutboxRetry, Timing.LongestOutboxRetry)));
                }

                (NodeState nodeState, _) = Query.NodeActivity(nodeSettingOptions, onBattery, idleTime, availableMemoryMiB, nodeBudget);
                wantsClaim = isJobAvailable && !isDraining && !isOutboxFull && sandboxOk && nodeState == NodeState.Idle && !IsFull(nodeSettingOptions);
                canMeasure = !isDraining && sandboxOk && nodeState == NodeState.Idle;
                needsTurn = supervisors.Count > 0 || nodeJournalEntries_Resumable.Count > 0 || wantsClaim;
                nodeJobChannel.IsJobHeld = supervisors.Count > 0 || nodeJournalEntries_Resumable.Count > 0 || nodeOutboxSender.IsSending;
            }

            // A job goes first: the benchmark ends, and its processors are free before the job is claimed.
            bool isMeasuring = IsMeasuring;
            if (isMeasuring && !Query.IsBenchmarkAllowed(needsTurn, canMeasure, true, onBattery, null, true))
            {
                await StopBenchmarkAsync().ConfigureAwait(false);
                isMeasuring = false;
            }

            bool wantsBenchmark = !isMeasuring && WantsBenchmark(nodeSettingOptions, needsTurn, canMeasure, onBattery);

            if (nodeRunTurn.IsHeld)
            {
                bool isReleased;
                bool isRequested = nodeRunTurn.IsRequested;
                lock (@lock)
                {
                    turnTakenAt ??= timeProvider.GetTimestamp();
                    isWaitingForTurn = false;

                    // A turn of 10 minutes with a waiting profile takes nothing new (15 §10).
                    if (isRequested && timeProvider.GetElapsedTime(turnTakenAt.Value) >= Timing.Turn)
                    {
                        isTurnOver = true;
                    }

                    isReleased = supervisors.Count == 0 && !isMeasuring && (isTurnOver || (!needsTurn && !wantsBenchmark));
                }

                if (isReleased)
                {
                    Release();
                    return;
                }
            }
            else if (needsTurn)
            {
                bool isTaken = nodeRunTurn.TryTake();
                lock (@lock)
                {
                    isTurnOver = false;
                    isWaitingForTurn = !isTaken;
                    turnTakenAt = isTaken ? timeProvider.GetTimestamp() : null;
                }
            }
            else if (wantsBenchmark)
            {
                // A measurement does not queue for the turn: another profile would end its work for it.
                if (nodeRunTurn.TryTake())
                {
                    lock (@lock)
                    {
                        isTurnOver = false;
                        isWaitingForTurn = false;
                        turnTakenAt = timeProvider.GetTimestamp();
                    }
                }
                else
                {
                    Release();
                    PauseBenchmark(Timing.BenchmarkTurnRetry);
                }
            }
            else if (IsWaitingForTurn)
            {
                // The job is gone: this profile stops waiting.
                Release();
            }

            if (!nodeRunTurn.IsHeld || isTurnOver)
            {
                return;
            }

            foreach (NodeJournalEntry nodeJournalEntry in nodeJournalEntries_Resumable)
            {
                await ResumeAsync(nodeJournalEntry, cancellationToken).ConfigureAwait(false);
            }

            // Nothing is claimed while an interrupted job waits: it could be this very job.
            bool isWaiting = nodeJobStore.Entries().Exists(x => Supervisor(x.JobId) is null && !nodeOutboxStore.Contains(x.JobId));
            if (wantsClaim && !isWaiting)
            {
                await ClaimAsync(nodeSettingOptions, cancellationToken).ConfigureAwait(false);
            }

            if (wantsBenchmark && !IsRunning)
            {
                StartBenchmark(nodeSettingOptions.MaxCpuPercent);
            }
        }

        // Read once, when first asked for. Called under the lock.
        private NodeBenchmarkState? BenchmarkState()
        {
            if (!isBenchmarkRead)
            {
                isBenchmarkRead = true;
                nodeBenchmarkState = Create.NodeBenchmarkState(path_Benchmark);
            }

            return nodeBenchmarkState;
        }

        private void PauseBenchmark(TimeSpan timeSpan)
        {
            lock (@lock)
            {
                benchmarkAllowedAt = null;
                benchmarkPause = (timeProvider.GetTimestamp(), timeSpan);
            }
        }

        private bool WantsBenchmark(NodeSettingOptions nodeSettingOptions, bool hasJob, bool canMeasure, bool? onBattery)
        {
            lock (@lock)
            {
                bool isPaused = benchmarkPause is (long, TimeSpan) pause && timeProvider.GetElapsedTime(pause.Item1) < pause.Item2;
                bool isDue = isBenchmarkRequested || Query.IsBenchmarkDue(BenchmarkState(), nodeSpecification, nodeSettingOptions.MaxCpuPercent, Benchmark.Version, timeProvider.GetUtcNow());

                // The processor use is read last: each reading starts a new average, which the heartbeat reports too.
                if (isStopping || isPaused || !isDue || nodeSpecification is null || !(nodeBudget?.Threads > 0) || !Query.IsBenchmarkAllowed(hasJob, canMeasure, true, onBattery, isBenchmarkRequested ? null : nodeMachine.CpuPercent(), isBenchmarkRequested))
                {
                    benchmarkAllowedAt = null;
                    return false;
                }

                benchmarkAllowedAt ??= timeProvider.GetTimestamp();
                return isBenchmarkRequested || timeProvider.GetElapsedTime(benchmarkAllowedAt.Value) >= Timing.BenchmarkQuiet;
            }
        }

        private void StartBenchmark(int maxCpuPercent)
        {
            lock (@lock)
            {
                if (isStopping || nodeBudget?.Threads is not int threads || nodeSpecification is not NodeSpecification nodeSpecification_Measured)
                {
                    return;
                }

                CancellationTokenSource cancellationTokenSource_New = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource.Token);
                cancellationTokenSource_Benchmark = cancellationTokenSource_New;
                task_Benchmark = Task.Run(() => MeasureAsync(threads, maxCpuPercent, nodeSpecification_Measured, cancellationTokenSource_New), CancellationToken.None);
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        private async Task MeasureAsync(int threads, int maxCpuPercent, NodeSpecification nodeSpecification_Measured, CancellationTokenSource cancellationTokenSource_Measure)
        {
            BenchmarkSpecification? benchmarkSpecification = null;
            try
            {
                benchmarkSpecification = await nodeWorkerHost!.MeasureAsync(threads, cancellationTokenSource_Measure.Token).ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the speed of the computer could not be measured", nameof(NodeJobManager));
            }

            bool isCanceled;
            lock (@lock)
            {
                isCanceled = cancellationTokenSource_Measure.IsCancellationRequested;
                cancellationTokenSource_Benchmark = null;
                cancellationTokenSource_Measure.Dispose();
                benchmarkAllowedAt = null;

                // A measurement that made way for a job is taken up again, a requested one still as requested.
                if (!isCanceled)
                {
                    isBenchmarkRequested = false;
                }
            }

            if (!isCanceled)
            {
                if (benchmarkSpecification is null)
                {
                    PauseBenchmark(Timing.BenchmarkRetry);
                }
                else
                {
                    NodeBenchmarkState nodeBenchmarkState_New = new(new BenchmarkSpecification(benchmarkSpecification.SingleThread, benchmarkSpecification.MultiThread, benchmarkSpecification.Threads, benchmarkSpecification.Version, timeProvider.GetUtcNow()), nodeSpecification_Measured.Cpu?.Model, nodeSpecification_Measured.Cpu?.LogicalProcessors, nodeSpecification_Measured.MemoryMiB, maxCpuPercent);
                    nodeBenchmarkState_New.Write(path_Benchmark);
                    lock (@lock)
                    {
                        nodeBenchmarkState = nodeBenchmarkState_New;
                        isBenchmarkRead = true;
                    }

                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: speed {MultiThread} on {Threads} threads, {SingleThread} on one", nameof(NodeJobManager), benchmarkSpecification.MultiThread ?? 0, benchmarkSpecification.Threads ?? 0, benchmarkSpecification.SingleThread ?? 0);
                }
            }

            // The next look gives the turn back and tells the server.
            Signal();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private async Task StopBenchmarkAsync()
        {
            Task? task;
            lock (@lock)
            {
                cancellationTokenSource_Benchmark?.Cancel();
                task = task_Benchmark;
            }

            if (task is not null)
            {
                await task.ConfigureAwait(false);
            }
        }

        private void SetCpuPercent(int percent)
        {
            if (nodeWorkerHost is null || cpuPercent == percent)
            {
                return;
            }

            cpuPercent = percent;
            nodeWorkerHost.SetCpuPercent(percent);
        }

        private void Signal()
        {
            lock (@lock)
            {
                taskCompletionSource.TrySetResult();
            }
        }

        private bool Start(NodeJobClaimResult nodeJobClaimResult, long leaseTimestamp, bool isResumed)
        {
            lock (@lock)
            {
                nodeWorkerHost!.SpeedSingle = Query.BenchmarkSpecification(BenchmarkState(), nodeSpecification)?.SingleThread;
            }

            NodeJobSupervisor nodeJobSupervisor = new(nodeWorkerHost!, nodeJobChannel, nodeMachine, nodeJobStore, nodeOutboxStore, nodeJobClaimResult, leaseTimestamp, isResumed, timeProvider, delayAsync);
            nodeJobSupervisor.Changed += (s, e) => Changed?.Invoke(this, EventArgs.Empty);
            nodeJobSupervisor.Resumed += (s, e) => Resumed?.Invoke(this, e);

            Task task;
            lock (@lock)
            {
                if (isStopping || canceled.Contains(nodeJobClaimResult.JobId))
                {
                    nodeJobSupervisor.Dispose();
                    return false;
                }

                task = Task.Run(() => nodeJobSupervisor.RunAsync(cancellationTokenSource.Token), CancellationToken.None);
                supervisors.Add((nodeJobSupervisor, task));

                // Said here and not only at the next look: the machine may be removed in the meantime.
                nodeJobChannel.IsJobHeld = true;
            }

            _ = task.ContinueWith(
                x =>
                {
                    if (x.Exception is AggregateException aggregateException)
                    {
                        Serilog.Modify.Log(aggregateException, "{Type}: the supervision of job {JobId} failed", nameof(NodeJobManager), nodeJobSupervisor.JobId);
                    }

                    lock (@lock)
                    {
                        supervisors.RemoveAll(y => ReferenceEquals(y.NodeJobSupervisor, nodeJobSupervisor));
                    }

                    nodeJobSupervisor.Dispose();

                    Signal();
                    Changed?.Invoke(this, EventArgs.Empty);
                },
                CancellationToken.None,
                TaskContinuationOptions.None,
                TaskScheduler.Default);

            Raise();

            return true;
        }

        private void Stopping()
        {
            lock (@lock)
            {
                isStopping = true;
                isJobAvailable = false;
            }
        }

        private NodeJobSupervisor? Supervisor(Guid jobId)
        {
            lock (@lock)
            {
                return supervisors.Find(x => x.NodeJobSupervisor.JobId == jobId).NodeJobSupervisor;
            }
        }

        private List<NodeJobSupervisor> Supervisors()
        {
            lock (@lock)
            {
                return supervisors.ConvertAll(x => x.NodeJobSupervisor);
            }
        }

        // Waits for the running supervisors to end, at most this long.
        private async Task WaitAsync(TimeSpan timeSpan, CancellationToken cancellationToken)
        {
            List<Task> tasks;
            lock (@lock)
            {
                tasks = supervisors.ConvertAll(x => x.Task);
            }

            if (tasks.Count == 0)
            {
                return;
            }

            try
            {
                await Task.WhenAll(tasks).WaitAsync(timeSpan, timeProvider, cancellationToken).ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a job did not end in time", nameof(NodeJobManager));
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // The manager itself was cancelled.
            }
        }

        private void WriteCanceled(NodeJournalEntry nodeJournalEntry, NodeJobReason nodeJobReason)
        {
            if (!nodeOutboxStore.Write(new NodeOutboxEntry(nodeJournalEntry.JobId, nodeJournalEntry.ClaimId, NodeOutboxKind.Canceled, nodeJobReason, null, null, null, null, timeProvider.GetUtcNow())))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the end of job {JobId} could not be written to the outbox", nameof(NodeJobManager), nodeJournalEntry.JobId);
            }
        }
    }
}
