using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Finds every broken rule of the given settings.
        /// <para>Each int setting must be inside the Minimum..Maximum (both inclusive) of the definition with the same Key from <see cref="DiGi.Node.Create.NodeSettingDefinitions()"/>, checked in this order: MaxCpuPercent, MaxMemoryPercent, MinFreeMemoryGiB, MaxDataDiskGiB, MinFreeDiskGiB, PackageCacheGiB, ArtifactCacheGiB, MaxConcurrentJobs, IdleMinutes, InUseCpuPercent, StopOnBatteryPercent, LogDays. Then PackageCacheGiB + ArtifactCacheGiB must not be above MaxDataDiskGiB, InUseCpuPercent must not be above MaxCpuPercent, and DisplayName must be null or hold 1 to 100 characters without control characters.</para>
        /// </summary>
        /// <param name="nodeSettingOptions">The settings to check, or null.</param>
        /// <returns>The English sentences of the broken rules, empty when the settings are valid, or null when <paramref name="nodeSettingOptions"/> is null.</returns>
        public static List<string>? NodeSettingErrors(Classes.NodeSettingOptions? nodeSettingOptions)
        {
            if (nodeSettingOptions is null)
            {
                return null;
            }

            List<string> strings = [];

            List<DiGi.Node.Classes.NodeSettingDefinition> nodeSettingDefinitions = DiGi.Node.Create.NodeSettingDefinitions();

            (string Name, int Value)[] nodeSettingInts =
            [
                (nameof(Classes.NodeSettingOptions.MaxCpuPercent), nodeSettingOptions.MaxCpuPercent),
                (nameof(Classes.NodeSettingOptions.MaxMemoryPercent), nodeSettingOptions.MaxMemoryPercent),
                (nameof(Classes.NodeSettingOptions.MinFreeMemoryGiB), nodeSettingOptions.MinFreeMemoryGiB),
                (nameof(Classes.NodeSettingOptions.MaxDataDiskGiB), nodeSettingOptions.MaxDataDiskGiB),
                (nameof(Classes.NodeSettingOptions.MinFreeDiskGiB), nodeSettingOptions.MinFreeDiskGiB),
                (nameof(Classes.NodeSettingOptions.PackageCacheGiB), nodeSettingOptions.PackageCacheGiB),
                (nameof(Classes.NodeSettingOptions.ArtifactCacheGiB), nodeSettingOptions.ArtifactCacheGiB),
                (nameof(Classes.NodeSettingOptions.MaxConcurrentJobs), nodeSettingOptions.MaxConcurrentJobs),
                (nameof(Classes.NodeSettingOptions.IdleMinutes), nodeSettingOptions.IdleMinutes),
                (nameof(Classes.NodeSettingOptions.InUseCpuPercent), nodeSettingOptions.InUseCpuPercent),
                (nameof(Classes.NodeSettingOptions.StopOnBatteryPercent), nodeSettingOptions.StopOnBatteryPercent),
                (nameof(Classes.NodeSettingOptions.LogDays), nodeSettingOptions.LogDays)
            ];

            foreach ((string name, int value) in nodeSettingInts)
            {
                DiGi.Node.Classes.NodeSettingDefinition? nodeSettingDefinition = nodeSettingDefinitions.FirstOrDefault(x => string.Equals(x.Key, name, StringComparison.Ordinal));
                if (nodeSettingDefinition is null)
                {
                    continue;
                }

                if (value < nodeSettingDefinition.Minimum || value > nodeSettingDefinition.Maximum)
                {
                    strings.Add(string.Format(CultureInfo.InvariantCulture, "{0} is {1}; it must be from {2} to {3}.", name, value, nodeSettingDefinition.Minimum, nodeSettingDefinition.Maximum));
                }
            }

            long cacheGiB = (long)nodeSettingOptions.PackageCacheGiB + (long)nodeSettingOptions.ArtifactCacheGiB;
            if (cacheGiB > nodeSettingOptions.MaxDataDiskGiB)
            {
                strings.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1} + {2} {3} is {4}; it must not be above {5} {6}.",
                    nameof(Classes.NodeSettingOptions.PackageCacheGiB), nodeSettingOptions.PackageCacheGiB,
                    nameof(Classes.NodeSettingOptions.ArtifactCacheGiB), nodeSettingOptions.ArtifactCacheGiB, cacheGiB,
                    nameof(Classes.NodeSettingOptions.MaxDataDiskGiB), nodeSettingOptions.MaxDataDiskGiB));
            }

            if (nodeSettingOptions.InUseCpuPercent > nodeSettingOptions.MaxCpuPercent)
            {
                strings.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1} must not be above {2} {3}.",
                    nameof(Classes.NodeSettingOptions.InUseCpuPercent), nodeSettingOptions.InUseCpuPercent,
                    nameof(Classes.NodeSettingOptions.MaxCpuPercent), nodeSettingOptions.MaxCpuPercent));
            }

            if (nodeSettingOptions.DisplayName is not null)
            {
                string displayName = nodeSettingOptions.DisplayName;
                if (displayName.Length < 1 || displayName.Length > 100 || displayName.Any(char.IsControl))
                {
                    strings.Add(string.Format(CultureInfo.InvariantCulture, "{0} must be null, or from 1 to 100 characters without control characters.", nameof(Classes.NodeSettingOptions.DisplayName)));
                }
            }

            return strings;
        }
    }
}