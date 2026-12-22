using DiGi.Node.Classes;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the name of a job: the short name of the type its package starts, because a claim carries no display name.
        /// </summary>
        /// <param name="nodeJobClaimResult">The claimed job, or null.</param>
        /// <returns>The name, <c>Job</c> when the claim names no entry point.</returns>
        public static string JobName(NodeJobClaimResult? nodeJobClaimResult)
        {
            string? type = nodeJobClaimResult?.Package?.EntryPoint?.Type?.TrimEnd('.');
            if (string.IsNullOrWhiteSpace(type))
            {
                return "Job";
            }

            return type[(type.LastIndexOf('.') + 1)..];
        }
    }
}
