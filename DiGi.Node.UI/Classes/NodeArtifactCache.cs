using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The input files on this computer (18 §4.2), each a gzip file named by its id. A file is downloaded once, whichever jobs need it, continued after an interruption, and gets its name only when its content has that id.
    /// <para>The folder <c>artifacts</c> stays closed to sandboxes. The inputs of somebody else's job never get into it: they are downloaded into the folder of that job.</para>
    /// </summary>
    internal sealed class NodeArtifactCache : IDisposable
    {
        // How often the server may refuse new tokens, or send a wrong file, before the job fails.
        private const int RefusedTokens = 10;

        private const int WrongFiles = 3;

        private const string ExtensionETag = ".etag";

        private const string ExtensionPartial = ".partial";

        private static readonly EnumerationOptions enumerationOptions = new() { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = true };

        private readonly string dataDirectory;
        private readonly Func<NodeSettingOptions?> func_NodeSettingOptions;
        private readonly Lock @lock = new();
        private readonly NodeDownloader nodeDownloader;
        private readonly NodeWebAPIClient nodeWebAPIClient;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> semaphoreSlims = new(StringComparer.OrdinalIgnoreCase);
        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactCache"/> class.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="nodeWebAPIClient">The calls to the server. It is not the client of the control requests, so a download never holds up a lease (16 §8.1).</param>
        /// <param name="func_NodeSettingOptions">Gets the current settings.</param>
        /// <param name="timeProvider">The clock, or null for the one of the system.</param>
        /// <param name="delayAsync">How to wait between two tries, or null for the real wait.</param>
        public NodeArtifactCache(string dataDirectory, NodeWebAPIClient nodeWebAPIClient, Func<NodeSettingOptions?> func_NodeSettingOptions, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.dataDirectory = Path.GetFullPath(dataDirectory);
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.func_NodeSettingOptions = func_NodeSettingOptions;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            nodeDownloader = new NodeDownloader(delayAsync);
        }

        private string ArtifactsDirectory => Path.Combine(dataDirectory, DirectoryName.Artifacts);

        /// <inheritdoc/>
        public void Dispose()
        {
            nodeDownloader.Dispose();
        }

        /// <summary>
        /// Deletes a stored file whose content is damaged, so that the next look downloads it again. One that is in order, because another job fetched it again already, stays.
        /// </summary>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="nodeArtifactKind">What the artifact holds.</param>
        /// <param name="directory_Private">The folder of a job that may leave nothing in the cache, or null for the cache.</param>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>A task that ends with the check.</returns>
        public async Task DiscardDamagedAsync(string sha256, NodeArtifactKind nodeArtifactKind, string? directory_Private, CancellationToken cancellationToken = default)
        {
            string path = Path.Combine(directory_Private ?? ArtifactsDirectory, string.Concat(sha256, FileExtension.Artifact));
            SemaphoreSlim semaphoreSlim = Semaphore(path, directory_Private);
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (TryOpen(path) is FileStream fileStream)
                {
                    await using (fileStream.ConfigureAwait(false))
                    {
                        if (!string.Equals(await Query.ArtifactSha256Async(fileStream, nodeArtifactKind, cancellationToken).ConfigureAwait(false), sha256, StringComparison.Ordinal))
                        {
                            TryDelete(path);
                        }
                    }
                }
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// Opens the gzip file of an input, downloaded first when it is not there. While it is open, nothing changes it, and a sweep takes only its name. Jobs that need the same file share the download.
        /// </summary>
        /// <param name="jobId">The job, whose token opens the file on the server.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="nodeArtifactKind">What the artifact holds, which is a part of its id.</param>
        /// <param name="directory_Private">The folder of a job that may leave nothing in the cache, or null for the cache.</param>
        /// <param name="nodeJobToken">The newest token of the job.</param>
        /// <param name="cancellationToken">The token that cancels the work; what was downloaded so far is kept.</param>
        /// <returns>The open file, which the caller disposes, or how the job ends without it.</returns>
        public async Task<(FileStream? FileStream, NodeWorkerOutcome? NodeWorkerOutcome)> OpenAsync(Guid jobId, string? sha256, NodeArtifactKind nodeArtifactKind, string? directory_Private, NodeJobToken nodeJobToken, CancellationToken cancellationToken = default)
        {
            // The id becomes a file name, so it has to be one before anything else is done with it.
            if (sha256 is null || sha256.Length != 64 || !sha256.All(char.IsAsciiHexDigitLower))
            {
                return (null, Failed(NodeJobReason.PackageRejected, "InputRejected", "The job names no input file"));
            }

            string directory = directory_Private ?? ArtifactsDirectory;
            if (!Directory.CreateDirectory(directory).Exists || new DirectoryInfo(directory).Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                return (null, Failed(NodeJobReason.Crash, "ArtifactCache", "The folder of the input files could not be opened."));
            }

            string path = Path.Combine(directory, string.Concat(sha256, FileExtension.Artifact));
            SemaphoreSlim semaphoreSlim = Semaphore(path, directory_Private);
            string? token_Refused = null;
            int refusals = 0;
            long length = 0;
            while (true)
            {
                await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    if (TryOpen(path) is FileStream fileStream)
                    {
                        return (fileStream, null);
                    }

                    if (nodeJobToken.Get(token_Refused) is not null)
                    {
                        (NodeWorkerOutcome? nodeWorkerOutcome, token_Refused) = await FetchAsync(jobId, sha256, nodeArtifactKind, path, directory_Private is null, nodeJobToken, cancellationToken).ConfigureAwait(false);
                        if (nodeWorkerOutcome is not null)
                        {
                            return (null, nodeWorkerOutcome);
                        }

                        if (token_Refused is null && TryOpen(path) is FileStream fileStream_New)
                        {
                            return (fileStream_New, null);
                        }

                        // A file that vanished again counts like a refusal.
                        FileInfo fileInfo = new(Path.ChangeExtension(path, ExtensionPartial));
                        long length_New = fileInfo.Exists ? fileInfo.Length : 0;
                        refusals = length_New > length ? 1 : refusals + 1;
                        length = length_New;
                        if (refusals >= RefusedTokens)
                        {
                            return (null, Failed(NodeJobReason.Crash, "ArtifactDownload", "An input file could not be downloaded."));
                        }
                    }
                }
                finally
                {
                    semaphoreSlim.Release();
                }

                // Outside the lock, so that another job with a valid token goes on with the same file.
                await nodeJobToken.GetAsync(token_Refused, cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Deletes cached files nobody used for a long time, then those used longest ago until the cache fits into its share, everything of the tray into its disk space, and the disk keeps its free space (08 §8). A job that reads one of them now goes on.
        /// </summary>
        /// <param name="bytes_Needed">The space that is about to be needed.</param>
        public void Sweep(long bytes_Needed = 0)
        {
            lock (@lock)
            {
                DirectoryInfo directoryInfo = new(ArtifactsDirectory);
                if (!directoryInfo.Exists || directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    return;
                }

                DateTime now = timeProvider.GetUtcNow().UtcDateTime;
                List<FileInfo> fileInfos = [.. directoryInfo.GetFiles().OrderBy(x => x.LastWriteTimeUtc)];

                NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions() ?? new NodeSettingOptions();
                long excess = fileInfos.Sum(x => x.Length) + bytes_Needed - Bytes(nodeSettingOptions.ArtifactCacheGiB);
                excess = Math.Max(excess, -SpareBytes(nodeSettingOptions, bytes_Needed));

                foreach (FileInfo fileInfo in fileInfos)
                {
                    // A job that starts now may have marked it as used since the list was made.
                    fileInfo.Refresh();
                    if (!fileInfo.Exists)
                    {
                        continue;
                    }

                    TimeSpan age = now - fileInfo.LastWriteTimeUtc;
                    bool isStored = string.Equals(fileInfo.Extension, FileExtension.Artifact, StringComparison.OrdinalIgnoreCase);
                    long length = fileInfo.Length;

                    // An unfinished download goes for its age only: it can be running.
                    if ((age > (isStored ? Timing.PackageAge : Timing.PartialAge) || (isStored && excess > 0)) && TryDelete(fileInfo.FullName))
                    {
                        excess -= length;
                    }
                }
            }
        }

        /// <summary>
        /// Makes room on the disk, at the cost of cached files and then of the refused outputs, which are kept only for a look into them.
        /// </summary>
        /// <param name="bytes_Needed">The space that is about to be needed.</param>
        /// <returns>True when that much can be written within the settings of the user.</returns>
        public bool TryMakeSpace(long bytes_Needed = 0)
        {
            NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions() ?? new NodeSettingOptions();
            if (SpareBytes(nodeSettingOptions, bytes_Needed) >= 0)
            {
                return true;
            }

            Sweep(bytes_Needed);

            DirectoryInfo directoryInfo = new(Path.Combine(dataDirectory, DirectoryName.Outbox, DirectoryName.Rejected));
            foreach (DirectoryInfo directoryInfo_Job in (directoryInfo.Exists ? directoryInfo.GetDirectories() : []).OrderBy(x => x.LastWriteTimeUtc))
            {
                if (SpareBytes(nodeSettingOptions, bytes_Needed) >= 0)
                {
                    return true;
                }

                Modify.TryDeleteDirectory(directoryInfo_Job.FullName);
            }

            return SpareBytes(nodeSettingOptions, bytes_Needed) >= 0;
        }

        private static long Bytes(int gibibytes)
        {
            return gibibytes * 1024L * 1024 * 1024;
        }

        private static NodeWorkerOutcome Failed(NodeJobReason nodeJobReason, string errorType, string message)
        {
            return new NodeWorkerOutcome(NodeOutboxKind.Fail, nodeJobReason, null, errorType, message, null);
        }

        private static string? ReadETag(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private static bool TryDelete(string path)
        {
            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Held by another program: the next sweep looks again.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Debug, "{Type}: an input file could not be deleted ({Error})", nameof(NodeArtifactCache), exception.GetType().Name);
                return false;
            }
        }

        // Downloads the file and gives it its name once its content has the id. Both null when it is stored; the token when the server refused it.
        private async Task<(NodeWorkerOutcome? NodeWorkerOutcome, string? Token_Refused)> FetchAsync(Guid jobId, string sha256, NodeArtifactKind nodeArtifactKind, string path, bool isCached, NodeJobToken nodeJobToken, CancellationToken cancellationToken)
        {
            string path_ETag = Path.ChangeExtension(path, ExtensionETag);
            string path_Partial = Path.ChangeExtension(path, ExtensionPartial);

            // The size is known only when the answer comes.
            if (isCached)
            {
                Sweep(DiGi.Node.Constants.Limit.ArtifactStoredBytes);
            }

            if (!TryMakeSpace(DiGi.Node.Constants.Limit.ArtifactStoredBytes))
            {
                return (Failed(NodeJobReason.Crash, "DiskSpace", "There is not enough free disk space for the input files."), null);
            }

            for (int i = 1; ; i++)
            {
                FileStream fileStream = new(path_Partial, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                await using (fileStream.ConfigureAwait(false))
                {
                    (NodeWebAPIResult<NodeTransfer> nodeWebAPIResult, string? token) = await DownloadAsync(jobId, sha256, fileStream, path_ETag, nodeJobToken, cancellationToken).ConfigureAwait(false);
                    if (!nodeWebAPIResult.IsSuccess)
                    {
                        return nodeWebAPIResult.StatusCode switch
                        {
                            401 => (null, token),
                            404 or 410 => (Failed(NodeJobReason.ArtifactMissing, nameof(NodeJobReason.ArtifactMissing), "The server no longer has an input file of the job."), null),
                            _ => (Failed(NodeJobReason.Crash, "ArtifactDownload", string.Format(CultureInfo.InvariantCulture, "An input file could not be downloaded (status {0}).", nodeWebAPIResult.StatusCode)), null)
                        };
                    }

                    fileStream.Position = 0;
                    if (string.Equals(await Query.ArtifactSha256Async(fileStream, nodeArtifactKind, cancellationToken).ConfigureAwait(false), sha256, StringComparison.Ordinal))
                    {
                        fileStream.Flush(true);
                        break;
                    }

                    // Something changed on the way or on the disk: from the beginning.
                    fileStream.SetLength(0);
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the downloaded input {Sha256} has another content (try {Try})", nameof(NodeArtifactCache), sha256, i);
                if (i >= WrongFiles)
                {
                    TryDelete(path_ETag);
                    return (Failed(NodeJobReason.Crash, "ArtifactDownload", "The server sent another input file than the job names."), null);
                }
            }

            await Modify.MoveAsync(path_Partial, path, cancellationToken: cancellationToken).ConfigureAwait(false);
            TryDelete(path_ETag);
            return (null, null);
        }

        private async Task<(NodeWebAPIResult<NodeTransfer> NodeWebAPIResult, string? Token)> DownloadAsync(Guid jobId, string sha256, FileStream fileStream, string path_ETag, NodeJobToken nodeJobToken, CancellationToken cancellationToken)
        {
            string? eTag = fileStream.Length > 0 ? ReadETag(path_ETag) : null;
            string? token = null;

            NodeWebAPIResult<NodeTransfer> result = await nodeDownloader.SendAsync(
                x =>
                {
                    // A renewal since the last try made the earlier token invalid.
                    token = nodeJobToken.Get(null);
                    return nodeWebAPIClient.DownloadArtifactAsync(jobId, sha256, fileStream, eTag, keep, token, x);
                },
                () => fileStream.Length,
                true,
                cancellationToken).ConfigureAwait(false);

            return (result, token);

            void keep(string? eTag_New)
            {
                eTag = eTag_New;
                if (eTag_New is null)
                {
                    TryDelete(path_ETag);
                }
                else
                {
                    File.WriteAllText(path_ETag, eTag_New);
                }
            }
        }

        // One job at a time works on a file of the cache. Nobody else looks into the folder of a job.
        private SemaphoreSlim Semaphore(string path, string? directory_Private)
        {
            return directory_Private is null ? semaphoreSlims.GetOrAdd(path, _ => new SemaphoreSlim(1)) : new SemaphoreSlim(1);
        }

        // What may still be written after bytes_Needed: below the disk space of the tray and above the free space of the disk. Negative when it does not fit.
        private long SpareBytes(NodeSettingOptions nodeSettingOptions, long bytes_Needed)
        {
            long result = new DriveInfo(dataDirectory).AvailableFreeSpace - Bytes(nodeSettingOptions.MinFreeDiskGiB);

            long used = 0;
            foreach (string name in new string[] { DirectoryName.Artifacts, DirectoryName.Files, DirectoryName.Jobs, DirectoryName.Outbox, DirectoryName.Packages, DirectoryName.Tools })
            {
                DirectoryInfo directoryInfo = new(Path.Combine(dataDirectory, name));
                if (directoryInfo.Exists)
                {
                    used += directoryInfo.EnumerateFiles("*", enumerationOptions).Sum(length);
                }
            }

            return Math.Min(result, Bytes(nodeSettingOptions.MaxDataDiskGiB) - used) - bytes_Needed;

            // The list of a folder shows an old size for a file that is still being written.
            static long length(FileInfo fileInfo)
            {
                try
                {
                    fileInfo.Refresh();
                    return fileInfo.Exists ? fileInfo.Length : 0;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    return 0;
                }
            }
        }

        // Opens a stored file and marks it as used. Null when it is not there. It may be deleted while it is open: whoever reads it goes on, and the next one fetches it again.
        private FileStream? TryOpen(string path)
        {
            try
            {
                FileStream result = new(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                try
                {
                    File.SetLastWriteTimeUtc(path, timeProvider.GetUtcNow().UtcDateTime);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Debug, "{Type}: an input file could not be marked as used ({Error})", nameof(NodeArtifactCache), exception.GetType().Name);
                }

                return result;
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                return null;
            }
        }
    }
}
