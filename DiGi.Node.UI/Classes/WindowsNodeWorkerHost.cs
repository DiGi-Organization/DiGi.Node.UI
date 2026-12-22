using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Runs the packages of claimed jobs: gets them from the package cache and starts them with the launcher.
    /// </summary>
    internal sealed class WindowsNodeWorkerHost : INodeWorkerHost, IDisposable
    {
        private readonly ConcurrentDictionary<Guid, NodePackageResult> nodePackageResults = [];
        private readonly NodePackageCache nodePackageCache;
        private readonly NodeWorkerLauncher nodeWorkerLauncher;
        private int cpuPercent;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeWorkerHost"/> class.
        /// </summary>
        /// <param name="nodeWorkerLauncher">Starts the workers; the host disposes it.</param>
        /// <param name="nodePackageCache">Holds the packages; the host disposes it.</param>
        /// <param name="cpuPercent">The processor share of all jobs together until <see cref="SetCpuPercent"/> is called.</param>
        /// <param name="workerVersion">The version of the worker, or null when unknown.</param>
        public WindowsNodeWorkerHost(NodeWorkerLauncher nodeWorkerLauncher, NodePackageCache nodePackageCache, int cpuPercent, string? workerVersion)
        {
            this.nodeWorkerLauncher = nodeWorkerLauncher;
            this.nodePackageCache = nodePackageCache;
            this.cpuPercent = cpuPercent;
            WorkerVersion = workerVersion;
        }

        /// <inheritdoc/>
        public int? RuntimeApi => NodePackageCache.RuntimeApi;

        /// <inheritdoc/>
        // TODO [NodeCanary]: set from the self-check (stage 4 of DiGi-Organization/DiGi.Node#8). Until then the tray claims no job.
        public bool? SandboxOk => null;

        /// <inheritdoc/>
        public string? WorkerVersion { get; }

        /// <inheritdoc/>
        public void DeleteLeftoverProfiles()
        {
            nodeWorkerLauncher.DeleteLeftoverProfiles();
        }

        /// <summary>
        /// Ends every worker at once.
        /// </summary>
        public void Dispose()
        {
            nodeWorkerLauncher.Dispose();
            nodePackageCache.Dispose();
        }

        /// <inheritdoc/>
        public async Task<NodeWorkerOutcome?> PrepareAsync(NodeJobClaimResult nodeJobClaimResult, string jobDirectory, CancellationToken cancellationToken = default)
        {
            // Every time, because an update of the tray drops the rights on the folder of the worker.
            if (!nodeWorkerLauncher.TryPrepare(cpuPercent) || nodeWorkerLauncher.CapabilitySid is not string capabilitySid)
            {
                return new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.Crash, null, "WorkerStart", "The sandbox could not be prepared.", null);
            }

            NodePackageResult nodePackageResult = await nodePackageCache.GetAsync(nodeJobClaimResult.Package, capabilitySid, cancellationToken).ConfigureAwait(false);
            if (nodePackageResult.NodeWorkerOutcome is not null)
            {
                return nodePackageResult.NodeWorkerOutcome;
            }

            if (Query.WorkerRejectionMessage(nodePackageResult.PackageManifest, nodeJobClaimResult.Limits) is string message)
            {
                return new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.PackageRejected, null, nameof(NodeJobReason.PackageRejected), message, null);
            }

            nodePackageResults[nodeJobClaimResult.JobId] = nodePackageResult;
            return null;
        }

        /// <inheritdoc/>
        public void SetCpuPercent(int cpuPercent)
        {
            this.cpuPercent = cpuPercent;
            nodeWorkerLauncher.TrySetCpuPercent(cpuPercent);
        }

        /// <inheritdoc/>
        public Task<INodeWorker?> StartAsync(NodeJobClaimResult nodeJobClaimResult, string jobDirectory, string? checkpointJson, CancellationToken cancellationToken = default)
        {
            if (!nodePackageResults.TryRemove(nodeJobClaimResult.JobId, out NodePackageResult? nodePackageResult) || nodePackageResult.PackageManifest is not PackageManifest packageManifest)
            {
                return Task.FromResult<INodeWorker?>(null);
            }

            // The signed limit is the outer one; the server can only give less (D126).
            int? wallClockMinutes = packageManifest.Limits?.WallClockMinutes;
            if (nodeJobClaimResult.Limits?.WallClockMinutes is int wallClockMinutes_Job && !(wallClockMinutes_Job >= wallClockMinutes))
            {
                wallClockMinutes = wallClockMinutes_Job;
            }

            NodeWorkerStart nodeWorkerStart = new()
            {
                JobId = nodeJobClaimResult.JobId,
                JobDirectory = jobDirectory,
                PackageManifest = packageManifest,
                Paths = nodePackageResult.Paths,
                InputJson = nodeJobClaimResult.InputJson,
                CheckpointJson = checkpointJson,
                MemoryMiB = nodeJobClaimResult.Limits?.MemoryMiB ?? packageManifest.Limits?.MemoryMiB ?? 0,
                Threads = nodeJobClaimResult.Reservation?.Threads ?? packageManifest.Resources?.MinThreads ?? 1,
                WallClock = wallClockMinutes is int minutes ? TimeSpan.FromMinutes(minutes) : null,
            };

            return Task.FromResult<INodeWorker?>(nodeWorkerLauncher.Start(nodeWorkerStart, cancellationToken));
        }
    }
}
