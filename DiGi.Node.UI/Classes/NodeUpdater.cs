using DiGi.Node.Classes;
using DiGi.Node.Constants;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Locators;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Looks for a newer version, downloads it in the background and checks it (09 §5). It installs nothing.
    /// <para>It needs neither a pairing nor a working sandbox: a release that repairs a machine has to reach it.</para>
    /// </summary>
    public sealed class NodeUpdater : IDisposable
    {
        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;
        private readonly HttpClient httpClient;
        private readonly Lock @lock = new();
        private readonly NodeReleaseClient nodeReleaseClient;
        private readonly SemaphoreSlim semaphoreSlim = new(1);
        private readonly List<PackageKey> packageKeys;
        private readonly IVelopackLocator velopackLocator;
        private readonly string version_Installed;
        private CancellationTokenSource? cancellationTokenSource_Check;
        private bool isInstalling;
        private bool isUpToDate;
        private NodeSignedContent? nodeSignedContent_Ready;
        private VelopackAsset? velopackAsset_Ready;
        private string? version_Ready;
        private string? version_Requested;
        private TaskCompletionSource taskCompletionSource_Request = new(TaskCreationOptions.RunContinuationsAsynchronously);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdater"/> class.
        /// </summary>
        /// <param name="httpClient">The client of the release files, whose base address is the folder with them. It must not follow redirects or unpack an answer, and is disposed with this object.</param>
        /// <param name="packageKeys">The release keys compiled into the application.</param>
        /// <param name="velopackLocator">Where this application is installed.</param>
        /// <param name="stall">How long an answer may go without a byte, or null for the usual time.</param>
        /// <param name="delayAsync">How to wait, or null for the real wait.</param>
        public NodeUpdater(HttpClient httpClient, IEnumerable<PackageKey> packageKeys, IVelopackLocator velopackLocator, TimeSpan? stall = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.httpClient = httpClient;
            this.packageKeys = [.. packageKeys];
            this.velopackLocator = velopackLocator;
            this.delayAsync = delayAsync ?? Task.Delay;
            nodeReleaseClient = new NodeReleaseClient(httpClient, stall, delayAsync);
            version_Installed = velopackLocator.CurrentlyInstalledVersion?.ToNormalizedString() ?? string.Empty;
        }

        /// <summary>
        /// Raised on a background thread when a version is ready or no longer is.
        /// </summary>
        public event EventHandler? Changed;

        /// <summary>
        /// Gets the installed version.
        /// </summary>
        public string InstalledVersion => version_Installed;

        /// <summary>
        /// Gets a value indicating whether the last look reached the server and found nothing newer than what is installed.
        /// </summary>
        public bool IsUpToDate
        {
            get
            {
                lock (@lock)
                {
                    return isUpToDate;
                }
            }
        }

        /// <summary>
        /// Gets the version that is downloaded and checked, or null when there is none.
        /// </summary>
        public string? ReadyVersion
        {
            get
            {
                lock (@lock)
                {
                    return version_Ready;
                }
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            httpClient.Dispose();
            semaphoreSlim.Dispose();
        }

        /// <summary>
        /// Looks for an update once and downloads it.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>True when there is nothing more to do now; false when it should be tried again soon.</returns>
        public async Task<bool> CheckAsync(CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            try
            {
                lock (@lock)
                {
                    if (isInstalling)
                    {
                        return true;
                    }

                    cancellationTokenSource_Check = cancellationTokenSource;
                }

                return await LookAsync(cancellationTokenSource.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && cancellationTokenSource.IsCancellationRequested)
            {
                // An installation is on its way.
                return true;
            }
            finally
            {
                lock (@lock)
                {
                    cancellationTokenSource_Check = null;
                }

                semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// Checks the ready update once more, signature, version and files, and starts its installation. The program that installs it waits up to 60 seconds for this one to end, so the caller ends the tray at once.
        /// </summary>
        /// <param name="isSilent">Whether nothing is shown meanwhile, because nobody asked for it.</param>
        /// <param name="arguments">The arguments of the new version when it starts.</param>
        /// <param name="cancellationToken">The token that cancels the check.</param>
        /// <returns>True when the installation was started. False when the update is no longer right; it is thrown away and fetched again.</returns>
        public async Task<bool> InstallAsync(bool isSilent, string[] arguments, CancellationToken cancellationToken = default)
        {
            return await VerifiedAsync(velopackAsset =>
            {
                UpdateExe.Apply(velopackLocator, velopackAsset, isSilent, (uint)Environment.ProcessId, true, arguments);
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: version {Version} is being installed", nameof(NodeUpdater), velopackAsset.Version.ToNormalizedString());
            }, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Checks the ready update once more without installing it, before any job is stopped for it.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the check.</param>
        /// <returns>True when it can be installed.</returns>
        public Task<bool> VerifyAsync(CancellationToken cancellationToken = default)
        {
            return VerifiedAsync(null, cancellationToken);
        }

        private async Task<bool> LookAsync(CancellationToken cancellationToken)
        {
            try
            {
                string? text = await nodeReleaseClient.TextAsync(ReleaseFileName.Index, cancellationToken).ConfigureAwait(false);
                if (text is null)
                {
                    SetUpToDate();

                    // No release yet, unless the server has just said that there is one.
                    return !IsBehind(null);
                }

                if (JsonNode.Parse(text) is not JsonObject jsonObject || new NodeSignedContent(jsonObject) is not NodeSignedContent nodeSignedContent || !nodeSignedContent.TryGetSignedContent(SignaturePurpose.Release, packageKeys, out NodeReleaseIndex? nodeReleaseIndex))
                {
                    return Refused("The signature of the index is not valid, or its key is not trusted");
                }

                if (string.Equals(nodeReleaseIndex!.Version, version_Installed, StringComparison.Ordinal))
                {
                    SetUpToDate();
                    return !IsBehind(nodeReleaseIndex.Version);
                }

                if (nodeReleaseIndex.RejectionMessage(version_Installed) is string message)
                {
                    return Refused(message);
                }

                // A server that goes back to an older index changes nothing: the newer one is here already.
                if (ReadyVersion is string version && !DiGi.Node.Query.IsVersionNewer(nodeReleaseIndex.Version, version))
                {
                    return !IsBehind(version);
                }

                VelopackAsset velopackAsset = await DownloadAsync(nodeReleaseIndex, cancellationToken).ConfigureAwait(false);
                lock (@lock)
                {
                    isUpToDate = false;
                    nodeSignedContent_Ready = nodeSignedContent;
                    velopackAsset_Ready = velopackAsset;
                    version_Ready = nodeReleaseIndex.Version;
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: version {Version} is ready", nameof(NodeUpdater), nodeReleaseIndex.Version!);
                Changed?.Invoke(this, EventArgs.Empty);
                return !IsBehind(nodeReleaseIndex.Version);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is JsonException or InvalidDataException)
            {
                return Refused(exception.Message);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: no update could be fetched ({Error}: {Message})", nameof(NodeUpdater), exception.GetType().Name, exception.Message);
                return false;
            }
        }

        /// <summary>
        /// Looks for an update soon, because the server names a version (<c>latestVersion</c> of the heartbeat, or the minimum of a 426). Each version is asked for once; the pause after a failure stays as it is.
        /// </summary>
        /// <param name="version">The version. One that is not newer than what is installed or ready is ignored.</param>
        public void Request(string? version)
        {
            lock (@lock)
            {
                if (DiGi.Node.Query.IsVersionNewer(version, version_Requested ?? version_Ready ?? version_Installed) && (version_Ready is null || DiGi.Node.Query.IsVersionNewer(version, version_Ready)))
                {
                    version_Requested = version;
                    taskCompletionSource_Request.TrySetResult();
                }
            }
        }

        /// <summary>
        /// Looks for updates until it is cancelled: now, every four hours, and when <see cref="Request"/> asks for it.
        /// </summary>
        /// <param name="cancellationToken">The token that ends it.</param>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            // Without a key every update is refused, so nobody has to be asked.
            if (packageKeys.Count == 0 || version_Installed.Length == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: this version has no release key and looks for no updates", nameof(NodeUpdater));
                return;
            }

            int failures = 0;
            try
            {
                while (true)
                {
                    Task task_Request;
                    lock (@lock)
                    {
                        if (taskCompletionSource_Request.Task.IsCompleted)
                        {
                            taskCompletionSource_Request = new(TaskCreationOptions.RunContinuationsAsynchronously);
                        }

                        task_Request = taskCompletionSource_Request.Task;
                    }

                    if (await CheckAsync(cancellationToken).ConfigureAwait(false))
                    {
                        failures = 0;
                        using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        await Task.WhenAny(delayAsync(Timing.UpdateCheck * (1 + (Random.Shared.NextDouble() / 10)), cancellationTokenSource.Token), task_Request).ConfigureAwait(false);
                        await cancellationTokenSource.CancelAsync().ConfigureAwait(false);
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                    else
                    {
                        failures++;

                        // Between half and the whole pause, so that machines that failed together do not come back together.
                        await delayAsync(Query.RetryDelay(failures, Timing.FirstUpdateRetry, Timing.LongestUpdateRetry) * (0.5 + (Random.Shared.NextDouble() / 2)), cancellationToken).ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
        }

        private static bool Refused(string message)
        {
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: an update is refused: {Message}", nameof(NodeUpdater), message);
            return false;
        }

        private async Task<VelopackAsset> DownloadAsync(NodeReleaseIndex nodeReleaseIndex, CancellationToken cancellationToken)
        {
            NodeUpdateManager nodeUpdateManager = new(new NodeUpdateSource(nodeReleaseClient, nodeReleaseIndex), nodeReleaseIndex, velopackLocator);
            UpdateInfo updateInfo = await nodeUpdateManager.CheckForUpdatesAsync().ConfigureAwait(false) ?? throw new InvalidDataException("The feed holds no newer version.");

            // Velopack takes a package that is on the disk already as it is.
            string path = Path.Combine(velopackLocator.PackagesDir!, updateInfo.TargetFullRelease.FileName);
            if (File.Exists(path))
            {
                if (await Query.ReleasePackageRejectionMessageAsync(path, nodeReleaseIndex.Files, cancellationToken).ConfigureAwait(false) is not string message)
                {
                    return updateInfo.TargetFullRelease;
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the package on this computer is downloaded again ({Message})", nameof(NodeUpdater), message);
                File.Delete(path);

                // It may have been chosen as the base of a delta.
                updateInfo = await nodeUpdateManager.CheckForUpdatesAsync().ConfigureAwait(false) ?? throw new InvalidDataException("The feed holds no newer version.");
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: version {Version} is being downloaded ({Deltas} deltas)", nameof(NodeUpdater), nodeReleaseIndex.Version!, updateInfo.DeltasToTarget.Length);
            await nodeUpdateManager.DownloadUpdatesAsync(updateInfo, null, cancellationToken).ConfigureAwait(false);
            return updateInfo.TargetFullRelease;
        }

        private void SetUpToDate()
        {
            lock (@lock)
            {
                isUpToDate = version_Ready is null;
            }
        }

        // Runs the action only for an update that is right, with no look for a newer one beside it.
        private async Task<bool> VerifiedAsync(Action<VelopackAsset>? action, CancellationToken cancellationToken)
        {
            lock (@lock)
            {
                isInstalling = true;
                cancellationTokenSource_Check?.Cancel();
            }

            bool isStarted = false;
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                VelopackAsset? velopackAsset;
                NodeSignedContent? nodeSignedContent;
                lock (@lock)
                {
                    velopackAsset = velopackAsset_Ready;
                    nodeSignedContent = nodeSignedContent_Ready;
                }

                if (velopackAsset is null)
                {
                    return false;
                }

                string path = Path.Combine(velopackLocator.PackagesDir!, velopackAsset.FileName);
                string? message = nodeSignedContent.TryGetSignedContent(SignaturePurpose.Release, packageKeys, out NodeReleaseIndex? nodeReleaseIndex)
                    ? nodeReleaseIndex.RejectionMessage(version_Installed) ?? await Query.ReleasePackageRejectionMessageAsync(path, nodeReleaseIndex!.Files, cancellationToken).ConfigureAwait(false)
                    : "The signature of the index is not valid";
                if (message is null)
                {
                    action?.Invoke(velopackAsset);
                    isStarted = action is not null;
                    return true;
                }

                Refused(message);
                lock (@lock)
                {
                    version_Ready = null;
                    velopackAsset_Ready = null;
                    nodeSignedContent_Ready = null;

                    // The next look removes the file and loads it again.
                    taskCompletionSource_Request.TrySetResult();
                }

                Changed?.Invoke(this, EventArgs.Empty);
                return false;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                Serilog.Modify.Log(exception, "{Type}: the installation could not be started", nameof(NodeUpdater));
                return false;
            }
            finally
            {
                lock (@lock)
                {
                    isInstalling = isStarted;
                }

                semaphoreSlim.Release();
            }
        }

        // The server named a version that its index does not hold yet: the files of a release may arrive one after the other.
        private bool IsBehind(string? version)
        {
            lock (@lock)
            {
                return version_Requested is not null && DiGi.Node.Query.IsVersionNewer(version_Requested, version ?? version_Installed);
            }
        }
    }
}
