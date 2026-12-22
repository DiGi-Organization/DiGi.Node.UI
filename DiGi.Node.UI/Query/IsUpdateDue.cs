using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the tray installs a ready update now without a click (09 §5): because the user chose to update when the jobs end, or because <c>UpdateWhenIdle</c> is on and nobody and nothing is disturbed.
        /// </summary>
        /// <param name="version_Ready">The version that is ready, or null.</param>
        /// <param name="isWaiting">Whether the user chose to update when the jobs end.</param>
        /// <param name="isOccupied">Whether a job runs, the speed is measured, a pairing runs or a question is open.</param>
        /// <param name="updateWhenIdle">The setting.</param>
        /// <param name="version_Tried">The version whose installation was started last. It is not started by itself again, or a failing one would restart the tray without end.</param>
        /// <param name="isWindowOpen">Whether a window of the tray is open.</param>
        /// <param name="isResultWaiting">Whether a result still waits to be delivered.</param>
        /// <returns>True when the update is installed now.</returns>
        public static bool IsUpdateDue(string? version_Ready, bool isWaiting, bool isOccupied, bool updateWhenIdle, string? version_Tried, bool isWindowOpen, bool isResultWaiting)
        {
            if (version_Ready is null || isOccupied)
            {
                return false;
            }

            return isWaiting || (updateWhenIdle && !isWindowOpen && !isResultWaiting && !string.Equals(version_Ready, version_Tried, StringComparison.Ordinal));
        }
    }
}
