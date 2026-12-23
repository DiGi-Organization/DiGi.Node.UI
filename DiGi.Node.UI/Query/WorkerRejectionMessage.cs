using DiGi.Node.Classes;
using DiGi.Node.Enums;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets why this version of the worker does not run a verified package for a job. Such a job ends as rejected package.
        /// </summary>
        /// <param name="packageManifest">The verified manifest of the package.</param>
        /// <param name="nodeJobLimits">The limits the server gave the job, or null for those of the package.</param>
        /// <returns>The reason, or null when the job may run.</returns>
        public static string? WorkerRejectionMessage(PackageManifest? packageManifest, NodeJobLimits? nodeJobLimits)
        {
            if (packageManifest is null)
            {
                return "The manifest is missing";
            }

            // TODO [NodeToolPackages]: remove once packages of the kind Tool are fetched into the tools folder (phase 3).
            if (packageManifest.Tools is { Count: > 0 })
            {
                return "This version has no tools for steps yet";
            }

            // TODO [NodeStepWorker]: remove once the worker runs steps (DiGi-Organization/DiGi.Node#11).
            if (packageManifest.Kind == PackageKind.Step)
            {
                return "This version does not run steps yet";
            }

            if (packageManifest.Kind != PackageKind.Task)
            {
                return "The package has nothing to run";
            }

            // TODO [NodeBroker]: remove once the tray has the broker, which is built with the first package that needs a data route (06 §3.1).
            if (packageManifest.Capabilities?.Exists(x => x is DiGi.Node.Constants.Capability.GisRead or DiGi.Node.Constants.Capability.FilesReadUserPicked) == true)
            {
                return "This version gives a job no data route";
            }

            // The signed manifest is the outer limit, whatever the server says (D126).
            int? memoryMiB = packageManifest.Limits?.MemoryMaxMiB ?? packageManifest.Limits?.MemoryMiB;
            if (memoryMiB is not > 0)
            {
                return "The memory limit is missing";
            }

            if (nodeJobLimits?.MemoryMiB is int memoryMiB_Job && (memoryMiB_Job <= 0 || memoryMiB_Job > memoryMiB))
            {
                return "The memory limit of the job is above what the package allows";
            }

            return null;
        }
    }
}
