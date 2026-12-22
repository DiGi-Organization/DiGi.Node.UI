using DiGi.Node.Classes;
using System.Collections.Generic;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A package ready to run, or how its job ends without it.
    /// </summary>
    public class NodePackageResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageResult"/> class for a package that is ready.
        /// </summary>
        /// <param name="packageManifest">The verified manifest.</param>
        /// <param name="paths">The place of each file on this computer, by its path in the manifest.</param>
        public NodePackageResult(PackageManifest packageManifest, IReadOnlyDictionary<string, string> paths)
        {
            PackageManifest = packageManifest;
            Paths = paths;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageResult"/> class for a package that cannot be used.
        /// </summary>
        /// <param name="nodeWorkerOutcome">How the job ends.</param>
        public NodePackageResult(NodeWorkerOutcome nodeWorkerOutcome)
        {
            NodeWorkerOutcome = nodeWorkerOutcome;
        }

        /// <summary>
        /// Gets how the job ends, or null when the package is ready.
        /// </summary>
        public NodeWorkerOutcome? NodeWorkerOutcome { get; }

        /// <summary>
        /// Gets the verified manifest, or null when the package cannot be used.
        /// </summary>
        public PackageManifest? PackageManifest { get; }

        /// <summary>
        /// Gets the place of each file on this computer, by its path in the manifest, or null when the package cannot be used.
        /// </summary>
        public IReadOnlyDictionary<string, string>? Paths { get; }
    }
}
