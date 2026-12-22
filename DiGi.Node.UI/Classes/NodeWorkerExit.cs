using DiGi.Node.Classes;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What the tray saw when a worker ended.
    /// </summary>
    public class NodeWorkerExit
    {
        /// <summary>
        /// Gets the last result or error the worker reported, or null when it ended without one.
        /// </summary>
        public NodeWorkerMessage? NodeWorkerMessage { get; init; }

        /// <summary>
        /// Gets the exit code of the process, or null when unknown.
        /// </summary>
        public uint? ExitCode { get; init; }

        /// <summary>
        /// Gets a value indicating whether the tray asked the job to stop or killed it for another reason than its time limit.
        /// </summary>
        public bool IsStopRequested { get; init; }

        /// <summary>
        /// Gets a value indicating whether the job reached its wall-clock limit.
        /// </summary>
        public bool IsTimedOut { get; init; }

        /// <summary>
        /// Gets a value indicating whether Windows reported that the job reached its memory limit.
        /// </summary>
        public bool IsMemoryLimitHit { get; init; }

        /// <summary>
        /// Gets a value indicating whether the worker wrote a line it never writes.
        /// </summary>
        public bool IsProtocolBroken { get; init; }

        /// <summary>
        /// Gets what the job used, or null.
        /// </summary>
        public NodeJobMeasures? NodeJobMeasures { get; init; }
    }
}
