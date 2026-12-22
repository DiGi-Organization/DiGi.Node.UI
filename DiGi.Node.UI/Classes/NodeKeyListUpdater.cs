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

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Keeps the newest list of server keys (07 §5): fetched at the start and when the server names a higher serial, checked against the release keys, and stored outside the program folder.
    /// <para>A list with a lower serial than the stored one is refused, whatever the server says, so that a revoked key does not come back.</para>
    /// </summary>
    public sealed class NodeKeyListUpdater : IDisposable
    {
        private const string RouteName_Keys = "keys";

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;
        private readonly HttpClient httpClient;
        private readonly Lock @lock = new();
        private readonly NodeReleaseClient nodeReleaseClient;
        private readonly List<PackageKey> packageKeys;
        private readonly string path;
        private readonly TimeProvider timeProvider;
        private bool isLoaded;
        private PackageKeyList? packageKeyList;
        private int serial_Requested;
        private TaskCompletionSource taskCompletionSource_Request = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private string? text_Stored;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeKeyListUpdater"/> class.
        /// </summary>
        /// <param name="httpClient">The client of the release files, whose base address is the folder with them. It must not follow redirects and is disposed with this object.</param>
        /// <param name="packageKeys">The release keys compiled into the application.</param>
        /// <param name="path">The file the list is kept in.</param>
        /// <param name="timeProvider">The clock, or null for the one of the system.</param>
        /// <param name="stall">How long an answer may take, or null for the usual time.</param>
        /// <param name="delayAsync">How to wait, or null for the real wait.</param>
        public NodeKeyListUpdater(HttpClient httpClient, IEnumerable<PackageKey> packageKeys, string path, TimeProvider? timeProvider = null, TimeSpan? stall = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.httpClient = httpClient;
            this.packageKeys = [.. packageKeys];
            this.path = path;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            this.delayAsync = delayAsync ?? Task.Delay;
            nodeReleaseClient = new NodeReleaseClient(httpClient, stall, delayAsync);
        }

        /// <summary>
        /// Gets the list to check user packages with, or null when there is none or its time is over. It is looked at anew for every use, because a list expires while the tray runs.
        /// </summary>
        public PackageKeyList? PackageKeyList
        {
            get
            {
                lock (@lock)
                {
                    return packageKeyList.IsValid(timeProvider.GetUtcNow()) ? packageKeyList : null;
                }
            }
        }

        /// <summary>
        /// Gets the serial of the stored list, or 0 without one. An expired list keeps its serial: no older one is taken after it.
        /// </summary>
        public int Serial
        {
            get
            {
                lock (@lock)
                {
                    return packageKeyList?.Serial ?? 0;
                }
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            httpClient.Dispose();
        }

        /// <summary>
        /// Reads the stored list at its first call, then fetches the one of the server once.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>True when there is nothing more to do now; false when it should be tried again soon.</returns>
        public async Task<bool> CheckAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // Without the stored serial no list is taken: it could be an older one.
                await LoadAsync(cancellationToken).ConfigureAwait(false);

                string? text = await nodeReleaseClient.TextAsync(RouteName_Keys, cancellationToken).ConfigureAwait(false);
                if (text is null)
                {
                    // No list yet, unless the server has just said that there is one.
                    return !IsBehind();
                }

                PackageKeyList? packageKeyList_New = Read(text, out string? text_New);
                string? message = packageKeyList_New is null ? "The signature is not valid, or its key is not trusted" : packageKeyList_New.RejectionMessage(Serial, timeProvider.GetUtcNow());
                if (message is not null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the list of server keys was refused: {Message}", nameof(NodeKeyListUpdater), message);
                    return false;
                }

                if (string.Equals(text_New, text_Stored, StringComparison.Ordinal))
                {
                    return !IsBehind();
                }

                // It counts at once, also when it cannot be stored: it may take a stolen key away.
                lock (@lock)
                {
                    packageKeyList = packageKeyList_New;
                }

                if (!Modify.WriteAllTextAtomically(path, text_New))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the list of server keys could not be stored", nameof(NodeKeyListUpdater));
                    return false;
                }

                text_Stored = text_New;
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: the list of server keys {Serial} is stored", nameof(NodeKeyListUpdater), packageKeyList_New!.Serial);
                return !IsBehind();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the list of server keys could not be fetched ({Error}: {Message})", nameof(NodeKeyListUpdater), exception.GetType().Name, exception.Message);
                return false;
            }
        }

        /// <summary>
        /// Fetches the list soon, because the heartbeat names a higher serial. Each serial is asked for once; the pause after a failure stays as it is.
        /// </summary>
        /// <param name="serial">The serial. One that is not higher than the stored one is ignored.</param>
        public void Request(int serial)
        {
            lock (@lock)
            {
                if (serial > serial_Requested && serial > (packageKeyList?.Serial ?? 0))
                {
                    serial_Requested = serial;
                    taskCompletionSource_Request.TrySetResult();
                }
            }
        }

        /// <summary>
        /// Keeps the list until it is cancelled: it is fetched now and when <see cref="Request"/> asks for it.
        /// </summary>
        /// <param name="cancellationToken">The token that ends it.</param>
        /// <returns>A task that ends with the cancellation, or at once in a version without a release key.</returns>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            // Without a key every list is refused, so nobody has to be asked.
            if (packageKeys.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: this version has no release key and keeps no list of server keys", nameof(NodeKeyListUpdater));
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
                        await task_Request.WaitAsync(cancellationToken).ConfigureAwait(false);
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

        // The server named a serial that its list does not have yet.
        private bool IsBehind()
        {
            lock (@lock)
            {
                return serial_Requested > (packageKeyList?.Serial ?? 0);
            }
        }

        // A missing or damaged file means no list. One that cannot be read now throws, and is tried again.
        private async Task LoadAsync(CancellationToken cancellationToken)
        {
            if (isLoaded)
            {
                return;
            }

            if (File.Exists(path))
            {
                PackageKeyList? packageKeyList_Stored = Read(await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false), out string? text);
                if (packageKeyList_Stored is null || packageKeyList_Stored.Serial < 1)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the stored list of server keys is damaged, or no trusted key signed it", nameof(NodeKeyListUpdater));
                }
                else
                {
                    text_Stored = text;
                    lock (@lock)
                    {
                        packageKeyList = packageKeyList_Stored;
                    }
                }
            }

            isLoaded = true;
        }

        // The list in a text, and the text as it is stored; null when it is damaged or no trusted key signed it.
        private PackageKeyList? Read(string text, out string? text_Signed)
        {
            text_Signed = null;
            try
            {
                if (JsonNode.Parse(text) is JsonObject jsonObject && new NodeSignedContent(jsonObject) is NodeSignedContent nodeSignedContent && nodeSignedContent.TryGetSignedContent(SignaturePurpose.KeyList, packageKeys, out PackageKeyList? result))
                {
                    text_Signed = nodeSignedContent.ToJsonObject()?.ToJsonString();
                    return result;
                }
            }
            catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or InvalidCastException or ArgumentException)
            {
            }

            return null;
        }
    }
}
