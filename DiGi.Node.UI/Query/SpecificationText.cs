using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the one line that describes the computer: processor, cores and threads, memory, graphics and measured speed, such as "AMD Ryzen 9 7950X · 16C/32T · 64 GB · NVIDIA GeForce RTX 5090 32 GB · speed 31,200". What is unknown is left out.
        /// </summary>
        /// <param name="nodeSpecification">The specification, or null.</param>
        /// <returns>The line, or null when nothing is known.</returns>
        public static string? SpecificationText(NodeSpecification? nodeSpecification)
        {
            if (nodeSpecification is null)
            {
                return null;
            }

            List<string> parts = [];

            CpuSpecification? cpuSpecification = nodeSpecification.Cpu;
            if (!string.IsNullOrWhiteSpace(cpuSpecification?.Model))
            {
                parts.Add(cpuSpecification.Model.Trim());
            }

            if (cpuSpecification?.PhysicalCores is int physicalCores && cpuSpecification.LogicalProcessors is int logicalProcessors)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "{0}C/{1}T", physicalCores, logicalProcessors));
            }
            else if (cpuSpecification?.LogicalProcessors is int threads)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "{0} threads", threads));
            }

            if (nodeSpecification.MemoryMiB is int memoryMiB)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "{0} GB", (int)Math.Round(memoryMiB / 1024.0)));
            }

            foreach (GpuSpecification gpuSpecification in nodeSpecification.Gpus ?? [])
            {
                if (string.IsNullOrWhiteSpace(gpuSpecification.Name))
                {
                    continue;
                }

                string gpu = gpuSpecification.Name.Trim();
                if (gpuSpecification.DedicatedMemoryMiB is int dedicatedMemoryMiB && dedicatedMemoryMiB >= 1024)
                {
                    gpu += string.Format(CultureInfo.InvariantCulture, " {0} GB", (int)Math.Round(dedicatedMemoryMiB / 1024.0));
                }

                parts.Add(gpu);
            }

            if (nodeSpecification.Benchmark?.MultiThread is int multiThread)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "speed {0:N0}", multiThread));
            }

            return parts.Count == 0 ? null : string.Join(" \u00b7 ", parts);
        }
    }
}
