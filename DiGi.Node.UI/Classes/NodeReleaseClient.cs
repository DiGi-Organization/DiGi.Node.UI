using DiGi.Node.UI.Constants;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Reads the release files from the server (09 §4). Nothing it returns is trusted: the signature and the hashes are checked by the caller.
    /// </summary>
    internal sealed class NodeReleaseClient
    {
        // The index of today is about 60 KB; this leaves room and still keeps a wrong answer from filling the memory.
        private const int TextBytes = 4 * 1024 * 1024;

        // How often in a row a download may break without a single new byte.
        private const int Failures = 5;

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;
        private readonly HttpClient httpClient;
        private readonly TimeSpan stall;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeReleaseClient"/> class.
        /// </summary>
        /// <param name="httpClient">The client, whose base address is the folder with the release files. It must not follow redirects or unpack an answer.</param>
        /// <param name="stall">How long an answer may go without a byte, or null for <see cref="Timing.DownloadStall"/>.</param>
        /// <param name="delayAsync">How to wait between two tries, or null for the real wait.</param>
        public NodeReleaseClient(HttpClient httpClient, TimeSpan? stall = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.httpClient = httpClient;
            this.stall = stall ?? Timing.DownloadStall;
            this.delayAsync = delayAsync ?? Task.Delay;
        }

        /// <summary>
        /// Downloads a file. A broken download goes on where it stopped.
        /// </summary>
        /// <param name="fileName">The plain name of the file.</param>
        /// <param name="path">Where it is written; a file there is replaced.</param>
        /// <param name="size">The size the file must have. A longer answer is refused at its first byte too many.</param>
        /// <param name="progress">Told the percentage, 0 to 100, or null.</param>
        /// <param name="cancellationToken">The token that cancels the download.</param>
        /// <exception cref="IOException">The file could not be downloaded.</exception>
        public async Task DownloadAsync(string fileName, string path, long size, Action<int>? progress, CancellationToken cancellationToken = default)
        {
            FileStream fileStream = new(path, FileMode.Create, FileAccess.Write, FileShare.None);
            await using (fileStream.ConfigureAwait(false))
            {
                int failures = 0;
                while (true)
                {
                    long length = fileStream.Length;
                    string message = await PartAsync(fileName, fileStream, size, progress, cancellationToken).ConfigureAwait(false);
                    if (fileStream.Length == size)
                    {
                        return;
                    }

                    failures = fileStream.Length > length ? 1 : failures + 1;
                    if (failures >= Failures)
                    {
                        throw new IOException(string.Concat(fileName, " could not be downloaded: ", message));
                    }

                    // Full jitter, so that machines that lost the server together do not come back together (16 §8.2).
                    await delayAsync(Random.Shared.NextDouble() * Query.RetryDelay(failures, Timing.FirstDownloadRetry, Timing.LongestDownloadRetry), cancellationToken).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// Reads a signed document: the index of the newest release or the list of server keys.
        /// </summary>
        /// <param name="name">The name of the document in the folder with the release files.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The text of the document, or null when the server has none yet.</returns>
        /// <exception cref="IOException">The server gave no usable answer.</exception>
        public async Task<string?> TextAsync(string name, CancellationToken cancellationToken = default)
        {
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(stall);
            try
            {
                using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(name, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(false);
                if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                if (httpResponseMessage.StatusCode != HttpStatusCode.OK)
                {
                    throw new IOException(string.Concat(name, " could not be read: status ", ((int)httpResponseMessage.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture)));
                }

                await httpResponseMessage.Content.LoadIntoBufferAsync(TextBytes, cancellationTokenSource.Token).ConfigureAwait(false);
                return await httpResponseMessage.Content.ReadAsStringAsync(cancellationTokenSource.Token).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
            {
                throw new IOException(string.Concat(name, " could not be read: ", exception.GetType().Name), exception);
            }
        }

        // Reads on from the end of the file until the answer ends or breaks. Returns what went wrong, if anything did.
        private async Task<string> PartAsync(string fileName, FileStream fileStream, long size, Action<int>? progress, CancellationToken cancellationToken)
        {
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(stall);
            HttpResponseMessage? httpResponseMessage = null;
            try
            {
                long offset = fileStream.Length;
                Stream stream;
                try
                {
                    using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, fileName);
                    httpRequestMessage.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("identity"));
                    if (offset > 0)
                    {
                        // A package never changes under its name, and its hash is checked at the end.
                        httpRequestMessage.Headers.Range = new RangeHeaderValue(offset, null);
                    }

                    httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(false);
                    if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
                    {
                        // No second try helps.
                        throw new FileNotFoundException(string.Concat(fileName, " is not on the server."));
                    }

                    bool isPart = httpResponseMessage.StatusCode == HttpStatusCode.PartialContent && offset > 0 && httpResponseMessage.Content.Headers.ContentRange?.From == offset;
                    if (httpResponseMessage.StatusCode != HttpStatusCode.OK && !isPart)
                    {
                        return string.Concat("status ", ((int)httpResponseMessage.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture));
                    }

                    if (!isPart)
                    {
                        offset = 0;
                        fileStream.SetLength(0);
                    }

                    stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationTokenSource.Token).ConfigureAwait(false);
                }
                catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
                {
                    return exception.GetType().Name;
                }

                fileStream.Position = offset;
                byte[] bytes = new byte[128 * 1024];
                while (true)
                {
                    int count;
                    try
                    {
                        cancellationTokenSource.CancelAfter(stall);
                        count = await stream.ReadAsync(bytes, cancellationTokenSource.Token).ConfigureAwait(false);
                    }
                    catch (Exception exception) when (exception is IOException or HttpRequestException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
                    {
                        return exception.GetType().Name;
                    }

                    if (count == 0)
                    {
                        return "The answer ended too early";
                    }

                    offset += count;
                    if (offset > size)
                    {
                        throw new InvalidDataException(string.Concat(fileName, " is longer than the index says."));
                    }

                    // Outside the catch above: a full disk is not a broken connection, and trying again would not help.
                    await fileStream.WriteAsync(bytes.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                    progress?.Invoke((int)(offset * 100 / size));
                    if (offset == size)
                    {
                        // A byte more would be a wrong file; the hash is checked either way.
                        return string.Empty;
                    }
                }
            }
            finally
            {
                httpResponseMessage?.Dispose();
            }
        }
    }
}
