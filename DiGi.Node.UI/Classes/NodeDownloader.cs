using DiGi.Node.UI.Constants;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Repeats downloads until the server gives what was asked for or refuses it for good, a few at once (16 §8.2). Without an answer it waits on: the lease of the job decides then.
    /// </summary>
    internal sealed class NodeDownloader : IDisposable
    {
        private const int Downloads = 2;

        // How often the server may answer with an error before the download fails.
        private const int Refusals = 10;

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;

        private readonly SemaphoreSlim semaphoreSlim = new(Downloads);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDownloader"/> class.
        /// </summary>
        /// <param name="delayAsync">How to wait between two tries, or null for the real wait.</param>
        public NodeDownloader(Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.delayAsync = delayAsync ?? Task.Delay;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            semaphoreSlim.Dispose();
        }

        /// <summary>
        /// Sends until the answer is a success or a refusal that stays.
        /// </summary>
        /// <typeparam name="T">The answer of the route.</typeparam>
        /// <param name="func">Sends once.</param>
        /// <param name="func_Length">Tells how much arrived so far, or null; a try that got further starts the count again.</param>
        /// <param name="endsOnUnauthorized">Whether a 401 ends the download at once, because the caller waits for another token.</param>
        /// <param name="cancellationToken">The token that cancels the work; only a requested cancellation is thrown.</param>
        /// <returns>The success, or the refusal the download ended with.</returns>
        public async Task<NodeWebAPIResult<T>> SendAsync<T>(Func<CancellationToken, Task<NodeWebAPIResult<T>>> func, Func<long>? func_Length = null, bool endsOnUnauthorized = false, CancellationToken cancellationToken = default)
            where T : class
        {
            int failures = 0;
            int refusals = 0;
            while (true)
            {
                long length = func_Length?.Invoke() ?? 0;

                NodeWebAPIResult<T> result;
                await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    result = await func(cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    semaphoreSlim.Release();
                }

                if (result.IsSuccess)
                {
                    return result;
                }

                if (func_Length?.Invoke() > length)
                {
                    failures = 0;
                    refusals = 0;
                }

                failures++;
                if (!result.IsNetworkFailure)
                {
                    refusals++;
                }

                if (result.StatusCode is 403 or 404 or 410 or 413 or 426 || (endsOnUnauthorized && result.StatusCode == 401) || refusals >= Refusals)
                {
                    return result;
                }

                // Full jitter, so that machines that lost the server together do not come back together (16 §8.2).
                TimeSpan delay = Random.Shared.NextDouble() * Query.RetryDelay(failures, Timing.FirstDownloadRetry, Timing.LongestDownloadRetry);
                if (result.RetryAfter is TimeSpan retryAfter && retryAfter > delay)
                {
                    delay = retryAfter < Timing.LongestRetryAfter ? retryAfter : Timing.LongestRetryAfter;
                }

                await delayAsync(delay, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
