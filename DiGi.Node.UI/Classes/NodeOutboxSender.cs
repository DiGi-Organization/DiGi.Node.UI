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
    /// Posts the waiting final transitions (16 §6.1): retried with backoff until 200, or until a definitive refusal (400, 404, 409 or 413), which moves it aside. The outputs of a step go first, beside the loop, so a long upload holds nothing up. One delivery runs at a time.
    /// </summary>
    public class NodeOutboxSender : IDisposable
    {
        private readonly Dictionary<Guid, (int Failures, long Timestamp, TimeSpan Delay)> backoffs = [];

        private readonly NodeJobChannel nodeJobChannel;

        private readonly NodeOutboxStore nodeOutboxStore;

        private readonly NodeOutputSender nodeOutputSender;

        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxSender"/> class.
        /// </summary>
        /// <param name="nodeOutboxStore">The waiting transitions.</param>
        /// <param name="nodeJobChannel">The requests to the server.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">The wait between two tries of an upload, or null for one on the clock.</param>
        public NodeOutboxSender(NodeOutboxStore nodeOutboxStore, NodeJobChannel nodeJobChannel, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.nodeOutboxStore = nodeOutboxStore;
            this.nodeJobChannel = nodeJobChannel;
            this.timeProvider = timeProvider ?? TimeProvider.System;

            nodeOutputSender = new NodeOutputSender(nodeOutboxStore, nodeJobChannel, this.timeProvider, delayAsync);
            nodeOutputSender.Changed += (s, e) => Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Occurs when the uploads of a job have ended, so that its end can be posted. It is raised on any thread.
        /// </summary>
        public event EventHandler? Changed;

        /// <summary>
        /// Gets whether outputs are on their way.
        /// </summary>
        public bool IsSending => nodeOutputSender.IsSending;

        /// <summary>
        /// Gets whether outputs are on their way and came further lately.
        /// </summary>
        public bool IsAdvancing => nodeOutputSender.IsAdvancing;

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
                foreach (NodeOutboxEntry nodeOutboxEntry_Waiting in nodeOutboxStore.Entries())
                {
                    NodeOutboxEntry nodeOutboxEntry = nodeOutboxEntry_Waiting;
                    if (!all && backoffs.TryGetValue(nodeOutboxEntry.JobId, out (int Failures, long Timestamp, TimeSpan Delay) backoff) && timeProvider.GetElapsedTime(backoff.Timestamp) < backoff.Delay)
                    {
                        continue;
                    }

                    // The server would call an end without the outputs a mismatch.
                    if (nodeOutboxEntry.Outputs?.Count > 0)
                    {
                        NodeOutputDelivery nodeOutputDelivery = nodeOutputSender.Deliver(nodeOutboxEntry);
                        if (nodeOutputDelivery.State == NodeOutputDeliveryState.Refused)
                        {
                            nodeOutboxStore.Reject(nodeOutboxEntry.JobId);
                            Forget(nodeOutboxEntry.JobId);
                            result.Add(nodeOutboxEntry);
                            continue;
                        }

                        if (nodeOutputDelivery.State == NodeOutputDeliveryState.Failed)
                        {
                            NodeOutboxEntry nodeOutboxEntry_Failed = Create.NodeOutboxEntry(nodeOutboxEntry.JobId, nodeOutboxEntry.ClaimId, new NodeWorkerOutcome(NodeOutboxKind.Fail, nodeOutputDelivery.Reason, null, "OutputRefused", nodeOutputDelivery.Message, nodeOutboxEntry.Measures), nodeOutboxEntry.CreatedAt);
                            if (!nodeOutboxStore.Write(nodeOutboxEntry_Failed))
                            {
                                continue;
                            }

                            nodeOutputSender.Forget(nodeOutboxEntry.JobId);
                            nodeOutboxEntry = nodeOutboxEntry_Failed;
                        }
                        else if (nodeOutputDelivery.State != NodeOutputDeliveryState.Delivered)
                        {
                            continue;
                        }
                    }

                    NodeWebAPIResult<NodeJobStateResult> nodeWebAPIResult = await PostAsync(nodeOutboxEntry, cancellationToken).ConfigureAwait(false);

                    // Any other 2xx, such as the page of a captive portal, is not an answer and the end stays.
                    if (nodeWebAPIResult.IsSuccess && nodeWebAPIResult.Value!.JobId == nodeOutboxEntry.JobId)
                    {
                        if (nodeOutboxEntry.Kind == NodeOutboxKind.Complete && nodeWebAPIResult.Value.Status == NodeJobStatus.Failed)
                        {
                            // The files stay for a while, for whoever looks into it.
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server took the end of job {JobId} but not its outputs ({Reason})", nameof(NodeOutboxSender), nodeOutboxEntry.JobId, nodeWebAPIResult.Value.Reason);
                            nodeOutboxStore.Reject(nodeOutboxEntry.JobId);
                        }
                        else
                        {
                            nodeOutboxStore.Remove(nodeOutboxEntry.JobId);
                        }
                    }
                    else if (nodeWebAPIResult.StatusCode is 400 or 404 or 409 or 413)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server refused the end of job {JobId} ({Kind}, status {Status}, code {Code})", nameof(NodeOutboxSender), nodeOutboxEntry.JobId, nodeOutboxEntry.Kind, nodeWebAPIResult.StatusCode, nodeWebAPIResult.Code ?? string.Empty);
                        nodeOutboxStore.Reject(nodeOutboxEntry.JobId);
                    }
                    else
                    {
                        BackOff(nodeOutboxEntry.JobId, nodeWebAPIResult.RetryAfter);
                        continue;
                    }

                    Forget(nodeOutboxEntry.JobId);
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
        /// Ends the uploads and releases the lock of the deliveries.
        /// </summary>
        public void Dispose()
        {
            nodeOutputSender.Dispose();
            semaphoreSlim.Dispose();
            GC.SuppressFinalize(this);
        }

        private void BackOff(Guid jobId, TimeSpan? retryAfter)
        {
            int failures = backoffs.TryGetValue(jobId, out (int Failures, long Timestamp, TimeSpan Delay) backoff) ? backoff.Failures + 1 : 1;

            // Full jitter, so that machines that lost the server together do not come back together.
            TimeSpan delay = Query.RetryDelay(failures, Timing.FirstOutboxRetry, Timing.LongestOutboxRetry) * Random.Shared.NextDouble();
            if (retryAfter > delay)
            {
                delay = retryAfter.Value < Timing.LongestRetryAfter ? retryAfter.Value : Timing.LongestRetryAfter;
            }

            backoffs[jobId] = (failures, timeProvider.GetTimestamp(), delay);
        }

        // An entry another program holds stays, and is tried again more and more slowly.
        private void Forget(Guid jobId)
        {
            if (nodeOutboxStore.Contains(jobId))
            {
                BackOff(jobId, null);
                return;
            }

            backoffs.Remove(jobId);
            nodeOutputSender.Forget(jobId);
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
