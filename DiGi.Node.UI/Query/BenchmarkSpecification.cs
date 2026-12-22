using DiGi.Node.Classes;
using DiGi.Node.UI.Classes;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the score the computer reports. A score of another processor is not its own; an old one, or one with another processor share, stays until the next measurement.
        /// </summary>
        /// <param name="nodeBenchmarkState">The last measurement, or null.</param>
        /// <param name="nodeSpecification">The computer as it is now, or null.</param>
        /// <returns>The score, or null.</returns>
        public static BenchmarkSpecification? BenchmarkSpecification(NodeBenchmarkState? nodeBenchmarkState, NodeSpecification? nodeSpecification)
        {
            if (nodeBenchmarkState is null || nodeSpecification?.Cpu is not CpuSpecification cpuSpecification)
            {
                return null;
            }

            return nodeBenchmarkState.LogicalProcessors == cpuSpecification.LogicalProcessors && string.Equals(nodeBenchmarkState.CpuModel, cpuSpecification.Model, StringComparison.Ordinal) ? nodeBenchmarkState.BenchmarkSpecification : null;
        }
    }
}
