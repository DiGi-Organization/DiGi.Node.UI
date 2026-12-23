using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Runs the packages of claimed jobs: gets them from the package cache and starts them with the launcher.
    /// </summary>
    internal sealed class WindowsNodeWorkerHost : INodeWorkerHost, IDisposable
    {
        private readonly ConcurrentDictionary<Guid, (NodePackageResult NodePackageResult, IReadOnlyDictionary<string, IReadOnlyList<string>>? InputPaths)> prepared = [];
        private readonly NodeArtifactCache nodeArtifactCache;
        private readonly NodeCanary nodeCanary;
        private readonly string path_Canary;
        private readonly NodePackageCache nodePackageCache;
        private readonly NodeStepInputs nodeStepInputs;
        private readonly NodeWorkerLauncher nodeWorkerLauncher;
        private int cpuPercent;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeWorkerHost"/> class.
        /// </summary>
        /// <param name="nodeWorkerLauncher">Starts the workers; the host disposes it.</param>
        /// <param name="nodePackageCache">Holds the packages; the host disposes it.</param>
        /// <param name="nodeArtifactCache">Holds the input files; the host disposes it.</param>
        /// <param name="nodeCanary">The self-check of the sandbox.</param>
        /// <param name="path_Canary">The package of the self-check that came with the tray.</param>
        /// <param name="cpuPercent">The processor share of all jobs together until <see cref="SetCpuPercent"/> is called.</param>
        /// <param name="workerVersion">The version of the worker, or null when unknown.</param>
        public WindowsNodeWorkerHost(NodeWorkerLauncher nodeWorkerLauncher, NodePackageCache nodePackageCache, NodeArtifactCache nodeArtifactCache, NodeCanary nodeCanary, string path_Canary, int cpuPercent, string? workerVersion)
        {
            this.nodeWorkerLauncher = nodeWorkerLauncher;
            this.nodePackageCache = nodePackageCache;
            this.nodeArtifactCache = nodeArtifactCache;
            nodeStepInputs = new NodeStepInputs(nodeArtifactCache);
            this.nodeCanary = nodeCanary;
            this.path_Canary = path_Canary;
            this.cpuPercent = cpuPercent;
            WorkerVersion = workerVersion;
        }

        /// <inheritdoc/>
        public int? RuntimeApi => NodePackageCache.RuntimeApi;

        /// <summary>
        /// Gets the connection the packages are downloaded with, or null when it belongs to somebody else. It ends with the host.
        /// </summary>
        public HttpClient? HttpClient { get; init; }

        /// <summary>
        /// Gets where the outputs of steps wait. Without it no step starts.
        /// </summary>
        public NodeOutboxStore? NodeOutboxStore { get; init; }

        /// <inheritdoc/>
        public bool? SandboxOk { get; private set; }

        /// <inheritdoc/>
        public int? SpeedSingle { get; set; }

        /// <inheritdoc/>
        public string? WorkerVersion { get; }

        /// <inheritdoc/>
        public async Task CheckSandboxAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                if (!nodeWorkerLauncher.TryPrepare(cpuPercent) || nodeWorkerLauncher.CapabilitySid is not string capabilitySid || await nodePackageCache.AddAsync(path_Canary, capabilitySid, cancellationToken).ConfigureAwait(false) is not string path)
                {
                    SandboxOk = false;
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the sandbox check failed: it could not be prepared", nameof(WindowsNodeWorkerHost));
                    return;
                }

                NodeCanaryResult nodeCanaryResult = await nodeCanary.RunAsync(path, cancellationToken).ConfigureAwait(false);
                foreach (string failure in nodeCanaryResult.Failures)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the sandbox check failed: {Failure}", nameof(WindowsNodeWorkerHost), failure);
                }

                foreach (string unproven in nodeCanaryResult.Unproven)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the sandbox check is not complete: {Unproven}", nameof(WindowsNodeWorkerHost), unproven);
                }

                SandboxOk = nodeCanaryResult.IsOk;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                // Whatever went wrong, nothing was proven.
                SandboxOk = false;
                Serilog.Modify.Log(exception, "{Type}: the sandbox check failed", nameof(WindowsNodeWorkerHost));
            }
        }

        /// <inheritdoc/>
        public async Task<BenchmarkSpecification?> MeasureAsync(int threads, CancellationToken cancellationToken = default)
        {
            if (nodeWorkerLauncher.CapabilitySid is not string capabilitySid || await nodePackageCache.AddAsync(path_Canary, capabilitySid, cancellationToken).ConfigureAwait(false) is not string path)
            {
                return null;
            }

            return await nodeCanary.MeasureAsync(path, threads, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public void DeleteLeftoverProfiles()
        {
            nodeWorkerLauncher.DeleteLeftoverProfiles();
        }

        /// <inheritdoc/>
        public void Sweep()
        {
            nodePackageCache.Sweep();
            nodeArtifactCache.Sweep();
        }

        /// <summary>
        /// Ends every worker at once.
        /// </summary>
        public void Dispose()
        {
            nodeWorkerLauncher.Dispose();
            nodePackageCache.Dispose();
            nodeArtifactCache.Dispose();
            HttpClient?.Dispose();
        }

        /// <inheritdoc/>
        public async Task<NodeWorkerOutcome?> PrepareAsync(NodeJobClaimResult nodeJobClaimResult, string jobDirectory, NodeJobToken nodeJobToken, CancellationToken cancellationToken = default)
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

            IReadOnlyDictionary<string, IReadOnlyList<string>>? inputPaths = null;
            if (nodePackageResult.PackageManifest!.Kind == PackageKind.Step)
            {
                (inputPaths, NodeWorkerOutcome? nodeWorkerOutcome) = await nodeStepInputs.PrepareAsync(nodeJobClaimResult, nodePackageResult.PackageManifest, jobDirectory, nodeJobToken, cancellationToken).ConfigureAwait(false);
                if (nodeWorkerOutcome is not null)
                {
                    return nodeWorkerOutcome;
                }
            }

            prepared[nodeJobClaimResult.JobId] = (nodePackageResult, inputPaths);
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
            if (!prepared.TryRemove(nodeJobClaimResult.JobId, out (NodePackageResult NodePackageResult, IReadOnlyDictionary<string, IReadOnlyList<string>>? InputPaths) value) || value.NodePackageResult.PackageManifest is not PackageManifest packageManifest)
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
                Paths = value.NodePackageResult.Paths,
                InputPaths = value.InputPaths,
                NodeOutputCollector = packageManifest.Kind == PackageKind.Step && NodeOutboxStore is not null ? new NodeOutputCollector(packageManifest, NodeOutboxStore.OutputDirectory(nodeJobClaimResult.JobId), () => nodeArtifactCache.TryMakeSpace()) : null,
                InputJson = nodeJobClaimResult.InputJson,
                CheckpointJson = checkpointJson,
                MemoryMiB = nodeJobClaimResult.Limits?.MemoryMiB ?? packageManifest.Limits?.MemoryMiB ?? 0,
                Threads = nodeJobClaimResult.Reservation?.Threads ?? packageManifest.Resources?.MinThreads ?? 1,
                SpeedSingle = SpeedSingle,
                WallClock = wallClockMinutes is int minutes ? TimeSpan.FromMinutes(minutes) : null,
            };

            return Task.FromResult<INodeWorker?>(nodeWorkerLauncher.Start(nodeWorkerStart, cancellationToken));
        }
    }
}
