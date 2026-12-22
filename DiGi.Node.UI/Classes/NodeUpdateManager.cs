using DiGi.Node.Classes;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Locators;
using Velopack.Sources;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Velopack's download with our checks inside it. They cannot come afterwards: at the end of a download Velopack replaces <c>Update.exe</c> with the one in the package, whether the package is right or not.
    /// </summary>
    internal sealed class NodeUpdateManager : UpdateManager
    {
        private readonly NodeReleaseIndex nodeReleaseIndex;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdateManager"/> class.
        /// </summary>
        /// <param name="updateSource">Where the feed and the packages come from.</param>
        /// <param name="nodeReleaseIndex">The signed index the packages are compared with.</param>
        /// <param name="velopackLocator">Where this application is installed.</param>
        public NodeUpdateManager(IUpdateSource updateSource, NodeReleaseIndex nodeReleaseIndex, IVelopackLocator velopackLocator)
            : base(updateSource, new UpdateOptions() { AllowVersionDowngrade = false, ExplicitChannel = "stable" }, velopackLocator)
        {
            this.nodeReleaseIndex = nodeReleaseIndex;
        }

        /// <summary>
        /// Removes what a download left behind. After a download that failed, the package of the installed version stays: Velopack would delete it, and the next update could not be a delta.
        /// </summary>
        /// <param name="assetToKeep">The package that was to be downloaded.</param>
        protected override void CleanPackagesExcept(string? assetToKeep)
        {
            if (File.Exists(assetToKeep))
            {
                base.CleanPackagesExcept(assetToKeep);
                return;
            }

            try
            {
                foreach (string pattern in new[] { "*.partial", "*-delta.nupkg" })
                {
                    foreach (string path in Directory.GetFiles(Locator.PackagesDir!, pattern))
                    {
                        File.Delete(path);
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the rest of a broken download could not be deleted", nameof(NodeUpdateManager));
            }
        }

        /// <summary>
        /// Rebuilds the package from deltas and compares it with the index. One that differs is refused here, and Velopack then downloads the full package instead.
        /// </summary>
        /// <param name="updates">The packages.</param>
        /// <param name="targetFile">Where the rebuilt package is written.</param>
        /// <param name="progress">Told the percentage.</param>
        /// <param name="cancelToken">The token that cancels the download.</param>
        protected override async Task DownloadAndApplyDeltaUpdates(UpdateInfo updates, string targetFile, Action<int> progress, CancellationToken cancelToken)
        {
            try
            {
                await base.DownloadAndApplyDeltaUpdates(updates, targetFile, progress, cancelToken).ConfigureAwait(false);
                await CheckAsync(targetFile, cancelToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (!cancelToken.IsCancellationRequested)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the update could not be rebuilt from its delta and is downloaded in full ({Message})", nameof(NodeUpdateManager), exception.Message);
                throw;
            }
        }

        /// <summary>
        /// Checks a downloaded package against the feed, and a full one also against the index.
        /// </summary>
        /// <param name="release">The package in the feed.</param>
        /// <param name="filePathOverride">The file, or null for the place of the package.</param>
        protected override async Task VerifyPackageChecksumAsync(VelopackAsset release, string? filePathOverride = null)
        {
            await base.VerifyPackageChecksumAsync(release, filePathOverride).ConfigureAwait(false);
            if (release.Type == VelopackAssetType.Full)
            {
                await CheckAsync(filePathOverride ?? Path.Combine(Locator.PackagesDir!, release.FileName), CancellationToken.None).ConfigureAwait(false);
            }
        }

        private async Task CheckAsync(string path, CancellationToken cancellationToken)
        {
            if (await Query.ReleasePackageRejectionMessageAsync(path, nodeReleaseIndex.Files, cancellationToken).ConfigureAwait(false) is string message)
            {
                throw new InvalidDataException(message);
            }
        }
    }
}
