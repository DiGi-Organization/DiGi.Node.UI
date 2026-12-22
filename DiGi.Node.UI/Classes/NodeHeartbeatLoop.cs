using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The heartbeat of a paired machine (04 §3): it reports what the machine is doing, long-polls while there is room for a job and keeps the last answer. One request is in flight at a time.
    /// <para>With a <see cref="NodeJobManager"/> it also reports the sandbox check, the runtime and the held jobs, and hands every answer to the manager.</para>
    /// <para><see cref="Signal(bool)"/> and the properties are thread-safe. <see cref="HeartbeatChanged"/> is raised on the thread of the loop.</para>
    /// <para>The delay is used for the pause between two requests and for the look at the local activity while a request is held, so a replacement must not end at once for that look (<see cref="Timing.ActivityWatch"/>).</para>
    /// </summary>
    public class NodeHeartbeatLoop
    {
        private readonly Func<TimeSpan, CancellationToken, Task>? delayAsync;

        private readonly Func<NodeSettingOptions> func_NodeSettingOptions;

        private readonly NodeJobManager? nodeJobManager;

        private readonly Lock @lock = new();

        private readonly INodeMachine nodeMachine;

        private readonly NodeSession nodeSession;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        private readonly TimeProvider? timeProvider;

        private int earlyAnswers;

        private int failures;

        private bool isDeliveredKnown;

        private bool isDelivered;

        private bool isSpecificationDue = true;

        private bool isUpdateRequired;

        // Set once the tray installs an update; completed by the first answer to a heartbeat that says so.
        private TaskCompletionSource? taskCompletionSource_Updating;

        private string? minimumVersion;

        private NodeBusyReason nodeBusyReason;

        private NodeHeartbeatResult? nodeHeartbeatResult;

        private NodeSpecification? nodeSpecification;

        // The computer as Windows describes it, without its score. Used by the loop only.
        private NodeSpecification? nodeSpecification_Machine;

        private NodeState nodeState;

        private int refusals;

        private DateTimeOffset specificationCollectedAt;

        private string? specificationHash;

        private string? specificationHash_Sent;

        private TaskCompletionSource taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeHeartbeatLoop"/> class.
        /// </summary>
        /// <param name="nodeMachine">The computer the heartbeat describes.</param>
        /// <param name="nodeSession">The session of the machine.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        /// <param name="func_NodeSettingOptions">Gives the settings in use; it is called on the thread of the loop.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">How to wait, or null to wait on the clock.</param>
        /// <param name="nodeJobManager">The jobs of this machine, or null when this version runs none.</param>
        public NodeHeartbeatLoop(INodeMachine nodeMachine, NodeSession nodeSession, NodeWebAPIClient nodeWebAPIClient, Func<NodeSettingOptions> func_NodeSettingOptions, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null, NodeJobManager? nodeJobManager = null)
        {
            this.nodeMachine = nodeMachine;
            this.nodeSession = nodeSession;
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.func_NodeSettingOptions = func_NodeSettingOptions;
            this.timeProvider = timeProvider;
            this.delayAsync = delayAsync;
            this.nodeJobManager = nodeJobManager;
        }

        /// <summary>
        /// Occurs after a heartbeat got an answer or failed, and when the activity or the specification of the machine changed.
        /// </summary>
        public event EventHandler? HeartbeatChanged;

        /// <summary>
        /// Gets whether the last heartbeat got through, or null before the first one ended.
        /// </summary>
        public bool? IsDelivered
        {
            get
            {
                lock (@lock)
                {
                    return isDeliveredKnown ? isDelivered : null;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the server asks for a newer version of the tray.
        /// </summary>
        public bool IsUpdateRequired
        {
            get
            {
                lock (@lock)
                {
                    return isUpdateRequired;
                }
            }
        }

        /// <summary>
        /// Gets the lowest version the server gives jobs to, when <see cref="IsUpdateRequired"/> is true.
        /// </summary>
        public string? MinimumVersion
        {
            get
            {
                lock (@lock)
                {
                    return minimumVersion;
                }
            }
        }

        /// <summary>
        /// Gets the reason the machine claims nothing, as it was last looked at.
        /// </summary>
        public NodeBusyReason NodeBusyReason
        {
            get
            {
                lock (@lock)
                {
                    return nodeBusyReason;
                }
            }
        }

        /// <summary>
        /// Gets the last answer of the server, or null before the first one. A heartbeat that fails keeps it.
        /// </summary>
        public NodeHeartbeatResult? NodeHeartbeatResult
        {
            get
            {
                lock (@lock)
                {
                    return nodeHeartbeatResult;
                }
            }
        }

        /// <summary>
        /// Gets the specification of the machine as it was last collected, or null.
        /// </summary>
        public NodeSpecification? NodeSpecification
        {
            get
            {
                lock (@lock)
                {
                    return nodeSpecification;
                }
            }
        }

        /// <summary>
        /// Gets the state of the machine as it was last looked at.
        /// </summary>
        public NodeState NodeState
        {
            get
            {
                lock (@lock)
                {
                    return nodeState;
                }
            }
        }

        /// <summary>
        /// Runs until cancelled. A failure of one round is logged and the next round follows.
        /// </summary>
        /// <param name="cancellationToken">The token that ends the loop.</param>
        /// <returns>A task that ends only with the cancellation.</returns>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                (TimeSpan Pause, TimeSpan Hold, Task Signal) wait;
                try
                {
                    wait = await RoundAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: a heartbeat failed", nameof(NodeHeartbeatLoop));

                    Task task_Signal = NextSignal();
                    TimeSpan pause = Backoff(null, out TimeSpan hold);
                    wait = (pause, hold, task_Signal);
                }

                await PauseAsync(wait.Pause, wait.Hold, wait.Signal, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Says that something changed on this machine: a held request is cancelled and a fresh heartbeat is sent at once. A wait the server asked for is not shortened.
        /// </summary>
        /// <param name="collectSpecification">Whether the specification is collected again first, as after a resume from sleep.</param>
        public void Signal(bool collectSpecification = false)
        {
            lock (@lock)
            {
                isSpecificationDue |= collectSpecification;
                taskCompletionSource.TrySetResult();
            }
        }

        /// <summary>
        /// Tells the server that this machine installs an update, so that it shows as busy and is offered nothing.
        /// </summary>
        /// <param name="timeout">The longest time to wait for the answer; the update goes on without it.</param>
        /// <param name="cancellationToken">The token that cancels the wait.</param>
        /// <returns>True when the server answered.</returns>
        public async Task<bool> TellUpdatingAsync(TimeSpan timeout, CancellationToken cancellationToken = default)
        {
            Task task;
            lock (@lock)
            {
                taskCompletionSource_Updating ??= new(TaskCreationOptions.RunContinuationsAsynchronously);
                task = taskCompletionSource_Updating.Task;
            }

            Signal();
            try
            {
                await task.WaitAsync(timeout, timeProvider ?? TimeProvider.System, cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch (TimeoutException)
            {
                return false;
            }
        }

        // The pause after a heartbeat that did not get through: doubled with every failure in a row, with jitter, and never
        // shorter than the server asked for.
        private TimeSpan Backoff(TimeSpan? retryAfter, out TimeSpan hold)
        {
            failures++;

            // Shortened by up to a fifth, so that machines that lost the server together do not come back together.
            TimeSpan result = Query.RetryDelay(failures, nodeSession.IsJobHeld ? Timing.FirstHeldRetry : Timing.FirstRetry, nodeSession.IsJobHeld ? Timing.LongestHeldRetry : Timing.LongestRetry) * (1 - (0.2 * Random.Shared.NextDouble()));

            hold = TimeSpan.Zero;
            if (retryAfter is TimeSpan timeSpan && timeSpan > TimeSpan.Zero)
            {
                hold = timeSpan < Timing.LongestRetryAfter ? timeSpan : Timing.LongestRetryAfter;
                result = result < hold ? hold : result;
            }

            Deliver(false);

            return result;
        }

        private void CollectSpecification()
        {
            DateTimeOffset now = Now();

            bool isDue;
            lock (@lock)
            {
                TimeSpan age = now - specificationCollectedAt;
                isDue = isSpecificationDue || age < TimeSpan.Zero || age >= Timing.SpecificationAge;

                // Cleared before the reading, so that a resume during it asks for another one.
                isSpecificationDue = false;
            }

            if (isDue)
            {
                nodeSpecification_Machine = nodeMachine.Specification();
            }
            else if (nodeJobManager is null)
            {
                return;
            }

            // The score can be new although the computer was not read again.
            NodeSpecification? nodeSpecification_Collected = nodeJobManager is null ? nodeSpecification_Machine : nodeJobManager.WithBenchmark(nodeSpecification_Machine);
            string? specificationHash_Collected = DiGi.Node.Query.SpecificationHash(nodeSpecification_Collected);

            bool changed;
            lock (@lock)
            {
                changed = specificationHash_Collected != specificationHash;
                nodeSpecification = nodeSpecification_Collected;
                specificationHash = specificationHash_Collected;
                if (isDue)
                {
                    specificationCollectedAt = now;
                }
            }

            if (changed)
            {
                HeartbeatChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
        {
            return delayAsync is not null ? delayAsync(delay, cancellationToken) : Task.Delay(delay, timeProvider ?? TimeProvider.System, cancellationToken);
        }

        private void Deliver(bool delivered)
        {
            lock (@lock)
            {
                isDeliveredKnown = true;
                isDelivered = delivered;
            }

            HeartbeatChanged?.Invoke(this, EventArgs.Empty);
        }

        // Looks at the machine and keeps what it says.
        private (NodeState NodeState, NodeBusyReason NodeBusyReason) Look(NodeSettingOptions nodeSettingOptions, int? availableMemoryMiB)
        {
            (NodeState NodeState, NodeBusyReason NodeBusyReason) result = Query.NodeActivity(nodeSettingOptions, nodeMachine.IsOnBattery(), nodeMachine.IdleTime(), availableMemoryMiB, Query.NodeBudget(nodeSettingOptions, NodeSpecification));
            if (nodeJobManager is not null)
            {
                result = nodeJobManager.Activity(result.NodeState, result.NodeBusyReason);
            }

            bool changed;
            lock (@lock)
            {
                if (taskCompletionSource_Updating is not null)
                {
                    result = (NodeState.Updating, NodeBusyReason.Undefined);
                }

                changed = result != (nodeState, nodeBusyReason);
                (nodeState, nodeBusyReason) = result;
            }

            if (changed)
            {
                HeartbeatChanged?.Invoke(this, EventArgs.Empty);
            }

            return result;
        }

        // The task the next signal completes; a signal given before this call counts as seen.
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

        private DateTimeOffset Now()
        {
            return (timeProvider ?? TimeProvider.System).GetUtcNow();
        }

        // The hold is waited out in full; a signal ends the rest of the pause.
        private async Task PauseAsync(TimeSpan pause, TimeSpan hold, Task task_Signal, CancellationToken cancellationToken)
        {
            if (hold > TimeSpan.Zero)
            {
                await DelayAsync(hold, cancellationToken).ConfigureAwait(false);
            }

            TimeSpan rest = pause - hold;
            if (rest <= TimeSpan.Zero || task_Signal.IsCompleted)
            {
                return;
            }

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Task task_Delay = DelayAsync(rest, cancellationTokenSource.Token);
            await Task.WhenAny(task_Delay, task_Signal).ConfigureAwait(false);
            await cancellationTokenSource.CancelAsync().ConfigureAwait(false);

            cancellationToken.ThrowIfCancellationRequested();
        }

        // What the machine says about itself now.
        private NodeHeartbeatRequest Request(NodeSettingOptions nodeSettingOptions, int? availableMemoryMiB, (NodeState NodeState, NodeBusyReason NodeBusyReason) activity, NodeSpecification? nodeSpecification_Sent)
        {
            string runtimeVersion = System.Environment.Version.ToString();
            NodeHeartbeatSettings nodeHeartbeatSettings = new(nodeSettingOptions.MaxCpuPercent, nodeSettingOptions.MaxMemoryPercent, nodeSettingOptions.OnlyWhenIdle, nodeSettingOptions.RunOnBattery, nodeSettingOptions.AcceptSharedJobs, nodeSettingOptions.OwnerJobsFirst);

            // Without a host of workers the tray never claims that the sandbox check passed, and it holds no job.
            return new NodeHeartbeatRequest(
                nodeWebAPIClient.ApplicationVersion,
                nodeJobManager?.WorkerVersion,
                runtimeVersion,
                nodeJobManager?.RuntimeApi,
                System.Environment.MachineName,
                nodeSettingOptions.DisplayName,
                activity.NodeState,
                activity.NodeBusyReason,
                nodeJobManager?.SandboxOk,
                nodeJobManager?.HeldJobs() ?? [],
                Query.NodeBudget(nodeSettingOptions, NodeSpecification),
                availableMemoryMiB,
                nodeMachine.CpuPercent(),
                specificationHash,
                nodeSpecification_Sent,
                nodeMachine.IsOnBattery(),
                null,
                null,
                nodeHeartbeatSettings);
        }

        // One heartbeat. Answers how long to wait before the next one and the signal that ends that wait.
        private async Task<(TimeSpan Pause, TimeSpan Hold, Task Signal)> RoundAsync(CancellationToken cancellationToken)
        {
            string? token = await nodeSession.GetTokenAsync(cancellationToken).ConfigureAwait(false);

            // Taken before the machine is looked at, so that a change from here on is not lost.
            Task task_Signal = NextSignal();

            CollectSpecification();

            NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions();
            int? availableMemoryMiB = nodeMachine.AvailableMemoryMiB();
            (NodeState NodeState, NodeBusyReason NodeBusyReason) activity = Look(nodeSettingOptions, availableMemoryMiB);

            if (token is null)
            {
                TimeSpan delay = nodeSession.NextAttemptAt is DateTimeOffset dateTimeOffset ? dateTimeOffset - Now() : Timing.FirstRetry;
                delay = TimeSpan.FromTicks(Math.Clamp(delay.Ticks, TimeSpan.TicksPerSecond, Timing.LongestRetry.Ticks));

                Deliver(false);

                return (delay, TimeSpan.Zero, task_Signal);
            }

            NodeHeartbeatResult? nodeHeartbeatResult_Previous = NodeHeartbeatResult;
            (int waitSeconds, _) = Query.HeartbeatTiming(activity.NodeState, activity.NodeBusyReason, nodeHeartbeatResult_Previous?.MaxWaitSeconds ?? Timing.FirstMaxWaitSeconds, nodeHeartbeatResult_Previous?.NextHeartbeatSeconds ?? 0);

            // Sent only when it changed since the server last got it, or the server asked for it.
            string? specificationHash_Request = specificationHash;
            bool specificationIncluded = specificationHash_Request != specificationHash_Sent || nodeHeartbeatResult_Previous?.SpecificationRequested == true;

            NodeHeartbeatRequest nodeHeartbeatRequest = Request(nodeSettingOptions, availableMemoryMiB, activity, specificationIncluded ? NodeSpecification : null);

            DateTimeOffset startedAt = Now();

            NodeWebAPIResult<NodeHeartbeatResult>? nodeWebAPIResult = await SendAsync(nodeHeartbeatRequest, token, waitSeconds, activity, task_Signal, cancellationToken).ConfigureAwait(false);
            if (nodeWebAPIResult is null)
            {
                // Cancelled for a change: the next one goes at once.
                return (TimeSpan.Zero, TimeSpan.Zero, task_Signal);
            }

            if (nodeWebAPIResult.IsSuccess)
            {
                NodeHeartbeatResult nodeHeartbeatResult_Answer = nodeWebAPIResult.Value!;

                failures = 0;
                refusals = 0;
                if (specificationIncluded)
                {
                    specificationHash_Sent = specificationHash_Request;
                }

                lock (@lock)
                {
                    nodeHeartbeatResult = nodeHeartbeatResult_Answer;
                    isUpdateRequired = nodeHeartbeatResult_Answer.Code == DiGi.Node.Constants.NodeErrorCode.UpdateRequired;
                    minimumVersion = isUpdateRequired ? nodeHeartbeatResult_Answer.MinimumVersion : null;

                    if (activity.NodeState == NodeState.Updating)
                    {
                        taskCompletionSource_Updating?.TrySetResult();
                    }
                }

                if (nodeJobManager is not null)
                {
                    // A connection that is back resumes the interrupted jobs at once.
                    if (IsDelivered == false)
                    {
                        nodeJobManager.Wake();
                    }

                    nodeJobManager.Accept(nodeHeartbeatResult_Answer, Query.NodeBudget(nodeSettingOptions, NodeSpecification));
                }

                Deliver(true);

                (_, TimeSpan pause) = Query.HeartbeatTiming(activity.NodeState, activity.NodeBusyReason, nodeHeartbeatResult_Answer.MaxWaitSeconds, nodeHeartbeatResult_Answer.NextHeartbeatSeconds);

                // A server with something to say answers at once. What this version cannot act on, it would hear about in
                // a loop: a second early answer in a row waits like a plain heartbeat.
                TimeSpan elapsed = Now() - startedAt;
                TimeSpan half = TimeSpan.FromSeconds(waitSeconds / 2.0);
                if (waitSeconds > 0 && elapsed < (half < Timing.EarlyAnswer ? half : Timing.EarlyAnswer))
                {
                    earlyAnswers++;

                    (_, TimeSpan pause_Plain) = Query.HeartbeatTiming(NodeState.Undefined, NodeBusyReason.Undefined, 0, nodeHeartbeatResult_Answer.NextHeartbeatSeconds);
                    TimeSpan pause_Early = earlyAnswers == 1 ? Timing.EarlyAnswerPause : pause_Plain;
                    pause = pause < pause_Early ? pause_Early : pause;
                }
                else
                {
                    earlyAnswers = 0;
                }

                return (pause, TimeSpan.Zero, task_Signal);
            }

            if (nodeWebAPIResult.StatusCode == 401)
            {
                // Only the refused token goes; a newer one stays.
                nodeSession.Invalidate(token);

                refusals++;
                if (refusals == 1)
                {
                    return (TimeSpan.Zero, TimeSpan.Zero, task_Signal);
                }

                // New sessions that are refused again and again must not follow each other at once.
                TimeSpan delay = Query.RetryDelay(refusals - 1, Timing.FirstRetry, Timing.LongestRetry);

                if (IsDelivered != false)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the heartbeat is refused with new sessions too (code {Code})", nameof(NodeHeartbeatLoop), nodeWebAPIResult.Code ?? string.Empty);
                }

                Deliver(false);

                return (delay, delay, task_Signal);
            }

            if (nodeWebAPIResult.StatusCode == 426)
            {
                lock (@lock)
                {
                    isUpdateRequired = true;
                    minimumVersion = nodeWebAPIResult.MinimumVersion;
                }

                failures = 0;
                Deliver(true);

                return (Timing.LongestRetry, TimeSpan.Zero, task_Signal);
            }

            if (IsDelivered != false)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the heartbeat did not get through (status {Status}, code {Code})", nameof(NodeHeartbeatLoop), nodeWebAPIResult.StatusCode, nodeWebAPIResult.Code ?? string.Empty);
            }

            TimeSpan pause_Backoff = Backoff(nodeWebAPIResult.RetryAfter, out TimeSpan hold);

            return (pause_Backoff, hold, task_Signal);
        }

        // Sends one heartbeat. While the server holds it, a signal or a change of the activity cancels it: the answer is null.
        private async Task<NodeWebAPIResult<NodeHeartbeatResult>?> SendAsync(NodeHeartbeatRequest nodeHeartbeatRequest, string token, int waitSeconds, (NodeState NodeState, NodeBusyReason NodeBusyReason) activity, Task task_Signal, CancellationToken cancellationToken)
        {
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Task<NodeWebAPIResult<NodeHeartbeatResult>> task = nodeWebAPIClient.HeartbeatAsync(nodeHeartbeatRequest, token, waitSeconds, cancellationTokenSource.Token);

            try
            {
                while (waitSeconds > 0 && !task.IsCompleted)
                {
                    using CancellationTokenSource cancellationTokenSource_Watch = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                    Task task_Delay = DelayAsync(Timing.ActivityWatch, cancellationTokenSource_Watch.Token);
                    await Task.WhenAny(task, task_Signal, task_Delay).ConfigureAwait(false);
                    await cancellationTokenSource_Watch.CancelAsync().ConfigureAwait(false);

                    cancellationToken.ThrowIfCancellationRequested();

                    if (task.IsCompleted)
                    {
                        break;
                    }

                    // A changed processor load alone never cancels a held request (04 §3.5).
                    if (task_Signal.IsCompleted || Look(func_NodeSettingOptions(), nodeMachine.AvailableMemoryMiB()) != activity)
                    {
                        await cancellationTokenSource.CancelAsync().ConfigureAwait(false);
                        break;
                    }
                }
            }
            catch
            {
                // A look that throws must not leave the request behind: the next heartbeat would be a second one in flight.
                await cancellationTokenSource.CancelAsync().ConfigureAwait(false);
                throw;
            }

            try
            {
                return await task.ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
            {
                return null;
            }
        }
    }
}
