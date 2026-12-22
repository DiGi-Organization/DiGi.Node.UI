using DiGi.Core.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The last benchmark of this computer and what it was measured on.
    /// </summary>
    public class NodeBenchmarkState : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(BenchmarkSpecification))]
        private readonly BenchmarkSpecification? benchmarkSpecification;

        [JsonInclude, JsonPropertyName(nameof(CpuModel))]
        private readonly string? cpuModel;

        [JsonInclude, JsonPropertyName(nameof(LogicalProcessors))]
        private readonly int? logicalProcessors;

        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int? memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(MaxCpuPercent))]
        private readonly int maxCpuPercent;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBenchmarkState"/> class.
        /// </summary>
        /// <param name="benchmarkSpecification">The scores.</param>
        /// <param name="cpuModel">The model of the processor.</param>
        /// <param name="logicalProcessors">The number of logical processors.</param>
        /// <param name="memoryMiB">The physical memory in MiB.</param>
        /// <param name="maxCpuPercent">The processor share jobs could use.</param>
        public NodeBenchmarkState(BenchmarkSpecification? benchmarkSpecification, string? cpuModel, int? logicalProcessors, int? memoryMiB, int maxCpuPercent)
            : base()
        {
            this.benchmarkSpecification = Core.Query.Clone(benchmarkSpecification);
            this.cpuModel = cpuModel;
            this.logicalProcessors = logicalProcessors;
            this.memoryMiB = memoryMiB;
            this.maxCpuPercent = maxCpuPercent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBenchmarkState"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeBenchmarkState">The instance to copy, or null for an empty instance.</param>
        public NodeBenchmarkState(NodeBenchmarkState? nodeBenchmarkState)
            : base(nodeBenchmarkState)
        {
            if (nodeBenchmarkState is not null)
            {
                benchmarkSpecification = Core.Query.Clone(nodeBenchmarkState.benchmarkSpecification);
                cpuModel = nodeBenchmarkState.cpuModel;
                logicalProcessors = nodeBenchmarkState.logicalProcessors;
                memoryMiB = nodeBenchmarkState.memoryMiB;
                maxCpuPercent = nodeBenchmarkState.maxCpuPercent;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeBenchmarkState"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeBenchmarkState(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the scores.
        /// </summary>
        [JsonIgnore]
        public BenchmarkSpecification? BenchmarkSpecification => Core.Query.Clone(benchmarkSpecification);

        /// <summary>
        /// Gets the model of the processor.
        /// </summary>
        [JsonIgnore]
        public string? CpuModel => cpuModel;

        /// <summary>
        /// Gets the number of logical processors.
        /// </summary>
        [JsonIgnore]
        public int? LogicalProcessors => logicalProcessors;

        /// <summary>
        /// Gets the physical memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets the processor share jobs could use.
        /// </summary>
        [JsonIgnore]
        public int MaxCpuPercent => maxCpuPercent;
    }
}
