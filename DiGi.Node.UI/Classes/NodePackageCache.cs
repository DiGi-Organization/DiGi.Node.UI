using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The packages on this computer (06 §5). A package is downloaded once, continued after an interruption, verified in full before every start, and only then are its files put where sandboxes can read them.
    /// <para>The folder <c>packages</c> holds what was downloaded and stays closed to sandboxes. The folder <c>files</c> holds the unpacked files, each named by its hash, so packages share equal files.</para>
    /// </summary>
    internal sealed class NodePackageCache : IDisposable
    {
        /// <summary>
        /// The version of the runtime contract the worker of this tray offers.
        /// </summary>
        public const int RuntimeApi = 1;

        // A file used this recently can belong to a running job, which takes 12 hours at most.
        private static readonly TimeSpan inUse = TimeSpan.FromDays(1);

        private const int Downloads = 2;

        // How often the server may answer with an error, or send a wrong package, before the job fails. Without an answer the download waits: the lease decides then.
        private const int Refusals = 10;

        private const int WrongPackages = 3;

        private readonly string dataDirectory;
        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;
        private readonly Func<NodeSettingOptions?> func_NodeSettingOptions;
        private readonly NodeJobChannel nodeJobChannel;
        private readonly List<PackageKey> packageKeys;
        private readonly SemaphoreSlim semaphoreSlim_Downloads = new(Downloads);
        private readonly ConcurrentDictionary<string, SemaphoreSlim> semaphoreSlims = new(StringComparer.Ordinal);
        private readonly Lock @lock = new();
        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageCache"/> class.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="nodeJobChannel">The channel to the server. Its client is not the one of the control requests, so a download never holds up a lease (16 §8.1).</param>
        /// <param name="packageKeys">The release keys compiled into the application.</param>
        /// <param name="func_NodeSettingOptions">Gets the current settings.</param>
        /// <param name="timeProvider">The clock, or null for the one of the system.</param>
        /// <param name="delayAsync">How to wait between two tries, or null for the real wait.</param>
        public NodePackageCache(string dataDirectory, NodeJobChannel nodeJobChannel, IEnumerable<PackageKey> packageKeys, Func<NodeSettingOptions?> func_NodeSettingOptions, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.dataDirectory = Path.GetFullPath(dataDirectory);
            this.nodeJobChannel = nodeJobChannel;
            this.packageKeys = [.. packageKeys];
            this.func_NodeSettingOptions = func_NodeSettingOptions;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            this.delayAsync = delayAsync ?? Task.Delay;
        }

        private string FilesDirectory => Path.Combine(dataDirectory, DirectoryName.Files);

        private string PackagesDirectory => Path.Combine(dataDirectory, DirectoryName.Packages);

        /// <inheritdoc/>
        public void Dispose()
        {
            semaphoreSlim_Downloads.Dispose();
        }

        /// <summary>
        /// Puts a file that came with the tray among the unpacked files, where sandboxes can read it.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <param name="capabilitySid">The security identifier the unpacked files are opened to.</param>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>The place of the file, or null when it could not be put there.</returns>
        public async Task<string?> AddAsync(string path, string capabilitySid, CancellationToken cancellationToken = default)
        {
            try
            {
                if (!TryOpenDirectories(capabilitySid) || await Query.Sha256Async(path, cancellationToken).ConfigureAwait(false) is not string sha256)
                {
                    return null;
                }

                string result = Path.Combine(FilesDirectory, string.Concat(sha256, Path.GetExtension(path).ToLowerInvariant()));
                if (!string.Equals(await Query.Sha256Async(result, cancellationToken).ConfigureAwait(false), sha256, StringComparison.Ordinal))
                {
                    // A copy takes the rights of the folder; a file moved there would keep its own.
                    File.Copy(path, result, true);
                }

                Touch(result);
                return result;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: a file of the tray could not be put into the package cache", nameof(NodePackageCache));
                return null;
            }
        }

        /// <summary>
        /// Gets a package ready to run. Two jobs that need the same one share the download.
        /// </summary>
        /// <param name="nodePackageReference">The package the claim names.</param>
        /// <param name="capabilitySid">The security identifier the unpacked files are opened to.</param>
        /// <param name="cancellationToken">The token that cancels the work; what was downloaded so far is kept.</param>
        /// <returns>The package, or how the job ends without it.</returns>
        public async Task<NodePackageResult> GetAsync(NodePackageReference? nodePackageReference, string capabilitySid, CancellationToken cancellationToken = default)
        {
            // The hash becomes a file name, so it has to be one before anything else is done with it.
            if (nodePackageReference?.Sha256 is not string sha256 || sha256.Length != 64 || !sha256.All(char.IsAsciiHexDigitLower))
            {
                return Rejected("The claim names no package");
            }

            if (!TryOpenDirectories(capabilitySid))
            {
                return Failed("PackageCache", "The package cache could not be opened.");
            }

            SemaphoreSlim semaphoreSlim = semaphoreSlims.GetOrAdd(sha256, _ => new SemaphoreSlim(1));
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                string path_Package = PackagePath(sha256, ".zip");
                string path_Manifest = PackagePath(sha256, ".json");

                NodePackageResult? result = null;
                if (File.Exists(path_Package) && File.Exists(path_Manifest))
                {
                    result = await OpenAsync(sha256, nodePackageReference.ManifestSha256, cancellationToken).ConfigureAwait(false);
                    if (result.NodeWorkerOutcome is null)
                    {
                        return result;
                    }

                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the stored package {Sha256} is not usable and is fetched again ({Message})", nameof(NodePackageCache), sha256, result.NodeWorkerOutcome.Message ?? string.Empty);
                    Delete(path_Package);
                    Delete(path_Manifest);
                }

                NodeWorkerOutcome? nodeWorkerOutcome = await FetchAsync(sha256, nodePackageReference.ManifestSha256, cancellationToken).ConfigureAwait(false);
                if (nodeWorkerOutcome is not null)
                {
                    return new NodePackageResult(nodeWorkerOutcome);
                }

                result = await OpenAsync(sha256, nodePackageReference.ManifestSha256, cancellationToken).ConfigureAwait(false);
                if (result.NodeWorkerOutcome?.Reason == NodeJobReason.PackageRejected)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the package {Sha256} was refused ({Message})", nameof(NodePackageCache), sha256, result.NodeWorkerOutcome.Message ?? string.Empty);
                    Delete(path_Package);
                    Delete(path_Manifest);
                }

                return result;
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// Deletes cached files nobody used for a long time, then the oldest ones until the cache fits into its share and the disk keeps its free space (08 §8). A file a running job may use stays. What is missing later is unpacked or downloaded again.
        /// </summary>
        /// <param name="bytes_Needed">The space a package is about to need.</param>
        public void Sweep(long bytes_Needed = 0)
        {
            lock (@lock)
            {
                DateTime now = timeProvider.GetUtcNow().UtcDateTime;
                List<FileInfo> fileInfos = [];
                foreach (string directory in new string[] { PackagesDirectory, FilesDirectory })
                {
                    if (Directory.Exists(directory))
                    {
                        fileInfos.AddRange(new DirectoryInfo(directory).GetFiles());
                    }
                }

                fileInfos.Sort((x, y) => x.LastWriteTimeUtc.CompareTo(y.LastWriteTimeUtc));

                NodeSettingOptions nodeSettingOptions = func_NodeSettingOptions() ?? new NodeSettingOptions();
                long excess = fileInfos.Sum(x => x.Length) + bytes_Needed - Bytes(nodeSettingOptions.PackageCacheGiB);
                excess = Math.Max(excess, Bytes(nodeSettingOptions.MinFreeDiskGiB) + bytes_Needed - FreeBytes());

                foreach (FileInfo fileInfo in fileInfos)
                {
                    // A job that starts now may have marked it as used since the list was made.
                    fileInfo.Refresh();
                    if (!fileInfo.Exists)
                    {
                        continue;
                    }

                    TimeSpan age = now - fileInfo.LastWriteTimeUtc;
                    TimeSpan age_Longest = string.Equals(fileInfo.Extension, ".partial", StringComparison.OrdinalIgnoreCase) ? Timing.PartialAge : Timing.PackageAge;
                    long length = fileInfo.Length;
                    if ((age > age_Longest || (excess > 0 && age > inUse)) && Delete(fileInfo.FullName))
                    {
                        excess -= length;
                    }
                }
            }
        }

        private static long Bytes(int gibibytes)
        {
            return gibibytes * 1024L * 1024 * 1024;
        }

        private static bool Delete(string path)
        {
            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: a cached file could not be deleted", nameof(NodePackageCache));
                return false;
            }
        }

        private static NodePackageResult Failed(string errorType, string message)
        {
            return new NodePackageResult(new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.Crash, null, errorType, message, null));
        }

        private static NodePackageResult Rejected(string? message)
        {
            return new NodePackageResult(new NodeWorkerOutcome(NodeOutboxKind.Fail, NodeJobReason.PackageRejected, null, nameof(NodeJobReason.PackageRejected), message, null));
        }

        private static byte[]? ManifestBytes(NodeSignedManifestResult? nodeSignedManifestResult)
        {
            try
            {
                return nodeSignedManifestResult?.Manifest is string manifest ? System.Convert.FromBase64String(manifest) : null;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        // Downloads the manifest and then the package. Null when both are stored; whether the files are the signed ones is checked when the package is opened.
        private async Task<NodeWorkerOutcome?> FetchAsync(string sha256, string? sha256_Manifest, CancellationToken cancellationToken)
        {
            (NodeSignedManifestResult? nodeSignedManifestResult, NodeWorkerOutcome? nodeWorkerOutcome) = await SendAsync((x, token, cancellationToken_Request) => x.PackageManifestAsync(sha256, token, cancellationToken_Request), null, cancellationToken).ConfigureAwait(false);
            if (nodeWorkerOutcome is not null)
            {
                return nodeWorkerOutcome;
            }

            // Nothing large is downloaded for a manifest nobody trusted has signed.
            byte[]? bytes = ManifestBytes(nodeSignedManifestResult);
            string? message = ManifestRejectionMessage(bytes, nodeSignedManifestResult!.Signature, sha256_Manifest, out PackageManifest? packageManifest);
            if (message is not null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the manifest of the package {Sha256} was refused ({Message})", nameof(NodePackageCache), sha256, message);
                return Rejected(message).NodeWorkerOutcome;
            }

            string path_Partial = PackagePath(sha256, ".partial");
            FileInfo fileInfo = new(path_Partial);

            // The package and its unpacked files; a package is at most a little larger than what is in it.
            long bytes_Needed = (2 * (packageManifest!.Files?.Sum(x => x.Size) ?? 0)) - (fileInfo.Exists ? fileInfo.Length : 0);
            Sweep(bytes_Needed);
            if (FreeBytes() - bytes_Needed < Bytes((func_NodeSettingOptions() ?? new NodeSettingOptions()).MinFreeDiskGiB))
            {
                return Failed("DiskSpace", "There is not enough free disk space for the package.").NodeWorkerOutcome;
            }

            for (int i = 1; ; i++)
            {
                FileStream fileStream = new(path_Partial, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                await using (fileStream.ConfigureAwait(false))
                {
                    (_, nodeWorkerOutcome) = await SendAsync((x, token, cancellationToken_Request) => x.DownloadPackageAsync(sha256, fileStream, token, cancellationToken_Request), () => fileStream.Length, cancellationToken).ConfigureAwait(false);
                    if (nodeWorkerOutcome is not null)
                    {
                        return nodeWorkerOutcome;
                    }

                    fileStream.Position = 0;
                    if (string.Equals(System.Convert.ToHexStringLower(await SHA256.HashDataAsync(fileStream, cancellationToken).ConfigureAwait(false)), sha256, StringComparison.Ordinal))
                    {
                        fileStream.Flush(true);
                        break;
                    }

                    // Something changed on the way or on the disk: from the beginning.
                    fileStream.SetLength(0);
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the downloaded package {Sha256} has another hash (try {Try})", nameof(NodePackageCache), sha256, i);
                if (i >= WrongPackages)
                {
                    return Rejected("The downloaded package is not the one the job names").NodeWorkerOutcome;
                }
            }

            File.Move(path_Partial, PackagePath(sha256, ".zip"), true);
            return Modify.WriteAllTextAtomically(PackagePath(sha256, ".json"), Core.Convert.ToSystem_String(nodeSignedManifestResult))
                ? null
                : Failed("PackageCache", "The package could not be stored.").NodeWorkerOutcome;
        }

        // Sends until the server gives what was asked for. func_Length tells how much arrived so far: a try that got further starts the count again.
        private async Task<(T? Value, NodeWorkerOutcome? NodeWorkerOutcome)> SendAsync<T>(Func<NodeWebAPIClient, string, CancellationToken, Task<NodeWebAPIResult<T>>> func, Func<long>? func_Length, CancellationToken cancellationToken)
            where T : class
        {
            int failures = 0;
            int refusals = 0;
            while (true)
            {
                long length = func_Length?.Invoke() ?? 0;

                NodeWebAPIResult<T> nodeWebAPIResult;
                await semaphoreSlim_Downloads.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    nodeWebAPIResult = await nodeJobChannel.SendAsync(func, cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    semaphoreSlim_Downloads.Release();
                }

                if (nodeWebAPIResult.IsSuccess)
                {
                    return (nodeWebAPIResult.Value, null);
                }

                if (func_Length?.Invoke() > length)
                {
                    failures = 0;
                    refusals = 0;
                }

                failures++;
                if (!nodeWebAPIResult.IsNetworkFailure)
                {
                    refusals++;
                }

                if (nodeWebAPIResult.StatusCode is 403 or 404 or 413 or 426 || refusals >= Refusals)
                {
                    return (null, Failed("PackageDownload", string.Format(CultureInfo.InvariantCulture, "The package could not be downloaded (status {0}).", nodeWebAPIResult.StatusCode)).NodeWorkerOutcome);
                }

                // Full jitter, so that machines that lost the server together do not come back together (16 §8.2).
                TimeSpan delay = Random.Shared.NextDouble() * Query.RetryDelay(failures, Timing.FirstDownloadRetry, Timing.LongestDownloadRetry);
                if (nodeWebAPIResult.RetryAfter is TimeSpan retryAfter && retryAfter > delay)
                {
                    delay = retryAfter < Timing.LongestRetryAfter ? retryAfter : Timing.LongestRetryAfter;
                }

                await delayAsync(delay, cancellationToken).ConfigureAwait(false);
            }
        }

        private long FreeBytes()
        {
            return new DriveInfo(dataDirectory).AvailableFreeSpace;
        }

        private string? ManifestRejectionMessage(byte[]? bytes, PackageSignature? packageSignature, string? sha256_Manifest, out PackageManifest? packageManifest)
        {
            packageManifest = null;
            if (bytes is null || !packageKeys.Exists(x => x.IsSignatureValid(bytes, NamedSignature(bytes, packageSignature))))
            {
                return "The signature is not valid, or its key is not trusted";
            }

            if (sha256_Manifest is not null && !string.Equals(sha256_Manifest, System.Convert.ToHexStringLower(SHA256.HashData(bytes)), StringComparison.Ordinal))
            {
                return "The manifest is not the one the job names";
            }

            try
            {
                packageManifest = Core.Convert.ToDiGi<PackageManifest>(System.Text.Encoding.UTF8.GetString(bytes))?.FirstOrDefault();
            }
            catch (Exception)
            {
                // The reader throws a different type for each kind of damage. Whatever it is, the missing manifest is refused below.
                packageManifest = null;
            }

            return packageManifest.RejectionMessage();
        }

        // Verifies the stored package in full and unpacks the files that are missing or damaged, from the same open file, so nothing can change in between.
        private async Task<NodePackageResult> OpenAsync(string sha256, string? sha256_Manifest, CancellationToken cancellationToken)
        {
            string path_Package = PackagePath(sha256, ".zip");
            string path_Manifest = PackagePath(sha256, ".json");

            try
            {
                NodeSignedManifestResult? nodeSignedManifestResult = JsonNode.Parse(await File.ReadAllTextAsync(path_Manifest, cancellationToken).ConfigureAwait(false)) is JsonObject jsonObject ? new NodeSignedManifestResult(jsonObject) : null;
                byte[]? bytes = ManifestBytes(nodeSignedManifestResult);

                FileStream fileStream = new(path_Package, FileMode.Open, FileAccess.Read, FileShare.Read);
                await using (fileStream.ConfigureAwait(false))
                {
                    if (!string.Equals(System.Convert.ToHexStringLower(await SHA256.HashDataAsync(fileStream, cancellationToken).ConfigureAwait(false)), sha256, StringComparison.Ordinal))
                    {
                        return Rejected("The stored package is damaged");
                    }

                    if (sha256_Manifest is not null && (bytes is null || !string.Equals(sha256_Manifest, System.Convert.ToHexStringLower(SHA256.HashData(bytes)), StringComparison.Ordinal)))
                    {
                        return Rejected("The manifest is not the one the job names");
                    }

                    // TODO [NodeUserPackages]: pass NodeKeyListUpdater.PackageKeyList, and look for its keys in NamedSignature, once the first-run confirmation exists (D141). Until then every user package is refused.
                    PackageVerificationResult packageVerificationResult = DiGi.Node.Query.PackageVerificationResult(bytes, NamedSignature(bytes, nodeSignedManifestResult?.Signature), fileStream, packageKeys, null, RuntimeApi, timeProvider.GetUtcNow());
                    if (!packageVerificationResult.Verified || packageVerificationResult.PackageManifest is not PackageManifest packageManifest)
                    {
                        return Rejected(packageVerificationResult.Message);
                    }

                    Dictionary<string, string> paths = await UnpackAsync(packageManifest, fileStream, cancellationToken).ConfigureAwait(false);

                    Touch(path_Package);
                    Touch(path_Manifest);
                    return new NodePackageResult(packageManifest, paths);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
            {
                Serilog.Modify.Log(exception, "{Type}: the package {Sha256} could not be opened", nameof(NodePackageCache), sha256);
                return Failed(exception.GetType().Name, "The package could not be opened.");
            }
        }

        // The server does not keep which key signed a package. The key that fits is found here; the check itself stays the same.
        private PackageSignature? NamedSignature(byte[]? bytes, PackageSignature? packageSignature)
        {
            if (packageSignature is null || packageSignature.KeyId is not null)
            {
                return packageSignature;
            }

            return packageKeys.Select(x => new PackageSignature(packageSignature.Algorithm, x.KeyId, packageSignature.Value)).FirstOrDefault(x => packageKeys.Exists(y => y.IsSignatureValid(bytes, x)));
        }

        private string PackagePath(string sha256, string extension)
        {
            return Path.Combine(PackagesDirectory, string.Concat(sha256, extension));
        }

        private void Touch(string path)
        {
            File.SetLastWriteTimeUtc(path, timeProvider.GetUtcNow().UtcDateTime);
        }

        // The folder of the unpacked files gets its rights when it is made. One that is there already must be a real folder that sandboxes can read and not write.
        private bool TryOpenDirectories(string capabilitySid)
        {
            lock (@lock)
            {
                Directory.CreateDirectory(PackagesDirectory);

                DirectoryInfo directoryInfo_Packages = new(PackagesDirectory);
                DirectoryInfo directoryInfo_Files = new(FilesDirectory);
                if (directoryInfo_Packages.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    return false;
                }

                return directoryInfo_Files.Exists
                    ? !directoryInfo_Files.Attributes.HasFlag(FileAttributes.ReparsePoint) && Modify.TryGrantSandboxRead(FilesDirectory, [capabilitySid])
                    : Create.SandboxDirectory(FilesDirectory, capabilitySid, false) is not null;
            }
        }

        private async Task<Dictionary<string, string>> UnpackAsync(PackageManifest packageManifest, Stream stream, CancellationToken cancellationToken)
        {
            Dictionary<string, string> result = new(StringComparer.Ordinal);

            stream.Position = 0;
            using ZipArchive zipArchive = new(stream, ZipArchiveMode.Read, true);
            foreach (PackageFile packageFile in packageManifest.Files ?? [])
            {
                // The extension stays: Windows loads no library from a file without one.
                string path = Path.Combine(FilesDirectory, string.Concat(packageFile.Sha256, Path.GetExtension(packageFile.Path!).ToLowerInvariant()));
                if (File.Exists(path))
                {
                    // Before the check, so that the sweep leaves it alone from here on.
                    Touch(path);
                }

                if (!string.Equals(await Query.Sha256Async(path, cancellationToken).ConfigureAwait(false), packageFile.Sha256, StringComparison.Ordinal))
                {
                    string path_New = string.Concat(path, ".", Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture), ".tmp");
                    try
                    {
                        FileStream fileStream = new(path_New, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                        await using (fileStream.ConfigureAwait(false))
                        {
                            Stream stream_Entry = await zipArchive.GetEntry(packageFile.Path!)!.OpenAsync(cancellationToken).ConfigureAwait(false);
                            await using (stream_Entry.ConfigureAwait(false))
                            {
                                await stream_Entry.CopyToAsync(fileStream, cancellationToken).ConfigureAwait(false);
                            }

                            fileStream.Flush(true);
                        }

                        File.Move(path_New, path, true);
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        // Another package with the same file can have been first; its worker may hold the file already.
                        if (!string.Equals(await Query.Sha256Async(path, cancellationToken).ConfigureAwait(false), packageFile.Sha256, StringComparison.Ordinal))
                        {
                            throw;
                        }
                    }
                    finally
                    {
                        File.Delete(path_New);
                    }
                }

                Touch(path);
                result[packageFile.Path!] = path;
            }

            return result;
        }
    }
}
