using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The content of identity.json of a tray application; it holds no secret.
    /// </summary>
    public class NodeIdentity : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(KeyName))]
        private readonly string? keyName;

        [JsonInclude, JsonPropertyName(nameof(KeyKind))]
        private readonly NodeKeyKind keyKind;

        [JsonInclude, JsonPropertyName(nameof(PendingKeyName))]
        private readonly string? pendingKeyName;

        [JsonInclude, JsonPropertyName(nameof(KeyCreatedAt))]
        private readonly DateTimeOffset? keyCreatedAt;

        [JsonInclude, JsonPropertyName(nameof(PairingKeyName))]
        private readonly string? pairingKeyName;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdentity"/> class.
        /// </summary>
        /// <param name="nodeId">The id the server gave this machine, or null until pairing is approved.</param>
        /// <param name="keyName">The name of the node key in the Windows key storage, or null when no key exists yet.</param>
        /// <param name="keyKind">Where the node key is kept.</param>
        /// <param name="pendingKeyName">The name of the new key while a key rotation is not yet confirmed, or null when no rotation is running.</param>
        /// <param name="keyCreatedAt">When the current node key was created, used to rotate it in time, or null when unknown.</param>
        /// <param name="pairingKeyName">The name of the key of a pairing that is not yet approved, while the identity of the earlier pairing is kept, or null.</param>
        public NodeIdentity(Guid? nodeId, string? keyName, NodeKeyKind keyKind, string? pendingKeyName, DateTimeOffset? keyCreatedAt, string? pairingKeyName = null)
            : base()
        {
            this.nodeId = nodeId;
            this.keyName = keyName;
            this.keyKind = keyKind;
            this.pendingKeyName = pendingKeyName;
            this.keyCreatedAt = keyCreatedAt;
            this.pairingKeyName = pairingKeyName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdentity"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeIdentity">The instance to copy, or null for an empty instance.</param>
        public NodeIdentity(NodeIdentity? nodeIdentity)
            : base(nodeIdentity)
        {
            if (nodeIdentity is not null)
            {
                nodeId = nodeIdentity.nodeId;
                keyName = nodeIdentity.keyName;
                keyKind = nodeIdentity.keyKind;
                pendingKeyName = nodeIdentity.pendingKeyName;
                keyCreatedAt = nodeIdentity.keyCreatedAt;
                pairingKeyName = nodeIdentity.pairingKeyName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeIdentity"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeIdentity(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id the server gave this machine, or null until pairing is approved.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the name of the node key in the Windows key storage, or null when no key exists yet.
        /// </summary>
        [JsonIgnore]
        public string? KeyName => keyName;

        /// <summary>
        /// Gets where the node key is kept.
        /// </summary>
        [JsonIgnore]
        public NodeKeyKind KeyKind => keyKind;

        /// <summary>
        /// Gets the name of the new key while a key rotation is not yet confirmed, or null when no rotation is running.
        /// </summary>
        [JsonIgnore]
        public string? PendingKeyName => pendingKeyName;

        /// <summary>
        /// Gets when the current node key was created, used to rotate it in time, or null when unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? KeyCreatedAt => keyCreatedAt;

        /// <summary>
        /// Gets the name of the key of a pairing that is not yet approved, while the identity of the earlier pairing is kept, or null.
        /// </summary>
        [JsonIgnore]
        public string? PairingKeyName => pairingKeyName;
    }
}