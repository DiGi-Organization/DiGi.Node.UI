using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Enums;
using System;
using System.Text;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the final transition of a job from how it ended, kept inside the limits of the server (04 §4): a result over 1 MiB or a missing one becomes a failure, and the message is cut to 4 KB.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that holds it.</param>
        /// <param name="nodeWorkerOutcome">How the job ended, or null when its worker said nothing.</param>
        /// <param name="createdAt">The time of the entry.</param>
        /// <returns>The entry to keep in the outbox.</returns>
        public static NodeOutboxEntry NodeOutboxEntry(Guid jobId, Guid claimId, NodeWorkerOutcome? nodeWorkerOutcome, DateTimeOffset createdAt)
        {
            if (nodeWorkerOutcome is null || nodeWorkerOutcome.Kind == NodeOutboxKind.Undefined)
            {
                return new NodeOutboxEntry(jobId, claimId, NodeOutboxKind.Fail, NodeJobReason.Crash, null, "NoOutcome", "The worker ended without saying how.", nodeWorkerOutcome?.Measures, createdAt);
            }

            NodeOutboxKind nodeOutboxKind = nodeWorkerOutcome.Kind;
            NodeJobReason nodeJobReason = nodeWorkerOutcome.Reason;
            string? resultJson = nodeWorkerOutcome.ResultJson;
            string? errorType = nodeWorkerOutcome.ErrorType;
            string? message = nodeWorkerOutcome.Message;

            // The server takes a complete only with a JSON result of at most 1 MiB; anything else would be refused forever.
            if (nodeOutboxKind == NodeOutboxKind.Complete && (resultJson is null || Encoding.UTF8.GetByteCount(resultJson) > DiGi.Node.Constants.Limit.ResultJsonBytes))
            {
                nodeOutboxKind = NodeOutboxKind.Fail;
                nodeJobReason = resultJson is null ? NodeJobReason.Crash : NodeJobReason.OutputLimitExceeded;
                errorType = resultJson is null ? "NoResult" : "ResultTooLarge";
                message = resultJson is null ? "The job ended without a result." : "The result is over 1 MiB.";
                resultJson = null;
            }

            return new NodeOutboxEntry(jobId, claimId, nodeOutboxKind, nodeJobReason, nodeOutboxKind == NodeOutboxKind.Complete ? resultJson : null, Query.TruncatedUtf8(errorType, 256), Query.TruncatedUtf8(message, DiGi.Node.Constants.Limit.ErrorMessageBytes), nodeWorkerOutcome.Measures, createdAt, nodeOutboxKind == NodeOutboxKind.Complete ? nodeWorkerOutcome.Outputs : null);
        }
    }
}
