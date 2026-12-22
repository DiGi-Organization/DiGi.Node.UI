using DiGi.Node.UI.Classes;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the value of one setting as the settings window shows it: a whole number, "True" or "False", or the display name.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings, or null.</param>
        /// <param name="key">The name of the property of <see cref="NodeSettingOptions"/>.</param>
        /// <returns>The text, or null when there are no settings, the key is unknown or the display name is not set.</returns>
        public static string? NodeSettingValue(NodeSettingOptions? nodeSettingOptions, string? key)
        {
            if (nodeSettingOptions is null)
            {
                return null;
            }

            return key switch
            {
                nameof(NodeSettingOptions.DisplayName) => nodeSettingOptions.DisplayName,
                nameof(NodeSettingOptions.StartWithWindows) => nodeSettingOptions.StartWithWindows.ToString(),
                nameof(NodeSettingOptions.MaxCpuPercent) => nodeSettingOptions.MaxCpuPercent.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.MaxMemoryPercent) => nodeSettingOptions.MaxMemoryPercent.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.MinFreeMemoryGiB) => nodeSettingOptions.MinFreeMemoryGiB.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.MaxDataDiskGiB) => nodeSettingOptions.MaxDataDiskGiB.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.MinFreeDiskGiB) => nodeSettingOptions.MinFreeDiskGiB.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.PackageCacheGiB) => nodeSettingOptions.PackageCacheGiB.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.ArtifactCacheGiB) => nodeSettingOptions.ArtifactCacheGiB.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.MaxConcurrentJobs) => nodeSettingOptions.MaxConcurrentJobs.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.OnlyWhenIdle) => nodeSettingOptions.OnlyWhenIdle.ToString(),
                nameof(NodeSettingOptions.IdleMinutes) => nodeSettingOptions.IdleMinutes.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.InUseCpuPercent) => nodeSettingOptions.InUseCpuPercent.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.Paused) => nodeSettingOptions.Paused.ToString(),
                nameof(NodeSettingOptions.AutoApproveOwnScripts) => nodeSettingOptions.AutoApproveOwnScripts.ToString(),
                nameof(NodeSettingOptions.AcceptSharedJobs) => nodeSettingOptions.AcceptSharedJobs.ToString(),
                nameof(NodeSettingOptions.OwnerJobsFirst) => nodeSettingOptions.OwnerJobsFirst.ToString(),
                nameof(NodeSettingOptions.RunOnBattery) => nodeSettingOptions.RunOnBattery.ToString(),
                nameof(NodeSettingOptions.StopOnBatteryPercent) => nodeSettingOptions.StopOnBatteryPercent.ToString(CultureInfo.CurrentCulture),
                nameof(NodeSettingOptions.KeepAwakeWhileRunning) => nodeSettingOptions.KeepAwakeWhileRunning.ToString(),
                nameof(NodeSettingOptions.UpdateWhenIdle) => nodeSettingOptions.UpdateWhenIdle.ToString(),
                nameof(NodeSettingOptions.QuietWhileWorking) => nodeSettingOptions.QuietWhileWorking.ToString(),
                nameof(NodeSettingOptions.LogDays) => nodeSettingOptions.LogDays.ToString(CultureInfo.CurrentCulture),
                _ => null
            };
        }
    }
}
