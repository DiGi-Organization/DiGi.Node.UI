using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// One output of a finished step that waits in the outbox for its upload. Its parts lie beside the entry, at <see cref="Query.OutputPartPath(string, int, int)"/>.
    /// </summary>
    public class NodeOutboxOutput : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Kind))]
        private readonly NodeArtifactKind kind;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(MediaType))]
        private readonly string? mediaType;

        [JsonInclude, JsonPropertyName(nameof(FileName))]
        private readonly string? fileName;

        [JsonInclude, JsonPropertyName(nameof(PartCount))]
        private readonly int partCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxOutput"/> class.
        /// </summary>
        /// <param name="name">The name of the output in the manifest.</param>
        /// <param name="nodeArtifactKind">Whether the output holds objects or is a file.</param>
        /// <param name="sha256">The id of the content.</param>
        /// <param name="mediaType">The media type of a file, or null for objects.</param>
        /// <param name="fileName">The name the package gave the file, or null for objects.</param>
        /// <param name="partCount">The number of parts it was packed into.</param>
        public NodeOutboxOutput(string? name, NodeArtifactKind nodeArtifactKind, string? sha256, string? mediaType, string? fileName, int partCount)
            : base()
        {
            this.name = name;
            kind = nodeArtifactKind;
            this.sha256 = sha256;
            this.mediaType = mediaType;
            this.fileName = fileName;
            this.partCount = partCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxOutput"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeOutboxOutput">The instance to copy, or null for an empty instance.</param>
        public NodeOutboxOutput(NodeOutboxOutput? nodeOutboxOutput)
            : base(nodeOutboxOutput)
        {
            if (nodeOutboxOutput is not null)
            {
                name = nodeOutboxOutput.name;
                kind = nodeOutboxOutput.kind;
                sha256 = nodeOutboxOutput.sha256;
                mediaType = nodeOutboxOutput.mediaType;
                fileName = nodeOutboxOutput.fileName;
                partCount = nodeOutboxOutput.partCount;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxOutput"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeOutboxOutput(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the output in the manifest.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets whether the output holds objects or is a file.
        /// </summary>
        [JsonIgnore]
        public NodeArtifactKind Kind => kind;

        /// <summary>
        /// Gets the id of the content.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the media type of a file, or null for objects.
        /// </summary>
        [JsonIgnore]
        public string? MediaType => mediaType;

        /// <summary>
        /// Gets the name the package gave the file, or null for objects.
        /// </summary>
        [JsonIgnore]
        public string? FileName => fileName;

        /// <summary>
        /// Gets the number of parts it was packed into.
        /// </summary>
        [JsonIgnore]
        public int PartCount => partCount;
    }
}
