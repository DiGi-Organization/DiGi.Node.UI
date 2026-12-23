using DiGi.Node.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Everything the launcher needs to start the worker of one job. The package was verified and its limits were checked before.
    /// </summary>
    public class NodeWorkerStart
    {
        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId { get; init; }

        /// <summary>
        /// Gets the folder of the job, which stays closed to the job itself.
        /// </summary>
        public string? JobDirectory { get; init; }

        /// <summary>
        /// Gets the verified manifest of the package.
        /// </summary>
        public PackageManifest? PackageManifest { get; init; }

        /// <summary>
        /// Gets the place of each file of the package on this computer, by its path in the manifest.
        /// </summary>
        public IReadOnlyDictionary<string, string>? Paths { get; init; }

        /// <summary>
        /// Gets the checked and unpacked files of each input of a step, by the name of the input, or null for a task. They lie in the folder <see cref="Constants.DirectoryName.Inputs"/> of the job.
        /// </summary>
        public IReadOnlyDictionary<string, IReadOnlyList<string>>? InputPaths { get; init; }

        /// <summary>
        /// Gets the input of the job as JSON text, or null.
        /// </summary>
        public string? InputJson { get; init; }

        /// <summary>
        /// Gets the checkpoint to continue from, or null to start from the beginning.
        /// </summary>
        public string? CheckpointJson { get; init; }

        /// <summary>
        /// Gets what takes the outputs of a step when it has finished, or null for a task.
        /// </summary>
        internal NodeOutputCollector? NodeOutputCollector { get; init; }

        /// <summary>
        /// Gets the memory limit in MiB.
        /// </summary>
        public int MemoryMiB { get; init; }

        /// <summary>
        /// Gets the number of threads the server granted.
        /// </summary>
        public int Threads { get; init; }

        /// <summary>
        /// Gets the score of this computer on one thread, or null when it was not measured. It is only passed on with the measures.
        /// </summary>
        public int? SpeedSingle { get; init; }

        /// <summary>
        /// Gets the longest time the job may run, without time asleep, or null for no limit.
        /// </summary>
        public TimeSpan? WallClock { get; init; }
    }
}
