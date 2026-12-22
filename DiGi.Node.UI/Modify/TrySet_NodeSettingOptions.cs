using DiGi.Node.UI.Classes;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Takes entered texts into the settings, by the name of the property. It only reads the texts: the ranges and the rules between values are checked by <see cref="Query.NodeSettingErrors(NodeSettingOptions)"/> when the settings are saved.
        /// <para>A number is a whole number in the culture of the user, a switch is "True" or "False", an empty display name returns to the Windows name. A key that is not a setting is an error.</para>
        /// </summary>
        /// <param name="nodeSettingOptions">The settings to change; the values that could be read are set even when others could not.</param>
        /// <param name="values">The texts by the name of the property; a setting that is not named keeps its value.</param>
        /// <param name="errors">The English sentences that say which texts could not be read; empty on success.</param>
        /// <returns>true when every text was read.</returns>
        public static bool TrySet(this NodeSettingOptions? nodeSettingOptions, IEnumerable<KeyValuePair<string, string?>>? values, out List<string> errors)
        {
            errors = [];

            if (nodeSettingOptions is null || values is null)
            {
                errors.Add("There are no settings to change.");
                return false;
            }

            foreach (KeyValuePair<string, string?> value in values)
            {
                string key = value.Key;
                string text = value.Value?.Trim() ?? string.Empty;

                bool isNumber = int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int number);
                bool isSwitch = bool.TryParse(text, out bool @switch);

                bool? read = key switch
                {
                    nameof(NodeSettingOptions.DisplayName) => true,
                    nameof(NodeSettingOptions.MaxCpuPercent) or nameof(NodeSettingOptions.MaxMemoryPercent) or nameof(NodeSettingOptions.MinFreeMemoryGiB) or nameof(NodeSettingOptions.MaxDataDiskGiB)
                        or nameof(NodeSettingOptions.MinFreeDiskGiB) or nameof(NodeSettingOptions.PackageCacheGiB) or nameof(NodeSettingOptions.ArtifactCacheGiB) or nameof(NodeSettingOptions.MaxConcurrentJobs)
                        or nameof(NodeSettingOptions.IdleMinutes) or nameof(NodeSettingOptions.InUseCpuPercent) or nameof(NodeSettingOptions.StopOnBatteryPercent) or nameof(NodeSettingOptions.LogDays) => isNumber,
                    nameof(NodeSettingOptions.StartWithWindows) or nameof(NodeSettingOptions.OnlyWhenIdle) or nameof(NodeSettingOptions.Paused) or nameof(NodeSettingOptions.AutoApproveOwnScripts)
                        or nameof(NodeSettingOptions.AcceptSharedJobs) or nameof(NodeSettingOptions.OwnerJobsFirst) or nameof(NodeSettingOptions.RunOnBattery) or nameof(NodeSettingOptions.KeepAwakeWhileRunning)
                        or nameof(NodeSettingOptions.UpdateWhenIdle) or nameof(NodeSettingOptions.QuietWhileWorking) => isSwitch,
                    _ => null
                };

                if (read != true)
                {
                    errors.Add(string.Format(CultureInfo.CurrentCulture, read is null ? "{0} is not a setting." : isNumberKey(key) ? "{0} '{1}' is not a whole number." : "{0} '{1}' is not on or off.", key, text));
                    continue;
                }

                switch (key)
                {
                    case nameof(NodeSettingOptions.DisplayName): nodeSettingOptions.DisplayName = Query.DisplayName(text); break;
                    case nameof(NodeSettingOptions.StartWithWindows): nodeSettingOptions.StartWithWindows = @switch; break;
                    case nameof(NodeSettingOptions.MaxCpuPercent): nodeSettingOptions.MaxCpuPercent = number; break;
                    case nameof(NodeSettingOptions.MaxMemoryPercent): nodeSettingOptions.MaxMemoryPercent = number; break;
                    case nameof(NodeSettingOptions.MinFreeMemoryGiB): nodeSettingOptions.MinFreeMemoryGiB = number; break;
                    case nameof(NodeSettingOptions.MaxDataDiskGiB): nodeSettingOptions.MaxDataDiskGiB = number; break;
                    case nameof(NodeSettingOptions.MinFreeDiskGiB): nodeSettingOptions.MinFreeDiskGiB = number; break;
                    case nameof(NodeSettingOptions.PackageCacheGiB): nodeSettingOptions.PackageCacheGiB = number; break;
                    case nameof(NodeSettingOptions.ArtifactCacheGiB): nodeSettingOptions.ArtifactCacheGiB = number; break;
                    case nameof(NodeSettingOptions.MaxConcurrentJobs): nodeSettingOptions.MaxConcurrentJobs = number; break;
                    case nameof(NodeSettingOptions.OnlyWhenIdle): nodeSettingOptions.OnlyWhenIdle = @switch; break;
                    case nameof(NodeSettingOptions.IdleMinutes): nodeSettingOptions.IdleMinutes = number; break;
                    case nameof(NodeSettingOptions.InUseCpuPercent): nodeSettingOptions.InUseCpuPercent = number; break;
                    case nameof(NodeSettingOptions.Paused): nodeSettingOptions.Paused = @switch; break;
                    case nameof(NodeSettingOptions.AutoApproveOwnScripts): nodeSettingOptions.AutoApproveOwnScripts = @switch; break;
                    case nameof(NodeSettingOptions.AcceptSharedJobs): nodeSettingOptions.AcceptSharedJobs = @switch; break;
                    case nameof(NodeSettingOptions.OwnerJobsFirst): nodeSettingOptions.OwnerJobsFirst = @switch; break;
                    case nameof(NodeSettingOptions.RunOnBattery): nodeSettingOptions.RunOnBattery = @switch; break;
                    case nameof(NodeSettingOptions.StopOnBatteryPercent): nodeSettingOptions.StopOnBatteryPercent = number; break;
                    case nameof(NodeSettingOptions.KeepAwakeWhileRunning): nodeSettingOptions.KeepAwakeWhileRunning = @switch; break;
                    case nameof(NodeSettingOptions.UpdateWhenIdle): nodeSettingOptions.UpdateWhenIdle = @switch; break;
                    case nameof(NodeSettingOptions.QuietWhileWorking): nodeSettingOptions.QuietWhileWorking = @switch; break;
                    case nameof(NodeSettingOptions.LogDays): nodeSettingOptions.LogDays = number; break;
                }
            }

            return errors.Count == 0;

            static bool isNumberKey(string key)
            {
                return DiGi.Node.Create.NodeSettingDefinitions().Exists(x => x.Key == key && x.Unit != "switch");
            }
        }
    }
}
