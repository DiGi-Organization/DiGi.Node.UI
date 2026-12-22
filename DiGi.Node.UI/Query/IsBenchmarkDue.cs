using DiGi.Node.Classes;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Constants;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets whether the speed of the computer has to be measured (D60): never measured, another processor, memory or processor share, a new benchmark version, or a score 30 days old. A new version of DiGi Node alone is no reason.
        /// </summary>
        /// <param name="nodeBenchmarkState">The last measurement, or null when there is none.</param>
        /// <param name="nodeSpecification">The computer as it is now, or null when unknown, which answers no.</param>
        /// <param name="maxCpuPercent">The processor share jobs may use now.</param>
        /// <param name="version">The version of the benchmark this tray has.</param>
        /// <param name="now">The current time.</param>
        /// <returns>True when a measurement is due.</returns>
        public static bool IsBenchmarkDue(NodeBenchmarkState? nodeBenchmarkState, NodeSpecification? nodeSpecification, int maxCpuPercent, int version, DateTimeOffset now)
        {
            if (nodeSpecification?.Cpu is not CpuSpecification cpuSpecification)
            {
                return false;
            }

            if (nodeBenchmarkState?.BenchmarkSpecification is not BenchmarkSpecification { MeasuredAt: DateTimeOffset measuredAt } benchmarkSpecification)
            {
                return true;
            }

            // A time in the future comes from a clock that was wrong: without this rule it would hold the next measurement back until then.
            return benchmarkSpecification.Version != version
                || nodeBenchmarkState.MaxCpuPercent != maxCpuPercent
                || nodeBenchmarkState.LogicalProcessors != cpuSpecification.LogicalProcessors
                || nodeBenchmarkState.MemoryMiB != nodeSpecification.MemoryMiB
                || !string.Equals(nodeBenchmarkState.CpuModel, cpuSpecification.Model, StringComparison.Ordinal)
                || now - measuredAt >= Timing.BenchmarkAge
                || measuredAt - now > TimeSpan.FromDays(1);
        }
    }
}
