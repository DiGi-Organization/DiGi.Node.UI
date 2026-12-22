using DiGi.Node.Classes;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Gives Velopack the feed of an index whose signature was checked before, and the packages in it. Velopack's own sources trust the feed as it comes, accept a package without SHA-256 and follow a file name to any address.
    /// </summary>
    internal sealed class NodeUpdateSource : IUpdateSource
    {
        // Far above the 80 MB of a full package.
        private const long PackageBytes = 1024L * 1024 * 1024;

        private readonly NodeReleaseClient nodeReleaseClient;

        private readonly NodeReleaseIndex nodeReleaseIndex;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdateSource"/> class.
        /// </summary>
        /// <param name="nodeReleaseClient">Reads the packages from the server.</param>
        /// <param name="nodeReleaseIndex">The index, signed by a release key and higher than the installed version.</param>
        public NodeUpdateSource(NodeReleaseClient nodeReleaseClient, NodeReleaseIndex nodeReleaseIndex)
        {
            this.nodeReleaseClient = nodeReleaseClient;
            this.nodeReleaseIndex = nodeReleaseIndex;
        }

        /// <inheritdoc/>
        public Task DownloadReleaseEntry(IVelopackLogger logger, VelopackAsset releaseEntry, string localFile, Action<int> progress, CancellationToken cancelToken = default)
        {
            return nodeReleaseClient.DownloadAsync(releaseEntry.FileName, localFile, releaseEntry.Size, progress, cancelToken);
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidDataException">The feed is not one of this application, or does not lead to the version of the index.</exception>
        public Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string? appId, string channel, Guid? stagingId = null, VelopackAsset? latestLocalRelease = null)
        {
            VelopackAssetFeed velopackAssetFeed;
            try
            {
                velopackAssetFeed = VelopackAssetFeed.FromJson(nodeReleaseIndex.Feed!);
            }
            catch (Exception exception)
            {
                throw new InvalidDataException("The feed cannot be read.", exception);
            }

            VelopackAsset? velopackAsset = Array.Find(velopackAssetFeed.Assets, x => !IsValid(x, appId));
            if (velopackAsset is not null)
            {
                throw new InvalidDataException(string.Concat("The feed names a package that is not allowed: ", velopackAsset.FileName));
            }

            string? version = velopackAssetFeed.Assets.Where(x => x.Type == VelopackAssetType.Full).Max(x => x.Version)?.ToNormalizedString();
            if (version is null || !string.Equals(version, nodeReleaseIndex.Version, StringComparison.Ordinal) || velopackAssetFeed.Assets.Any(x => x.Version > SemanticVersion.Parse(version)))
            {
                throw new InvalidDataException("The feed leads to another version than the index.");
            }

            return Task.FromResult(velopackAssetFeed);
        }

        // The name must be the one the version gives, so it cannot be a path or an address.
        private static bool IsValid(VelopackAsset velopackAsset, string? appId)
        {
            if (velopackAsset?.Version is null || appId is null || velopackAsset.Type is not (VelopackAssetType.Full or VelopackAssetType.Delta))
            {
                return false;
            }

            string fileName = string.Concat(appId, "-", velopackAsset.Version.ToNormalizedString(), velopackAsset.Type == VelopackAssetType.Full ? "-stable-full.nupkg" : "-stable-delta.nupkg");
            return string.Equals(velopackAsset.PackageId, appId, StringComparison.Ordinal)
                && string.Equals(velopackAsset.FileName, fileName, StringComparison.Ordinal)
                && velopackAsset.SHA256 is { Length: 64 } sha256 && sha256.All(char.IsAsciiHexDigit)
                && velopackAsset.Size is > 0 and <= PackageBytes;
        }
    }
}
