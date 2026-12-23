using DiGi.Core;
using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// How far the uploads of one waiting job have come. It lies beside the parts, so that a tray that starts again goes on where it was.
    /// </summary>
    public class NodeOutboxUpload : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeOutboxTransfers))]
        private readonly List<NodeOutboxTransfer>? nodeOutboxTransfers;

        [JsonInclude, JsonPropertyName(nameof(CommittedAt))]
        private readonly DateTimeOffset? committedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxUpload"/> class.
        /// </summary>
        /// <param name="nodeOutboxTransfers">The outputs, in the order of the outbox entry.</param>
        /// <param name="committedAt">When the server took the first output, or null.</param>
        public NodeOutboxUpload(IEnumerable<NodeOutboxTransfer>? nodeOutboxTransfers, DateTimeOffset? committedAt)
            : base()
        {
            this.nodeOutboxTransfers = nodeOutboxTransfers.CloneAndFilterNulls();
            this.committedAt = committedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxUpload"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOutboxUpload">The instance to copy, or null for an empty instance.</param>
        public NodeOutboxUpload(NodeOutboxUpload? nodeOutboxUpload)
            : base(nodeOutboxUpload)
        {
            if (nodeOutboxUpload is not null)
            {
                nodeOutboxTransfers = nodeOutboxUpload.nodeOutboxTransfers.CloneAndFilterNulls();
                committedAt = nodeOutboxUpload.committedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxUpload"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOutboxUpload(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the outputs, in the order of the outbox entry.
        /// </summary>
        [JsonIgnore]
        public List<NodeOutboxTransfer>? NodeOutboxTransfers => nodeOutboxTransfers.CloneAndFilterNulls();

        /// <summary>
        /// Gets when the server took the first output, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CommittedAt => committedAt;
    }
}
