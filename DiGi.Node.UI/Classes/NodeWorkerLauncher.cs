using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Starts workers in their sandboxes and keeps all of them inside one budget. It never starts one without a sandbox (07 §4).
    /// </summary>
    internal sealed class NodeWorkerLauncher : IDisposable
    {
        // The limit of the budget is a backstop only: reaching it fails any job, not the greedy one, so the limits of the jobs always act first (18 §12.1).
        private const int BackstopMiB = 512;

        // ALL APPLICATION PACKAGES and ALL RESTRICTED APPLICATION PACKAGES: a plain AppContainer needs the first, LPAC the second.
        private static readonly string[] sids_Packages = ["S-1-15-2-1", "S-1-15-2-2"];

        private readonly Lock @lock = new();
        private readonly Dictionary<Guid, int> memoryMiBs = [];
        private readonly NodeCoreAllocator nodeCoreAllocator;
        private readonly string path;
        private readonly string profilePrefix;
        private bool isDisposed;
        private NodeCapability? nodeCapability;
        private NodeJobObject? nodeJobObject;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerLauncher"/> class.
        /// </summary>
        /// <param name="path">The program of the worker. Its folder is opened to sandboxes for reading.</param>
        /// <param name="nodeProcessorCores">The physical cores of the computer.</param>
        /// <param name="profilePrefix">The start of the names of the sandbox profiles.</param>
        public NodeWorkerLauncher(string path, IEnumerable<NodeProcessorCore> nodeProcessorCores, string profilePrefix = ObjectName.SandboxProfilePrefix)
        {
            this.path = path;
            this.profilePrefix = profilePrefix;
            nodeCoreAllocator = new NodeCoreAllocator(nodeProcessorCores);
        }

        /// <summary>
        /// Gets the time between asking a job to stop at its time limit and ending it.
        /// </summary>
        public TimeSpan CancelGrace { get; init; } = Timing.CancelGrace;

        /// <summary>
        /// Gets the security identifier the package cache is opened to, as text, or null before <see cref="TryPrepare"/>.
        /// </summary>
        public string? CapabilitySid => nodeCapability?.SidText;

        /// <summary>
        /// Deletes the profiles that workers of an earlier run left behind. Called before any worker starts.
        /// </summary>
        public void DeleteLeftoverProfiles()
        {
            Modify.DeleteSandboxProfiles(profilePrefix);
        }

        /// <summary>
        /// Ends every worker at once.
        /// </summary>
        public void Dispose()
        {
            lock (@lock)
            {
                isDisposed = true;
                nodeJobObject?.Dispose();
                nodeJobObject = null;
            }
        }

        /// <summary>
        /// Sets the processor share of all jobs together. It counts at once, also for running jobs.
        /// </summary>
        /// <param name="cpuPercent">The share of the whole machine, 1 to 100.</param>
        /// <returns>True on success.</returns>
        public bool TrySetCpuPercent(int cpuPercent)
        {
            lock (@lock)
            {
                return nodeJobObject?.TrySetCpuPercent(cpuPercent) == true;
            }
        }

        /// <summary>
        /// Gets ready to start workers: creates the budget and opens the folder of the worker to sandboxes. Called at every start of the tray, because an update drops those rights.
        /// </summary>
        /// <param name="cpuPercent">The processor share of all jobs together, 1 to 100.</param>
        /// <returns>True when workers can be started.</returns>
        public bool TryPrepare(int cpuPercent)
        {
            lock (@lock)
            {
                if (isDisposed || !File.Exists(path))
                {
                    return false;
                }

                nodeCapability ??= Create.NodeCapability(ObjectName.PackageCacheCapability);
                nodeJobObject ??= Create.NodeJobObject(cpuPercent);
                return nodeCapability is not null && nodeJobObject is not null && Modify.TryGrantSandboxRead(Path.GetDirectoryName(path)!, sids_Packages);
            }
        }

        /// <summary>
        /// Starts the worker of a job: suspended, then into the budget and into its own limits, then resumed. Whatever goes wrong on the way, nothing of it stays behind.
        /// </summary>
        /// <param name="nodeWorkerStart">What to start.</param>
        /// <param name="cancellationToken">The token that cancels the start.</param>
        /// <returns>The running worker, or null when it could not be started.</returns>
        public WindowsNodeWorker? Start(NodeWorkerStart nodeWorkerStart, CancellationToken cancellationToken = default)
        {
            PackageManifest? packageManifest = nodeWorkerStart.PackageManifest;
            NodeSandboxMode nodeSandboxMode = packageManifest?.Sandbox ?? NodeSandboxMode.Undefined;
            if (nodeWorkerStart.JobDirectory is not string jobDirectory || nodeWorkerStart.MemoryMiB <= 0 || nodeSandboxMode is not (NodeSandboxMode.AppContainer or NodeSandboxMode.Lpac))
            {
                return null;
            }

            bool isStep = packageManifest!.Kind == PackageKind.Step;
            if (isStep && nodeWorkerStart.NodeOutputCollector is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: nothing would take the outputs of step {JobId}, so it is not started", nameof(NodeWorkerLauncher), nodeWorkerStart.JobId);
                return null;
            }

            NodeSandbox nodeSandbox = new();
            bool isRunning = false;
            try
            {
                Guid jobId = nodeWorkerStart.JobId;
                if (!nodeCoreAllocator.TryTake(jobId, nodeWorkerStart.Threads, packageManifest.Resources?.MinThreads ?? 1, out NodeCoreGrant? nodeCoreGrant))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: job {JobId} asks for {Threads} threads and not enough are free", nameof(NodeWorkerLauncher), jobId, nodeWorkerStart.Threads);
                    return null;
                }

                nodeSandbox.Release = () =>
                {
                    nodeCoreAllocator.Release(jobId);
                    SetMemory(jobId, null);
                };

                if (!SetMemory(jobId, nodeWorkerStart.MemoryMiB))
                {
                    return null;
                }

                nodeSandbox.NodeSandboxProfile = Create.NodeSandboxProfile(string.Concat(profilePrefix, jobId.ToString("N", CultureInfo.InvariantCulture)));
                if (nodeSandbox.NodeSandboxProfile is null)
                {
                    return null;
                }

                // To the sandbox of this job alone: the capability of the package cache is the same for every job, so it would open them to all.
                if (nodeWorkerStart.InputPaths is not null && !Modify.TryGrantSandboxRead(Path.Combine(jobDirectory, DirectoryName.Inputs), [nodeSandbox.NodeSandboxProfile.SidText]))
                {
                    return null;
                }

                nodeSandbox.Directory = Create.SandboxDirectory(Path.Combine(jobDirectory, Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)), nodeSandbox.NodeSandboxProfile.SidText, true);
                string? line = Create.NodeWorkerStartLine(packageManifest, nodeWorkerStart.Paths, nodeWorkerStart.InputJson, nodeWorkerStart.CheckpointJson, nodeSandbox.Directory, nodeWorkerStart.InputPaths);
                if (nodeSandbox.Directory is null || line is null)
                {
                    return null;
                }

                nodeSandbox.NodeJobObject = Create.NodeJobObject(nodeWorkerStart.MemoryMiB, packageManifest.Resources?.Processes ?? 1, nodeCoreGrant!);
                if (nodeSandbox.NodeJobObject is null)
                {
                    return null;
                }

                cancellationToken.ThrowIfCancellationRequested();
                nodeSandbox.NodeSandboxProcess = Create.NodeSandboxProcess(path, nodeSandbox.NodeSandboxProfile, nodeCapability!, nodeSandboxMode, nodeSandbox.Directory, nodeCoreGrant!.Threads);
                if (nodeSandbox.NodeSandboxProcess is null || !TryConfine(nodeSandbox, nodeSandboxMode))
                {
                    return null;
                }

                cancellationToken.ThrowIfCancellationRequested();
                if (!nodeSandbox.NodeSandboxProcess.TryResume())
                {
                    return null;
                }

                WindowsNodeWorker result = new(nodeSandbox, nodeSandboxMode, nodeCoreGrant.Threads, nodeWorkerStart.SpeedSingle, packageManifest.Capabilities?.Contains(DiGi.Node.Constants.Capability.Gpu) == true, nodeWorkerStart.WallClock, CancelGrace)
                {
                    AllowOnBattery = packageManifest.Requirements?.Minimum?.AllowOnBattery != false,
                    OutputNames = isStep ? [.. (packageManifest.Outputs ?? []).ConvertAll(x => x.Name!)] : [],
                    NodeOutputCollector = isStep ? nodeWorkerStart.NodeOutputCollector : null,
                };
                result.Run(line);
                isRunning = true;
                return result;
            }
            finally
            {
                if (!isRunning)
                {
                    nodeSandbox.Dispose();
                }
            }
        }

        // The budget first, then the own job inside it. The sandbox is read back from Windows while nothing runs yet.
        private bool TryConfine(NodeSandbox nodeSandbox, NodeSandboxMode nodeSandboxMode)
        {
            NodeSandboxProcess nodeSandboxProcess = nodeSandbox.NodeSandboxProcess!;
            lock (@lock)
            {
                if (nodeJobObject?.TryAssign(nodeSandboxProcess.Handle) == true && nodeSandbox.NodeJobObject!.TryAssign(nodeSandboxProcess.Handle) && nodeSandboxProcess.NodeSandboxMode == nodeSandboxMode)
                {
                    return true;
                }
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: a worker could not be confined and was ended before it ran", nameof(NodeWorkerLauncher));
            return false;
        }

        private bool SetMemory(Guid jobId, int? memoryMiB)
        {
            lock (@lock)
            {
                if (memoryMiB is int memoryMiB_Value)
                {
                    memoryMiBs[jobId] = memoryMiB_Value;
                }
                else
                {
                    memoryMiBs.Remove(jobId);
                }

                return nodeJobObject?.TrySetLimits(memoryMiBs.Values.Sum(x => (long)x) + BackstopMiB, null, null) == true;
            }
        }
    }
}
