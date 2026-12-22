using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The record of one job this computer holds, as kept in journal.json.
    /// </summary>
    public class NodeJournalEntry : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(PackageSha256))]
        private readonly string? packageSha256;

        [JsonInclude, JsonPropertyName(nameof(JobDirectory))]
        private readonly string? jobDirectory;

        [JsonInclude, JsonPropertyName(nameof(RenewedAt))]
        private readonly DateTimeOffset? renewedAt;

        [JsonInclude, JsonPropertyName(nameof(LeaseSeconds))]
        private readonly int leaseSeconds;

        [JsonInclude, JsonPropertyName(nameof(ResumeLimitSeconds))]
        private readonly int resumeLimitSeconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJournalEntry"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job this computer holds.</param>
        /// <param name="claimId">The id of the claim that holds the job.</param>
        /// <param name="packageSha256">The SHA-256 hash of the package of the job, or null when unknown.</param>
        /// <param name="jobDirectory">The directory of the job on this computer, or null when unknown.</param>
        /// <param name="renewedAt">When the lease was last renewed, or null when unknown.</param>
        /// <param name="leaseSeconds">The length of the lease in seconds.</param>
        /// <param name="resumeLimitSeconds">The time in seconds after which the job is no longer resumed.</param>
        public NodeJournalEntry(Guid jobId, Guid claimId, string? packageSha256, string? jobDirectory, DateTimeOffset? renewedAt, int leaseSeconds, int resumeLimitSeconds)
            : base()
        {
            this.jobId = jobId;
            this.claimId = claimId;
            this.packageSha256 = packageSha256;
            this.jobDirectory = jobDirectory;
            this.renewedAt = renewedAt;
            this.leaseSeconds = leaseSeconds;
            this.resumeLimitSeconds = resumeLimitSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJournalEntry"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJournalEntry">The instance to copy, or null for an empty instance.</param>
        public NodeJournalEntry(NodeJournalEntry? nodeJournalEntry)
            : base(nodeJournalEntry)
        {
            if (nodeJournalEntry is not null)
            {
                jobId = nodeJournalEntry.jobId;
                claimId = nodeJournalEntry.claimId;
                packageSha256 = nodeJournalEntry.packageSha256;
                jobDirectory = nodeJournalEntry.jobDirectory;
                renewedAt = nodeJournalEntry.renewedAt;
                leaseSeconds = nodeJournalEntry.leaseSeconds;
                resumeLimitSeconds = nodeJournalEntry.resumeLimitSeconds;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJournalEntry"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJournalEntry(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job this computer holds.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the id of the claim that holds the job.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets the SHA-256 hash of the package of the job, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public string? PackageSha256 => packageSha256;

        /// <summary>
        /// Gets the directory of the job on this computer, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public string? JobDirectory => jobDirectory;

        /// <summary>
        /// Gets when the lease was last renewed, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? RenewedAt => renewedAt;

        /// <summary>
        /// Gets the length of the lease in seconds.
        /// </summary>
        [JsonIgnore]
        public int LeaseSeconds => leaseSeconds;

        /// <summary>
        /// Gets the time in seconds after which the job is no longer resumed.
        /// </summary>
        [JsonIgnore]
        public int ResumeLimitSeconds => resumeLimitSeconds;
    }
}
