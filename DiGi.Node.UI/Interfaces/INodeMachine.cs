using DiGi.Node.Classes;
using System;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// What the tray reads about the computer it runs on. A value Windows does not give is null.
    /// </summary>
    public interface INodeMachine
    {
        /// <summary>
        /// Gets the physical memory that is free now.
        /// </summary>
        /// <returns>The memory in MiB, or null when Windows does not say.</returns>
        int? AvailableMemoryMiB();

        /// <summary>
        /// Gets the processor use of the whole machine, all programs together, averaged over at least 5 seconds since the last value.
        /// </summary>
        /// <returns>The use from 0 to 100, or null when it cannot be read.</returns>
        int? CpuPercent();

        /// <summary>
        /// Gets the time since the last keyboard or mouse input of the user.
        /// </summary>
        /// <returns>The time, or null when Windows does not say.</returns>
        TimeSpan? IdleTime();

        /// <summary>
        /// Gets whether the computer runs on battery.
        /// </summary>
        /// <returns>true on battery, false on mains power and for a computer without a battery, or null when Windows does not say.</returns>
        bool? IsOnBattery();

        /// <summary>
        /// Gets the charge of the battery.
        /// </summary>
        /// <returns>The charge from 0 to 100, or null when there is no battery or Windows does not say.</returns>
        int? BatteryPercent();

        /// <summary>
        /// Gets the build number of Windows.
        /// </summary>
        /// <returns>The build, or null when it cannot be read.</returns>
        int? OsBuild();

        /// <summary>
        /// Gets the day of the last Windows quality update.
        /// </summary>
        /// <returns>The time of the installation, or null when it cannot be read.</returns>
        DateTimeOffset? OsUpdatedAt();

        /// <summary>
        /// Gets the description of the computer. It reads the hardware, so it can take a second.
        /// </summary>
        /// <returns>The description, or null when nothing can be read.</returns>
        NodeSpecification? Specification();
    }
}
