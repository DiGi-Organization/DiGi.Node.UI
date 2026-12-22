using DiGi.Node.Classes;
using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the share of the machine that jobs may use together: threads, memory, disk space and the highest number of jobs at once.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings that hold the shares and limits; null means nothing is given to jobs.</param>
        /// <param name="nodeSpecification">The machine the budget is taken from, or null when the machine is unknown.</param>
        /// <returns>The budget; every value the machine or the settings do not determine is null.</returns>
        public static NodeBudget NodeBudget(NodeSettingOptions? nodeSettingOptions, NodeSpecification? nodeSpecification)
        {
            int? threads = null;
            int? memoryMiB = null;
            int? diskGiB = null;

            if (nodeSpecification is not null)
            {
                CpuSpecification? cpuSpecification = nodeSpecification.Cpu;

                if (cpuSpecification is not null && cpuSpecification.LogicalProcessors is int logicalProcessors && nodeSettingOptions is not null)
                {
                    threads = logicalProcessors * nodeSettingOptions.MaxCpuPercent / 100;
                }

                if (nodeSpecification.MemoryMiB is int memory && nodeSettingOptions is not null)
                {
                    memoryMiB = (int)((long)memory * nodeSettingOptions.MaxMemoryPercent / 100);
                }

                if (nodeSpecification.FreeDiskGiB is int freeDiskGiB && nodeSettingOptions is not null)
                {
                    diskGiB = freeDiskGiB - nodeSettingOptions.MinFreeDiskGiB;

                    if (diskGiB > nodeSettingOptions.MaxDataDiskGiB)
                    {
                        diskGiB = nodeSettingOptions.MaxDataDiskGiB;
                    }

                    if (diskGiB < 0)
                    {
                        diskGiB = 0;
                    }
                }
            }

            int? maxConcurrentJobs = nodeSettingOptions?.MaxConcurrentJobs;

            return new NodeBudget(threads, memoryMiB, diskGiB, maxConcurrentJobs);
        }
    }
}