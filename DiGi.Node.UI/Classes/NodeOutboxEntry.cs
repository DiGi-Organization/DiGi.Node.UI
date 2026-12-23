using DiGi.Core.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The final transition of one job that the server has not confirmed yet; it waits in the outbox of the node.
    /// </summary>
    public class NodeOutboxEntry : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(ClaimId))]
        private readonly Guid claimId;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeOutboxKind kind;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(ResultJson))]
        private readonly string? resultJson;

        [JsonInclude, JsonPropertyName(nameof(ErrorType))]
        private readonly string? errorType;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(Measures))]
        private readonly NodeJobMeasures? measures;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        [JsonInclude, JsonPropertyName(nameof(Outputs))]
        private readonly List<NodeOutboxOutput>? outputs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxEntry"/> class.
        /// </summary>
        /// <param name="jobId">The id of the job this transition belongs to.</param>
        /// <param name="claimId">The id of the claim that owns this transition.</param>
        /// <param name="kind">What kind of outbox entry this is.</param>
        /// <param name="reason">Why the job reached this transition.</param>
        /// <param name="resultJson">The result of the job as JSON, or null when the job carries no result.</param>
        /// <param name="errorType">The type of the error that stopped the job, or null when no error occurred.</param>
        /// <param name="message">The message that describes the transition, or null when nothing is reported.</param>
        /// <param name="measures">The measures of the job, or null when the job carries no measures.</param>
        /// <param name="createdAt">When this entry was written to the outbox.</param>
        /// <param name="nodeOutboxOutputs">The outputs of a finished step in the order of their files, or null when there are none.</param>
        public NodeOutboxEntry(
            Guid jobId,
            Guid claimId,
            NodeOutboxKind kind,
            NodeJobReason reason,
            string? resultJson,
            string? errorType,
            string? message,
            NodeJobMeasures? measures,
            DateTimeOffset createdAt,
            IEnumerable<NodeOutboxOutput>? nodeOutboxOutputs = null)
            : base()
        {
            this.jobId = jobId;
            this.claimId = claimId;
            this.kind = kind;
            this.reason = reason;
            this.resultJson = resultJson;
            this.errorType = errorType;
            this.message = message;
            this.measures = DiGi.Core.Query.Clone(measures);
            this.createdAt = createdAt;
            outputs = DiGi.Core.Query.CloneAndFilterNulls(nodeOutboxOutputs);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxEntry"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOutboxEntry">The instance to copy, or null for an empty instance.</param>
        public NodeOutboxEntry(NodeOutboxEntry? nodeOutboxEntry)
            : base(nodeOutboxEntry)
        {
            if (nodeOutboxEntry is not null)
            {
                jobId = nodeOutboxEntry.jobId;
                claimId = nodeOutboxEntry.claimId;
                kind = nodeOutboxEntry.kind;
                reason = nodeOutboxEntry.reason;
                resultJson = nodeOutboxEntry.resultJson;
                errorType = nodeOutboxEntry.errorType;
                message = nodeOutboxEntry.message;
                measures = DiGi.Core.Query.Clone(nodeOutboxEntry.measures);
                createdAt = nodeOutboxEntry.createdAt;
                outputs = DiGi.Core.Query.CloneAndFilterNulls(nodeOutboxEntry.outputs);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxEntry"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOutboxEntry(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the job this transition belongs to.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the id of the claim that owns this transition.
        /// </summary>
        [JsonIgnore]
        public Guid ClaimId => claimId;

        /// <summary>
        /// Gets what kind of outbox entry this is.
        /// </summary>
        [JsonIgnore]
        public NodeOutboxKind Kind => kind;

        /// <summary>
        /// Gets why the job reached this transition.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the result of the job as JSON, or null when the job carries no result.
        /// </summary>
        [JsonIgnore]
        public string? ResultJson => resultJson;

        /// <summary>
        /// Gets the type of the error that stopped the job, or null when no error occurred.
        /// </summary>
        [JsonIgnore]
        public string? ErrorType => errorType;

        /// <summary>
        /// Gets the message that describes the transition, or null when nothing is reported.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets the measures of the job, or null when the job carries no measures.
        /// </summary>
        [JsonIgnore]
        public NodeJobMeasures? Measures => DiGi.Core.Query.Clone(measures);

        /// <summary>
        /// Gets when this entry was written to the outbox.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;

        /// <summary>
        /// Gets the outputs of a finished step in the order of their files, or null when there are none.
        /// </summary>
        [JsonIgnore]
        public List<NodeOutboxOutput>? Outputs => DiGi.Core.Query.CloneAndFilterNulls(outputs);
    }
}
