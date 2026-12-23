using DiGi.Core.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.UI.Enums;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// How a job ended on this computer.
    /// </summary>
    public class NodeWorkerOutcome : SerializableObject, INodeSerializableObject
    {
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

        [JsonInclude, JsonPropertyName(nameof(Outputs))]
        private readonly List<NodeOutboxOutput>? outputs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerOutcome"/> class.
        /// </summary>
        /// <param name="kind">Where the outcome of the job was handed to.</param>
        /// <param name="reason">Why the job ended the way it did.</param>
        /// <param name="resultJson">The serialized result of the job, or null when the job produced none.</param>
        /// <param name="errorType">The type of the error that ended the job, or null when the job did not fail.</param>
        /// <param name="message">The message that describes the outcome, or null when none was recorded.</param>
        /// <param name="measures">The measures of the job, or null when none were recorded.</param>
        /// <param name="nodeOutboxOutputs">The outputs of a finished step in the order of their files, or null when there are none.</param>
        public NodeWorkerOutcome(NodeOutboxKind kind, NodeJobReason reason, string? resultJson, string? errorType, string? message, NodeJobMeasures? measures, IEnumerable<NodeOutboxOutput>? nodeOutboxOutputs = null)
            : base()
        {
            this.kind = kind;
            this.reason = reason;
            this.resultJson = resultJson;
            this.errorType = errorType;
            this.message = message;
            this.measures = Core.Query.Clone(measures);
            outputs = Core.Query.CloneAndFilterNulls(nodeOutboxOutputs);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerOutcome"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkerOutcome">The instance to copy, or null for an empty instance.</param>
        public NodeWorkerOutcome(NodeWorkerOutcome? nodeWorkerOutcome)
            : base(nodeWorkerOutcome)
        {
            if (nodeWorkerOutcome is not null)
            {
                kind = nodeWorkerOutcome.kind;
                reason = nodeWorkerOutcome.reason;
                resultJson = nodeWorkerOutcome.resultJson;
                errorType = nodeWorkerOutcome.errorType;
                message = nodeWorkerOutcome.message;
                measures = Core.Query.Clone(nodeWorkerOutcome.measures);
                outputs = Core.Query.CloneAndFilterNulls(nodeWorkerOutcome.outputs);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerOutcome"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkerOutcome(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets where the outcome of the job was handed to.
        /// </summary>
        [JsonIgnore]
        public NodeOutboxKind Kind => kind;

        /// <summary>
        /// Gets why the job ended the way it did.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the serialized result of the job, or null when the job produced none.
        /// </summary>
        [JsonIgnore]
        public string? ResultJson => resultJson;

        /// <summary>
        /// Gets the type of the error that ended the job, or null when the job did not fail.
        /// </summary>
        [JsonIgnore]
        public string? ErrorType => errorType;

        /// <summary>
        /// Gets the message that describes the outcome, or null when none was recorded.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets the measures of the job, or null when none were recorded.
        /// </summary>
        [JsonIgnore]
        public NodeJobMeasures? Measures => Core.Query.Clone(measures);

        /// <summary>
        /// Gets the outputs of a finished step in the order of their files, or null when there are none.
        /// </summary>
        [JsonIgnore]
        public List<NodeOutboxOutput>? Outputs => Core.Query.CloneAndFilterNulls(outputs);
    }
}
