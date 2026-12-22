using DiGi.Node.Classes;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the one line that tells what the machine gives to the node, in the form "DiGi Node may use up to 24 of 32 threads, 38 GB of memory and 50 GB of disk."
        /// </summary>
        /// <param name="nodeBudget">The budget of the machine, or null.</param>
        /// <param name="nodeSpecification">The specification of the machine, or null.</param>
        /// <returns>The sentence, or null when the budget, its Threads, its MemoryMiB, its DiskGiB or the logical processor count is null.</returns>
        public static string? BudgetText(NodeBudget? nodeBudget, NodeSpecification? nodeSpecification)
        {
            if (nodeBudget is null)
            {
                return null;
            }

            int? threads = nodeBudget.Threads;
            int? memoryMiB = nodeBudget.MemoryMiB;
            int? diskGiB = nodeBudget.DiskGiB;
            CpuSpecification? cpuSpecification = nodeSpecification?.Cpu;
            int? logicalProcessors = cpuSpecification?.LogicalProcessors;

            if (threads is null || memoryMiB is null || diskGiB is null || logicalProcessors is null)
            {
                return null;
            }

            int memoryGiB = memoryMiB.Value / 1024;

            return string.Format(CultureInfo.InvariantCulture, "DiGi Node may use up to {0} of {1} threads, {2} GB of memory and {3} GB of disk.", threads.Value, logicalProcessors.Value, memoryGiB, diskGiB.Value);
        }
    }
}