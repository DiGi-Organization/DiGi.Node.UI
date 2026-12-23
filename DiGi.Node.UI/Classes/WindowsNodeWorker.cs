using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Runtime.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A job that runs in its sandbox. Everything the worker writes counts as hostile: its lines are checked, limited in size and slowed down, and reported a few times a second whatever it sends.
    /// </summary>
    internal sealed class WindowsNodeWorker : INodeWorker
    {
        // Above this the worker waits; the pipe then holds it back.
        private const int LinesPerTick = 1000;

        // More than a message to the server takes; the oldest go first.
        private const int WaitingLogLines = 200;

        private const int ErrorTextBytes = 16 * 1024;

        private static readonly TimeSpan drainTimeout = TimeSpan.FromSeconds(5);

        // How long the first messages wait for somebody who listens.
        private static readonly TimeSpan listenerTimeout = TimeSpan.FromSeconds(2);

        private static readonly TimeSpan tick = TimeSpan.FromMilliseconds(250);

        private readonly TimeSpan cancelGrace;
        private readonly CancellationTokenSource cancellationTokenSource = new();
        private readonly byte[] errorBytes = new byte[ErrorTextBytes];
        private readonly Lock @lock = new();
        private readonly List<string> logLines = [];
        private readonly Dictionary<(string, long), NodeWorkerMessage> nodeWorkerMessages_Output = [];
        private readonly NodeSandbox nodeSandbox;
        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);
        private readonly TaskCompletionSource<NodeWorkerOutcome> taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly int? speedSingle;
        private readonly int threads;
        private readonly TimeSpan? wallClock;
        private string? checkpointJson;
        private long? checkpointId;
        private long errorLength;
        private bool isCollecting;
        private bool isProtocolBroken;
        private bool isStarted;
        private bool isStopRequested;
        private bool isTimedOut;
        private int lineCount;
        private double startedAt;
        private NodeWorkerMessage? nodeWorkerMessage_End;
        private NodeWorkerMessage? nodeWorkerMessage_Progress;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeWorker"/> class.
        /// </summary>
        /// <param name="nodeSandbox">The sandbox with the process. This object disposes it.</param>
        /// <param name="nodeSandboxMode">The sandbox the worker has to report.</param>
        /// <param name="threads">The number of threads the job got.</param>
        /// <param name="speedSingle">The score of this computer on one thread, for the measures, or null.</param>
        /// <param name="usesGpu">Whether the job uses the graphics processor.</param>
        /// <param name="wallClock">The longest run, without time asleep, or null.</param>
        /// <param name="cancelGrace">The time between asking the job to stop at its time limit and ending it.</param>
        public WindowsNodeWorker(NodeSandbox nodeSandbox, NodeSandboxMode nodeSandboxMode, int threads, int? speedSingle, bool usesGpu, TimeSpan? wallClock, TimeSpan cancelGrace)
        {
            this.nodeSandbox = nodeSandbox;
            NodeSandboxMode = nodeSandboxMode;
            this.threads = threads;
            this.speedSingle = speedSingle;
            this.wallClock = wallClock;
            this.cancelGrace = cancelGrace;
            UsesGpu = usesGpu;
        }

        /// <inheritdoc/>
        public event EventHandler<NodeWorkerReport>? Reported;

        /// <inheritdoc/>
        public bool IsCollecting
        {
            get
            {
                lock (@lock)
                {
                    return isCollecting;
                }
            }
        }

        /// <summary>
        /// Gets what takes the outputs of a step when it has finished, or null for a task.
        /// </summary>
        public NodeOutputCollector? NodeOutputCollector { get; init; }

        /// <summary>
        /// Gets the names of the outputs the manifest declares; none for a task.
        /// </summary>
        public IReadOnlyList<string> OutputNames { get; init; } = [];

        /// <summary>
        /// Gets the output files the worker told so far, in their order.
        /// </summary>
        public IReadOnlyList<NodeWorkerMessage> Outputs
        {
            get
            {
                lock (@lock)
                {
                    return [.. nodeWorkerMessages_Output.Values];
                }
            }
        }

        /// <inheritdoc/>
        public Task<NodeWorkerOutcome> Completion => taskCompletionSource.Task;

        /// <summary>
        /// Gets the end of what the worker wrote to its error output. It is text of the job and is never trusted.
        /// </summary>
        public string ErrorText
        {
            get
            {
                lock (@lock)
                {
                    int length = (int)Math.Min(errorLength, ErrorTextBytes);
                    int start = errorLength > ErrorTextBytes ? (int)(errorLength % ErrorTextBytes) : 0;
                    byte[] bytes = new byte[length];
                    Array.Copy(errorBytes, start, bytes, 0, length - start);
                    Array.Copy(errorBytes, 0, bytes, length - start, start);
                    return Encoding.UTF8.GetString(bytes);
                }
            }
        }

        /// <inheritdoc/>
        public bool AllowOnBattery { get; init; } = true;

        /// <inheritdoc/>
        public NodeSandboxMode NodeSandboxMode { get; }

        /// <summary>
        /// Gets the number of the process.
        /// </summary>
        public int ProcessId => nodeSandbox.NodeSandboxProcess!.ProcessId;

        /// <inheritdoc/>
        public bool UsesGpu { get; }

        /// <inheritdoc/>
        public void Cancel()
        {
            lock (@lock)
            {
                if (isStopRequested || Completion.IsCompleted)
                {
                    return;
                }

                isStopRequested = true;
            }

            _ = SendAsync(new JsonObject() { [WorkerMessage.Type] = WorkerMessage.Cancel }.ToJsonString());
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            // The run sees the end of the process and takes everything back.
            Kill();
        }

        /// <inheritdoc/>
        public void Kill()
        {
            lock (@lock)
            {
                if (Completion.IsCompleted)
                {
                    return;
                }

                isStopRequested = true;
            }

            // Also ends the collecting of the outputs, when no process is left to end.
            cancellationTokenSource.Cancel();
            Terminate();
        }

        /// <summary>
        /// Sends the job to the resumed process and follows it to its end. Called once.
        /// </summary>
        /// <param name="line">The line that says what to run.</param>
        public void Run(string line)
        {
            _ = RunAsync(line);
        }

        private static double Now()
        {
            // The time asleep does not count, neither for the limit nor for the measures.
            _ = NativeMethods.QueryUnbiasedInterruptTime(out ulong time);
            return TimeSpan.FromTicks((long)time).TotalSeconds;
        }

        private async Task RunAsync(string line)
        {
            NodeWorkerOutcome nodeWorkerOutcome;
            try
            {
                nodeWorkerOutcome = await FollowAsync(line).ConfigureAwait(false);
                if (NodeOutputCollector is not null && nodeWorkerOutcome.Kind == NodeOutboxKind.Complete)
                {
                    nodeWorkerOutcome = await CollectAsync(NodeOutputCollector, nodeWorkerOutcome).ConfigureAwait(false);
                }
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: a worker could not be followed to its end", nameof(WindowsNodeWorker));
                nodeWorkerOutcome = Query.NodeWorkerOutcome(null);
            }

            // Before the end is told: the next start finds the processors, the memory and the profile free.
            try
            {
                nodeSandbox.Dispose();
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the sandbox of a job could not be removed", nameof(WindowsNodeWorker));
            }

            taskCompletionSource.TrySetResult(nodeWorkerOutcome);
        }

        // Only when the last process is gone, because the files are checked and then opened: one that still runs could change them in between.
        private async Task<NodeWorkerOutcome> CollectAsync(NodeOutputCollector nodeOutputCollector, NodeWorkerOutcome nodeWorkerOutcome)
        {
            lock (@lock)
            {
                isCollecting = true;
            }

            double endedAt = Now();
            while (nodeSandbox.NodeJobObject!.ActiveProcesses > 0)
            {
                if (Now() - endedAt >= drainTimeout.TotalSeconds)
                {
                    return new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.Crash, null, "Outputs", "A process of the job did not end.", nodeWorkerOutcome.Measures);
                }

                await Task.Delay(10).ConfigureAwait(false);
            }

            return await Task.Run(() => nodeOutputCollector.Collect(nodeSandbox.Directory!, Outputs, nodeWorkerOutcome, cancellationTokenSource.Token)).ConfigureAwait(false);
        }

        private async Task<NodeWorkerOutcome> FollowAsync(string line)
        {
            NodeSandboxProcess nodeSandboxProcess = nodeSandbox.NodeSandboxProcess!;
            NodeJobObject nodeJobObject = nodeSandbox.NodeJobObject!;

            startedAt = Now();
            double? timedOutAt = null;
            _ = SendAsync(line);
            Task task_Output = Task.Run(ReadOutputAsync);
            Task task_Error = Task.Run(ReadErrorAsync);

            while (!nodeSandboxProcess.WaitForExit(TimeSpan.Zero))
            {
                await Task.Delay(tick).ConfigureAwait(false);
                nodeJobObject.IsMemoryLimitHit();
                await FlushAsync().ConfigureAwait(false);

                double now = Now();
                if (timedOutAt is double timedOutAt_Value)
                {
                    if (now - timedOutAt_Value >= cancelGrace.TotalSeconds)
                    {
                        Terminate();
                    }
                }
                else if (wallClock is TimeSpan wallClock_Value && now - startedAt >= wallClock_Value.TotalSeconds)
                {
                    timedOutAt = now;
                    lock (@lock)
                    {
                        isTimedOut = true;
                    }

                    _ = SendAsync(new JsonObject() { [WorkerMessage.Type] = WorkerMessage.Cancel }.ToJsonString());
                }
            }

            double endedAt = Now();
            uint? exitCode = nodeSandboxProcess.ExitCode;

            // What the job started itself ends with it, which also closes the pipes.
            nodeJobObject.Terminate();
            await Task.WhenAll(task_Output, task_Error).WaitAsync(drainTimeout).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            await FlushAsync().ConfigureAwait(false);

            NodeJobMeasures nodeJobMeasures = new(nodeJobObject.PeakMemoryMiB, nodeJobObject.CpuSeconds, endedAt - startedAt, null, null, threads, speedSingle, null);
            bool isMemoryLimitHit = nodeJobObject.IsMemoryLimitHit();
            lock (@lock)
            {
                return Query.NodeWorkerOutcome(new NodeWorkerExit()
                {
                    NodeWorkerMessage = nodeWorkerMessage_End,
                    ExitCode = exitCode,
                    IsStopRequested = isStopRequested,
                    IsTimedOut = isTimedOut,
                    IsMemoryLimitHit = isMemoryLimitHit,
                    IsProtocolBroken = isProtocolBroken,
                    NodeJobMeasures = nodeJobMeasures,
                });
            }
        }

        // Reports what came since the last time, as one report.
        private async Task FlushAsync()
        {
            // The job runs a moment before its supervisor listens: what it says until then is kept, not lost. Not for longer, because a job that saves a checkpoint waits for the answer.
            if (Reported is null && Now() - startedAt < listenerTimeout.TotalSeconds && !nodeSandbox.NodeSandboxProcess!.WaitForExit(TimeSpan.Zero))
            {
                lock (@lock)
                {
                    lineCount = 0;
                }

                return;
            }

            NodeWorkerReport? nodeWorkerReport = null;
            long? id;
            lock (@lock)
            {
                lineCount = 0;
                id = checkpointId;
                if (nodeWorkerMessage_Progress is not null || logLines.Count > 0 || checkpointJson is not null)
                {
                    nodeWorkerReport = new NodeWorkerReport(nodeWorkerMessage_Progress?.Current, nodeWorkerMessage_Progress?.Total, nodeWorkerMessage_Progress?.Message, logLines.Count > 0 ? logLines : null, checkpointJson);
                    nodeWorkerMessage_Progress = null;
                    logLines.Clear();
                    checkpointJson = null;
                    checkpointId = null;
                }
            }

            if (nodeWorkerReport is null)
            {
                return;
            }

            Reported?.Invoke(this, nodeWorkerReport);

            // Only after the tray has it. Not waited for longer when the job does not read: that must not hold up its end.
            if (id is long id_Value)
            {
                await SendAsync(new JsonObject() { [WorkerMessage.Type] = WorkerMessage.CheckpointSaved, [WorkerMessage.Id] = id_Value }.ToJsonString()).WaitAsync(tick).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }

        private async Task ReadErrorAsync()
        {
            byte[] bytes = new byte[4096];
            try
            {
                int count;
                while ((count = await nodeSandbox.NodeSandboxProcess!.Error.ReadAsync(bytes).ConfigureAwait(false)) > 0)
                {
                    lock (@lock)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            errorBytes[errorLength % ErrorTextBytes] = bytes[i];
                            errorLength++;
                        }
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or ObjectDisposedException)
            {
                // The process ended.
            }
        }

        private async Task ReadOutputAsync()
        {
            NodeWorkerLineReader nodeWorkerLineReader = new(nodeSandbox.NodeSandboxProcess!.Output);
            try
            {
                while (await nodeWorkerLineReader.ReadAsync().ConfigureAwait(false) is string line)
                {
                    bool isTooFast;
                    lock (@lock)
                    {
                        if (!TryTake(Create.NodeWorkerMessage(line)))
                        {
                            isProtocolBroken = true;
                            break;
                        }

                        isTooFast = ++lineCount >= LinesPerTick;
                    }

                    if (isTooFast)
                    {
                        await Task.Delay(tick).ConfigureAwait(false);
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or ObjectDisposedException)
            {
                // The process ended.
            }

            bool isBroken;
            lock (@lock)
            {
                isProtocolBroken |= nodeWorkerLineReader.IsBroken;
                isBroken = isProtocolBroken;
            }

            if (isBroken)
            {
                Terminate();
            }
        }

        // A job that does not read its input blocks this until it is ended, so nobody waits for it without a limit.
        private async Task SendAsync(string line)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(string.Concat(line, "\n"));
            await semaphoreSlim.WaitAsync().ConfigureAwait(false);
            try
            {
                await Task.Run(() => nodeSandbox.NodeSandboxProcess!.Input.Write(bytes)).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is IOException or ObjectDisposedException or InvalidOperationException)
            {
                // The process ended.
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        private void Terminate()
        {
            try
            {
                nodeSandbox.NodeJobObject!.Terminate();
            }
            catch (ObjectDisposedException)
            {
                // It ended by itself meanwhile.
            }
        }

        // Called inside the lock. The first line says in which sandbox the worker runs, before any code of the package does.
        private bool TryTake(NodeWorkerMessage? nodeWorkerMessage)
        {
            if (nodeWorkerMessage is null || isStarted == (nodeWorkerMessage.NodeWorkerMessageType == NodeWorkerMessageType.Started))
            {
                return false;
            }

            switch (nodeWorkerMessage.NodeWorkerMessageType)
            {
                case NodeWorkerMessageType.Started:
                    isStarted = true;
                    return nodeWorkerMessage.NodeSandboxMode == NodeSandboxMode;

                case NodeWorkerMessageType.Output:
                    // Only what the manifest declares, each file once and before the end. The worker writes nothing else, so job code did.
                    return nodeWorkerMessage_End is null && OutputNames.Contains(nodeWorkerMessage.Name!) && nodeWorkerMessages_Output.TryAdd((nodeWorkerMessage.Name!, nodeWorkerMessage.Id), nodeWorkerMessage);

                case NodeWorkerMessageType.Progress:
                    nodeWorkerMessage_Progress = nodeWorkerMessage;
                    return true;

                case NodeWorkerMessageType.Log:
                    if (logLines.Count >= WaitingLogLines)
                    {
                        logLines.RemoveAt(0);
                    }

                    logLines.Add(nodeWorkerMessage.NodeLogLevel >= NodeLogLevel.Warning ? string.Concat(nodeWorkerMessage.NodeLogLevel.ToString(), ": ", nodeWorkerMessage.Message) : nodeWorkerMessage.Message!);
                    return true;

                case NodeWorkerMessageType.Checkpoint:
                    checkpointJson = nodeWorkerMessage.Json;
                    checkpointId = nodeWorkerMessage.Id;
                    return true;

                default:
                    nodeWorkerMessage_End = nodeWorkerMessage;
                    return true;
            }
        }
    }
}
