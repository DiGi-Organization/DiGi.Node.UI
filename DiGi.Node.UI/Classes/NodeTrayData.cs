using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The content of state.json: what the tray remembers between starts and the user does not set. It holds no secret.
    /// </summary>
    public class NodeTrayData : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(IsBudgetNoticeClosed))]
        private readonly bool isBudgetNoticeClosed;

        [JsonInclude, JsonPropertyName(nameof(ProblemReportAddress))]
        private readonly string? problemReportAddress;

        [JsonInclude, JsonPropertyName(nameof(TriedUpdateVersion))]
        private readonly string? triedUpdateVersion;

        [JsonInclude, JsonPropertyName(nameof(WaitingUpdateVersion))]
        private readonly string? waitingUpdateVersion;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayData"/> class.
        /// </summary>
        /// <param name="isBudgetNoticeClosed">Whether the user closed the notice that says what the machine gives.</param>
        /// <param name="problemReportAddress">Where problems are reported, as the server last said, or null.</param>
        /// <param name="waitingUpdateVersion">The version the user chose to install when the jobs end, or null.</param>
        /// <param name="triedUpdateVersion">The version whose installation was started last, or null.</param>
        public NodeTrayData(bool isBudgetNoticeClosed, string? problemReportAddress, string? waitingUpdateVersion = null, string? triedUpdateVersion = null)
            : base()
        {
            this.isBudgetNoticeClosed = isBudgetNoticeClosed;
            this.problemReportAddress = problemReportAddress;
            this.waitingUpdateVersion = waitingUpdateVersion;
            this.triedUpdateVersion = triedUpdateVersion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayData"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeTrayData">The instance to copy, or null for an empty instance.</param>
        public NodeTrayData(NodeTrayData? nodeTrayData)
            : base(nodeTrayData)
        {
            if (nodeTrayData is not null)
            {
                isBudgetNoticeClosed = nodeTrayData.isBudgetNoticeClosed;
                problemReportAddress = nodeTrayData.problemReportAddress;
                waitingUpdateVersion = nodeTrayData.waitingUpdateVersion;
                triedUpdateVersion = nodeTrayData.triedUpdateVersion;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayData"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeTrayData(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets a value indicating whether the user closed the notice that says what the machine gives.
        /// </summary>
        [JsonIgnore]
        public bool IsBudgetNoticeClosed => isBudgetNoticeClosed;

        /// <summary>
        /// Gets where problems are reported, as the server last said, or null.
        /// </summary>
        [JsonIgnore]
        public string? ProblemReportAddress => problemReportAddress;

        /// <summary>
        /// Gets the version whose installation was started last, or null. It is not started by itself again.
        /// </summary>
        [JsonIgnore]
        public string? TriedUpdateVersion => triedUpdateVersion;

        /// <summary>
        /// Gets the version the user chose to install when the jobs end, or null. Kept over a restart of the tray.
        /// </summary>
        [JsonIgnore]
        public string? WaitingUpdateVersion => waitingUpdateVersion;
    }
}
