using DiGi.Core.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The content of events.json: the events about this machine the tray has read, and how far it has read. It holds no secret.
    /// </summary>
    public class NodeEventData : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid nodeId;

        [JsonInclude, JsonPropertyName(nameof(Cursor))]
        private readonly long? cursor;

        [JsonInclude, JsonPropertyName(nameof(HistorySerial))]
        private readonly long historySerial;

        [JsonInclude, JsonPropertyName(nameof(NodeEvents))]
        private readonly List<NodeEvent>? nodeEvents;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventData"/> class.
        /// </summary>
        /// <param name="nodeId">The machine the events are about.</param>
        /// <param name="cursor">The serial to ask for the events after, or null before the first successful read.</param>
        /// <param name="historySerial">The newest serial at the time of the first read: events up to it are history and are never told again.</param>
        /// <param name="nodeEvents">The events.</param>
        public NodeEventData(Guid nodeId, long? cursor, long historySerial, IEnumerable<NodeEvent>? nodeEvents)
            : base()
        {
            this.nodeId = nodeId;
            this.cursor = cursor;
            this.historySerial = historySerial;
            this.nodeEvents = Core.Query.CloneAndFilterNulls(nodeEvents);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventData"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEventData">The instance to copy, or null for an empty instance.</param>
        public NodeEventData(NodeEventData? nodeEventData)
            : base(nodeEventData)
        {
            if (nodeEventData is not null)
            {
                nodeId = nodeEventData.nodeId;
                cursor = nodeEventData.cursor;
                historySerial = nodeEventData.historySerial;
                nodeEvents = Core.Query.CloneAndFilterNulls(nodeEventData.nodeEvents);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventData"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEventData(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the serial to ask for the events after, or null before the first successful read.
        /// </summary>
        [JsonIgnore]
        public long? Cursor => cursor;

        /// <summary>
        /// Gets the newest serial at the time of the first read: events up to it are history and are never told again.
        /// </summary>
        [JsonIgnore]
        public long HistorySerial => historySerial;

        /// <summary>
        /// Gets the events.
        /// </summary>
        [JsonIgnore]
        public List<NodeEvent>? NodeEvents => Core.Query.CloneAndFilterNulls(nodeEvents);

        /// <summary>
        /// Gets the machine the events are about.
        /// </summary>
        [JsonIgnore]
        public Guid NodeId => nodeId;
    }
}
