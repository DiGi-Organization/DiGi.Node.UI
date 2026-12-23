using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Posts the waiting final transitions (16 §6.1): retried with backoff until 200, or until a definitive refusal (400, 404, 409 or 413), which moves it aside. One delivery runs at a time.
    /// </summary>
    public class NodeOutboxSender : IDisposable
    {
        private readonly Dictionary<Guid, (int Failures, long Timestamp, TimeSpan Delay)> backoffs = [];

        private readonly NodeJobChannel nodeJobChannel;

        private readonly NodeOutboxStore nodeOutboxStore;

        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxSender"/> class.
        /// </summary>
        /// <param name="nodeOutboxStore">The waiting transitions.</param>
        /// <param name="nodeJobChannel">The requests to the server.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeOutboxSender(NodeOutboxStore nodeOutboxStore, NodeJobChannel nodeJobChannel, TimeProvider? timeProvider = null)
        {
            this.nodeOutboxStore = nodeOutboxStore;
            this.nodeJobChannel = nodeJobChannel;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Posts the transitions that are due.
        /// </summary>
        /// <param name="all">Whether every transition is posted now, due or not.</param>
        /// <param name="cancellationToken">The token that cancels the requests; only a requested cancellation is thrown.</param>
        /// <returns>The transitions that left the outbox, accepted or refused.</returns>
        public async Task<List<NodeOutboxEntry>> DeliverAsync(bool all = false, CancellationToken cancellationToken = default)
        {
            List<NodeOutboxEntry> result = [];

            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                foreach (NodeOutboxEntry nodeOutboxEntry in nodeOutboxStore.Entries())
                {
                    if (!all && backoffs.TryGetValue(nodeOutboxEntry.JobId, out (int Failures, long Timestamp, TimeSpan Delay) backoff) && timeProvider.GetElapsedTime(backoff.Timestamp) < backoff.Delay)
                    {
                        continue;
                    }

                    // TODO [NodeStepWorker]: remove once the outputs are uploaded first. Until then the server would call a complete without them a mismatch.
                    if (nodeOutboxEntry.Outputs?.Count > 0)
                    {
                        continue;
                    }

                    NodeWebAPIResult<NodeJobStateResult> nodeWebAPIResult = await PostAsync(nodeOutboxEntry, cancellationToken).ConfigureAwait(false);

                    // Any other 2xx, such as the page of a captive portal, is not an answer and the end stays.
                    if (nodeWebAPIResult.IsSuccess && nodeWebAPIResult.Value!.JobId == nodeOutboxEntry.JobId)
                    {
                        nodeOutboxStore.Remove(nodeOutboxEntry.JobId);
                    }
                    else if (nodeWebAPIResult.StatusCode is 400 or 404 or 409 or 413)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server refused the end of job {JobId} ({Kind}, status {Status}, code {Code})", nameof(NodeOutboxSender), nodeOutboxEntry.JobId, nodeOutboxEntry.Kind, nodeWebAPIResult.StatusCode, nodeWebAPIResult.Code ?? string.Empty);
                        nodeOutboxStore.Reject(nodeOutboxEntry.JobId);
                    }
                    else
                    {
                        int failures = backoffs.TryGetValue(nodeOutboxEntry.JobId, out (int Failures, long Timestamp, TimeSpan Delay) backoff_Previous) ? backoff_Previous.Failures + 1 : 1;

                        // Full jitter, so that machines that lost the server together do not come back together.
                        TimeSpan delay = Query.RetryDelay(failures, Timing.FirstOutboxRetry, Timing.LongestOutboxRetry) * Random.Shared.NextDouble();
                        if (nodeWebAPIResult.RetryAfter is TimeSpan retryAfter && retryAfter > delay)
                        {
                            delay = retryAfter < Timing.LongestRetryAfter ? retryAfter : Timing.LongestRetryAfter;
                        }

                        backoffs[nodeOutboxEntry.JobId] = (failures, timeProvider.GetTimestamp(), delay);
                        continue;
                    }

                    backoffs.Remove(nodeOutboxEntry.JobId);
                    result.Add(nodeOutboxEntry);
                }
            }
            finally
            {
                semaphoreSlim.Release();
            }

            return result;
        }

        /// <summary>
        /// Releases the lock of the deliveries.
        /// </summary>
        public void Dispose()
        {
            semaphoreSlim.Dispose();
            GC.SuppressFinalize(this);
        }

        private Task<NodeWebAPIResult<NodeJobStateResult>> PostAsync(NodeOutboxEntry nodeOutboxEntry, CancellationToken cancellationToken)
        {
            Guid jobId = nodeOutboxEntry.JobId;
            Guid claimId = nodeOutboxEntry.ClaimId;

            return nodeOutboxEntry.Kind switch
            {
                NodeOutboxKind.Complete => nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.CompleteJobAsync(jobId, new NodeJobCompleteRequest(claimId, nodeOutboxEntry.ResultJson, null, nodeOutboxEntry.Measures), token, cancellationToken_Request), cancellationToken),
                NodeOutboxKind.Canceled => nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.CanceledJobAsync(jobId, new NodeJobCanceledRequest(claimId, nodeOutboxEntry.Reason, null, nodeOutboxEntry.Measures), token, cancellationToken_Request), cancellationToken),
                NodeOutboxKind.Abandon => nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.AbandonJobAsync(jobId, new NodeJobAbandonRequest(claimId, nodeOutboxEntry.Reason == NodeJobReason.Undefined ? NodeJobReason.HandedBack : nodeOutboxEntry.Reason, false, nodeOutboxEntry.Measures), token, cancellationToken_Request), cancellationToken),
                _ => nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.FailJobAsync(jobId, new NodeJobFailRequest(claimId, nodeOutboxEntry.Reason, nodeOutboxEntry.ErrorType, nodeOutboxEntry.Message, null, null, nodeOutboxEntry.Measures), token, cancellationToken_Request), cancellationToken)
            };
        }
    }
}
