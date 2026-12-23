using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// How far the upload of one waiting output has come.
    /// </summary>
    public class NodeOutboxTransfer : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(UploadId))]
        private readonly Guid uploadId;

        [JsonInclude, JsonPropertyName(nameof(PartCount))]
        private readonly int partCount;

        [JsonInclude, JsonPropertyName(nameof(IsCommitted))]
        private readonly bool isCommitted;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxTransfer"/> class.
        /// </summary>
        /// <param name="uploadId">The upload on the server, or an empty id when none was started.</param>
        /// <param name="partCount">The number of parts the server has, counted from the first.</param>
        /// <param name="isCommitted">Whether the server took the whole output.</param>
        public NodeOutboxTransfer(Guid uploadId, int partCount, bool isCommitted)
            : base()
        {
            this.uploadId = uploadId;
            this.partCount = partCount;
            this.isCommitted = isCommitted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxTransfer"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOutboxTransfer">The instance to copy, or null for an empty instance.</param>
        public NodeOutboxTransfer(NodeOutboxTransfer? nodeOutboxTransfer)
            : base(nodeOutboxTransfer)
        {
            if (nodeOutboxTransfer is not null)
            {
                uploadId = nodeOutboxTransfer.uploadId;
                partCount = nodeOutboxTransfer.partCount;
                isCommitted = nodeOutboxTransfer.isCommitted;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxTransfer"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOutboxTransfer(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the upload on the server, or an empty id when none was started.
        /// </summary>
        [JsonIgnore]
        public Guid UploadId => uploadId;

        /// <summary>
        /// Gets the number of parts the server has, counted from the first.
        /// </summary>
        [JsonIgnore]
        public int PartCount => partCount;

        /// <summary>
        /// Gets whether the server took the whole output.
        /// </summary>
        [JsonIgnore]
        public bool IsCommitted => isCommitted;
    }
}
