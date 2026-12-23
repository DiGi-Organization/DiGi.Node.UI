using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the sentence that says in plain words why this machine takes no jobs for the moment. A pause comes first.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings in use.</param>
        /// <param name="nodeBusyReason">The reason the machine is busy, or Undefined when it is not.</param>
        /// <param name="isRunning">Whether a job runs now, which changes what some reasons mean.</param>
        /// <param name="isSending">Whether outputs of finished jobs are on their way to the server.</param>
        /// <returns>The sentence, or null when the machine is neither paused nor busy and sends nothing.</returns>
        public static string? ActivityText(NodeSettingOptions? nodeSettingOptions, NodeBusyReason nodeBusyReason, bool isRunning = false, bool isSending = false)
        {
            if (nodeSettingOptions is null)
            {
                return null;
            }

            if (nodeSettingOptions.Paused)
            {
                return isRunning ? "Paused: the running job finishes, and DiGi Node takes no new one until you resume it." : "Paused: DiGi Node takes no jobs until you resume it.";
            }

            return nodeBusyReason switch
            {
                NodeBusyReason.OnBattery => "This computer runs on battery, so DiGi Node takes no jobs.",
                NodeBusyReason.UserActive => isRunning ? "Running slowly while you use this PC." : "You are using this computer, so DiGi Node waits until it is idle.",
                NodeBusyReason.LowMemory => string.Format(CultureInfo.CurrentCulture, "Less than {0} GB of memory is free, so DiGi Node takes no jobs.", nodeSettingOptions.MinFreeMemoryGiB),
                NodeBusyReason.BudgetFull => "The limits of this computer leave no room for a job.",
                NodeBusyReason.OtherWindowsUser when isRunning => "Another Windows user on this computer is waiting, so DiGi Node takes no new job until the running one ends.",
                NodeBusyReason.OtherWindowsUser => "Another Windows user on this computer is running a DiGi job. Yours starts when theirs finishes.",
                _ => isSending ? "Sending results to DiGi." : null
            };
        }
    }
}
