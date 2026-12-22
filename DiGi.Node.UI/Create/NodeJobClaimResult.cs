using DiGi.Node.Classes;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a claim from an earlier one and the answer of a <c>resume</c>: the new claim id, checkpoint, attempt and job token. Without an answer it is the claim without its job token, the form that may be written to disk.
        /// </summary>
        /// <param name="nodeJobClaimResult">The earlier claim, or null.</param>
        /// <param name="nodeJobResumeResult">The answer of the resume, or null.</param>
        /// <returns>The claim, or null without an earlier one.</returns>
        public static NodeJobClaimResult? NodeJobClaimResult(NodeJobClaimResult? nodeJobClaimResult, NodeJobResumeResult? nodeJobResumeResult)
        {
            if (nodeJobClaimResult is null)
            {
                return null;
            }

            return new NodeJobClaimResult(
                nodeJobClaimResult.JobId,
                nodeJobResumeResult?.ClaimId ?? nodeJobClaimResult.ClaimId,
                nodeJobResumeResult?.LeaseSeconds ?? nodeJobClaimResult.LeaseSeconds,
                nodeJobClaimResult.ResumeWindowSeconds,
                nodeJobClaimResult.ResumeLimitSeconds,
                nodeJobClaimResult.JobOwner,
                nodeJobResumeResult is null ? nodeJobClaimResult.CheckpointJson : nodeJobResumeResult.CheckpointJson,
                nodeJobResumeResult?.CheckpointSeq ?? nodeJobClaimResult.CheckpointSeq,
                nodeJobResumeResult?.Attempt ?? nodeJobClaimResult.Attempt,
                nodeJobClaimResult.Package,
                nodeJobClaimResult.InputJson,
                nodeJobClaimResult.Capabilities,
                nodeJobResumeResult?.JobToken,
                nodeJobResumeResult?.JobTokenExpiresAt,
                nodeJobClaimResult.Execution,
                nodeJobClaimResult.Limits,
                nodeJobClaimResult.Reservation);
        }
    }
}
