using DiGi.Node.Enums;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What the diagnostics of the tray say. It holds no input, result or token; the text made of it is redacted as well.
    /// </summary>
    public class NodeDiagnostics
    {
        /// <summary>
        /// Gets the time the diagnostics were collected, or null.
        /// </summary>
        public DateTimeOffset? CreatedAt { get; init; }

        /// <summary>
        /// Gets the version of the tray, or null.
        /// </summary>
        public string? ApplicationVersion { get; init; }

        /// <summary>
        /// Gets the version of the worker, or null.
        /// </summary>
        public string? WorkerVersion { get; init; }

        /// <summary>
        /// Gets the version of the runtime contract, or null.
        /// </summary>
        public int? RuntimeApi { get; init; }

        /// <summary>
        /// Gets the version of Windows, or null.
        /// </summary>
        public string? OsVersion { get; init; }

        /// <summary>
        /// Gets a value indicating whether this version has a part that runs packages.
        /// </summary>
        public bool HasWorkerHost { get; init; }

        /// <summary>
        /// Gets the result of the sandbox check, or null before one.
        /// </summary>
        public bool? SandboxOk { get; init; }

        /// <summary>
        /// Gets the state of the connection.
        /// </summary>
        public NodeSessionState NodeSessionState { get; init; }

        /// <summary>
        /// Gets whether the last heartbeat got through, or null before the first one.
        /// </summary>
        public bool? IsDelivered { get; init; }

        /// <summary>
        /// Gets the reason the machine claims nothing.
        /// </summary>
        public NodeBusyReason NodeBusyReason { get; init; }

        /// <summary>
        /// Gets a value indicating whether the user paused the machine.
        /// </summary>
        public bool IsPaused { get; init; }

        /// <summary>
        /// Gets the held jobs, of which only the id and the state are written.
        /// </summary>
        public List<NodeJobInfo>? NodeJobInfos { get; init; }

        /// <summary>
        /// Gets the last lines of the log of the tray, or null when the log could not be read.
        /// </summary>
        public List<string>? LogLines { get; init; }
    }
}
