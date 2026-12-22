using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What a running job said since its last report.
    /// </summary>
    public class NodeWorkerReport : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Current))]
        private readonly long? current;

        [JsonInclude, JsonPropertyName(nameof(Total))]
        private readonly long? total;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(LogLines))]
        private readonly List<string>? logLines;

        [JsonInclude, JsonPropertyName(nameof(CheckpointJson))]
        private readonly string? checkpointJson;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerReport"/> class.
        /// </summary>
        /// <param name="current">How many items are done so far, or null when the worker does not count them.</param>
        /// <param name="total">How many items are expected in total, or null when the worker does not know the size.</param>
        /// <param name="message">The last message the worker reported, or null when it reported none.</param>
        /// <param name="logLines">The log lines reported since the last report, or null when there are none.</param>
        /// <param name="checkpointJson">The serialized checkpoint of the worker, or null when it has none.</param>
        public NodeWorkerReport(long? current, long? total, string? message, List<string>? logLines, string? checkpointJson)
            : base()
        {
            this.current = current;
            this.total = total;
            this.message = message;
            this.logLines = logLines is null ? null : new List<string>(logLines);
            this.checkpointJson = checkpointJson;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerReport"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkerReport">The instance to copy, or null for an empty instance.</param>
        public NodeWorkerReport(NodeWorkerReport? nodeWorkerReport)
            : base(nodeWorkerReport)
        {
            if (nodeWorkerReport is not null)
            {
                current = nodeWorkerReport.current;
                total = nodeWorkerReport.total;
                message = nodeWorkerReport.message;
                logLines = nodeWorkerReport.logLines is null ? null : new List<string>(nodeWorkerReport.logLines);
                checkpointJson = nodeWorkerReport.checkpointJson;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerReport"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkerReport(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets how many items are done so far, or null when the worker does not count them.
        /// </summary>
        [JsonIgnore]
        public long? Current => current;

        /// <summary>
        /// Gets how many items are expected in total, or null when the worker does not know the size.
        /// </summary>
        [JsonIgnore]
        public long? Total => total;

        /// <summary>
        /// Gets the last message the worker reported, or null when it reported none.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets the log lines reported since the last report, or null when there are none.
        /// </summary>
        [JsonIgnore]
        public List<string>? LogLines => logLines is null ? null : new List<string>(logLines);

        /// <summary>
        /// Gets the serialized checkpoint of the worker, or null when it has none.
        /// </summary>
        [JsonIgnore]
        public string? CheckpointJson => checkpointJson;
    }
}
