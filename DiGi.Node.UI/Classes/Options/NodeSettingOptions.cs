using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The settings of the tray application, written to settings.json. The defaults are the agreed ones.
    /// </summary>
    public class NodeSettingOptions : SerializableOptions, INodeSerializableObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingOptions"/> class with the default values.
        /// </summary>
        public NodeSettingOptions()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingOptions"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSettingOptions">The instance to copy, or null for the default values.</param>
        public NodeSettingOptions(NodeSettingOptions? nodeSettingOptions)
            : base(nodeSettingOptions)
        {
            if (nodeSettingOptions is not null)
            {
                DisplayName = nodeSettingOptions.DisplayName;
                StartWithWindows = nodeSettingOptions.StartWithWindows;
                MaxCpuPercent = nodeSettingOptions.MaxCpuPercent;
                MaxMemoryPercent = nodeSettingOptions.MaxMemoryPercent;
                MinFreeMemoryGiB = nodeSettingOptions.MinFreeMemoryGiB;
                MaxDataDiskGiB = nodeSettingOptions.MaxDataDiskGiB;
                MinFreeDiskGiB = nodeSettingOptions.MinFreeDiskGiB;
                PackageCacheGiB = nodeSettingOptions.PackageCacheGiB;
                ArtifactCacheGiB = nodeSettingOptions.ArtifactCacheGiB;
                MaxConcurrentJobs = nodeSettingOptions.MaxConcurrentJobs;
                OnlyWhenIdle = nodeSettingOptions.OnlyWhenIdle;
                IdleMinutes = nodeSettingOptions.IdleMinutes;
                InUseCpuPercent = nodeSettingOptions.InUseCpuPercent;
                Paused = nodeSettingOptions.Paused;
                AutoApproveOwnScripts = nodeSettingOptions.AutoApproveOwnScripts;
                AcceptSharedJobs = nodeSettingOptions.AcceptSharedJobs;
                OwnerJobsFirst = nodeSettingOptions.OwnerJobsFirst;
                RunOnBattery = nodeSettingOptions.RunOnBattery;
                StopOnBatteryPercent = nodeSettingOptions.StopOnBatteryPercent;
                KeepAwakeWhileRunning = nodeSettingOptions.KeepAwakeWhileRunning;
                UpdateWhenIdle = nodeSettingOptions.UpdateWhenIdle;
                QuietWhileWorking = nodeSettingOptions.QuietWhileWorking;
                LogDays = nodeSettingOptions.LogDays;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSettingOptions"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSettingOptions(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets or sets the name this machine is shown under; 1 to 100 characters without control characters. The default is null, which uses the Windows computer name.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(DisplayName))]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Gets or sets whether the application starts with Windows through an HKCU Run entry. The default is true.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(StartWithWindows))]
        public bool StartWithWindows { get; set; } = true;

        /// <summary>
        /// Gets or sets the processor share all jobs together may use, in percent; 10 to 90. The default is 75.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxCpuPercent))]
        public int MaxCpuPercent { get; set; } = 75;

        /// <summary>
        /// Gets or sets the memory share all jobs together may use, in percent; 10 to 80. The default is 60.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxMemoryPercent))]
        public int MaxMemoryPercent { get; set; } = 60;

        /// <summary>
        /// Gets or sets the free memory in GiB below which no new job is claimed; 2 to 64. The default is 4.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MinFreeMemoryGiB))]
        public int MinFreeMemoryGiB { get; set; } = 4;

        /// <summary>
        /// Gets or sets the disk space in GiB reserved for caches and job folders; 10 to 2000. The default is 50.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxDataDiskGiB))]
        public int MaxDataDiskGiB { get; set; } = 50;

        /// <summary>
        /// Gets or sets the disk space in GiB that is always left free; 20 to 500. The default is 20.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MinFreeDiskGiB))]
        public int MinFreeDiskGiB { get; set; } = 20;

        /// <summary>
        /// Gets or sets the part of MaxDataDiskGiB in GiB kept for packages and tools; 1 to 50. The default is 2.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(PackageCacheGiB))]
        public int PackageCacheGiB { get; set; } = 2;

        /// <summary>
        /// Gets or sets the part of MaxDataDiskGiB in GiB kept for input files used again; 1 to 500. The default is 5.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(ArtifactCacheGiB))]
        public int ArtifactCacheGiB { get; set; } = 5;

        /// <summary>
        /// Gets or sets the number of jobs run at once; 0 to 64, where 0 means as many as the budget fits. The default is 0.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(MaxConcurrentJobs))]
        public int MaxConcurrentJobs { get; set; } = 0;

        /// <summary>
        /// Gets or sets whether jobs are claimed only when the computer is not used. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(OnlyWhenIdle))]
        public bool OnlyWhenIdle { get; set; }

        /// <summary>
        /// Gets or sets the number of minutes without input after which the computer counts as unused; 1 to 60. The default is 5.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(IdleMinutes))]
        public int IdleMinutes { get; set; } = 5;

        /// <summary>
        /// Gets or sets the processor share in percent that remains while somebody uses the computer; 5 to 50. The default is 10.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(InUseCpuPercent))]
        public int InUseCpuPercent { get; set; } = 10;

        /// <summary>
        /// Gets or sets whether the machine makes no claims. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(Paused))]
        public bool Paused { get; set; }

        /// <summary>
        /// Gets or sets whether the first-run confirmation is skipped for the owner's own packages. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(AutoApproveOwnScripts))]
        public bool AutoApproveOwnScripts { get; set; }

        /// <summary>
        /// Gets or sets whether jobs of other approved accounts are claimed. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(AcceptSharedJobs))]
        public bool AcceptSharedJobs { get; set; }

        /// <summary>
        /// Gets or sets whether the owners' queued jobs are claimed first. The default is true.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(OwnerJobsFirst))]
        public bool OwnerJobsFirst { get; set; } = true;

        /// <summary>
        /// Gets or sets whether jobs run on battery. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(RunOnBattery))]
        public bool RunOnBattery { get; set; }

        /// <summary>
        /// Gets or sets the battery level in percent at which a running job is interrupted; 20 to 80. The default is 30.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(StopOnBatteryPercent))]
        public int StopOnBatteryPercent { get; set; } = 30;

        /// <summary>
        /// Gets or sets whether idle sleep is stopped while a job runs on mains power. The default is true.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(KeepAwakeWhileRunning))]
        public bool KeepAwakeWhileRunning { get; set; } = true;

        /// <summary>
        /// Gets or sets whether a downloaded update is installed by itself when idle. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(UpdateWhenIdle))]
        public bool UpdateWhenIdle { get; set; }

        /// <summary>
        /// Gets or sets whether notifications are suppressed except security events and decisions. The default is false.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(QuietWhileWorking))]
        public bool QuietWhileWorking { get; set; }

        /// <summary>
        /// Gets or sets the number of days the log files are kept; 7 to 90. The default is 14.
        /// </summary>
        [JsonInclude, JsonPropertyName(nameof(LogDays))]
        public int LogDays { get; set; } = 14;
    }
}