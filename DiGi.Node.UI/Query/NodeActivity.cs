using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the activity the machine reports about itself from its settings and its current state. The first matching rule wins: paused, on battery while jobs may not run on battery, in use while jobs may only run when idle, low free memory, or an exhausted budget; otherwise the machine is idle.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings of the tray application.</param>
        /// <param name="onBattery">The answer whether the machine runs on battery, or null when unknown.</param>
        /// <param name="idleTime">The time since the last input, or null when unknown.</param>
        /// <param name="availableMemoryMiB">The free memory in MiB, or null when unknown.</param>
        /// <param name="nodeBudget">The budget the tray lets all jobs use together, or null when unknown.</param>
        /// <returns>The state of the machine and the reason it is busy.</returns>
        public static (NodeState NodeState, NodeBusyReason NodeBusyReason) NodeActivity(NodeSettingOptions nodeSettingOptions, bool? onBattery, System.TimeSpan? idleTime, int? availableMemoryMiB, NodeBudget? nodeBudget)
        {
            if (nodeSettingOptions.Paused)
            {
                return (NodeState.Paused, NodeBusyReason.Undefined);
            }

            if (onBattery is true && !nodeSettingOptions.RunOnBattery)
            {
                return (NodeState.Busy, NodeBusyReason.OnBattery);
            }

            if (nodeSettingOptions.OnlyWhenIdle && (idleTime is null || idleTime.Value < TimeSpan.FromMinutes(nodeSettingOptions.IdleMinutes)))
            {
                return (NodeState.Busy, NodeBusyReason.UserActive);
            }

            if (availableMemoryMiB is not null && availableMemoryMiB.Value < nodeSettingOptions.MinFreeMemoryGiB * 1024)
            {
                return (NodeState.Busy, NodeBusyReason.LowMemory);
            }

            if (nodeBudget is not null && (nodeBudget.Threads == 0 || nodeBudget.MemoryMiB == 0))
            {
                return (NodeState.Busy, NodeBusyReason.BudgetFull);
            }

            return (NodeState.Idle, NodeBusyReason.Undefined);
        }
    }
}