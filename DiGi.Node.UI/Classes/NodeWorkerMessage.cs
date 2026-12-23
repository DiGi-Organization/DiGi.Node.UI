using DiGi.Node.Enums;
using DiGi.Node.Runtime.Enums;
using DiGi.Node.UI.Enums;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// One checked line of the worker. Its texts come from job code and are only shown or passed on, never read as DiGi objects.
    /// </summary>
    public class NodeWorkerMessage
    {
        /// <summary>
        /// Gets what the line says.
        /// </summary>
        public NodeWorkerMessageType NodeWorkerMessageType { get; init; }

        /// <summary>
        /// Gets the sandbox the worker found itself in; set for a started worker.
        /// </summary>
        public NodeSandboxMode NodeSandboxMode { get; init; }

        /// <summary>
        /// Gets the level of a log line.
        /// </summary>
        public NodeLogLevel NodeLogLevel { get; init; }

        /// <summary>
        /// Gets the number of a checkpoint, or of a file within its output.
        /// </summary>
        public long Id { get; init; }

        /// <summary>
        /// Gets the number of finished units.
        /// </summary>
        public long Current { get; init; }

        /// <summary>
        /// Gets the number of all units, or null when unknown.
        /// </summary>
        public long? Total { get; init; }

        /// <summary>
        /// Gets the text of a progress, a log line or an error, or null.
        /// </summary>
        public string? Message { get; init; }

        /// <summary>
        /// Gets the checkpoint or the result as JSON text, or null for a job without a result.
        /// </summary>
        public string? Json { get; init; }

        /// <summary>
        /// Gets the type of an error, or null.
        /// </summary>
        public string? ErrorType { get; init; }

        /// <summary>
        /// Gets the name of an output, or null.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Gets the label of an output file, or null for objects. It is not checked and never a path.
        /// </summary>
        public string? FileName { get; init; }

        /// <summary>
        /// Gets the media type of an output file, or null for objects.
        /// </summary>
        public string? MediaType { get; init; }

        /// <summary>
        /// Gets a value indicating whether the job failed because it got no more memory.
        /// </summary>
        public bool IsOutOfMemory { get; init; }
    }
}
