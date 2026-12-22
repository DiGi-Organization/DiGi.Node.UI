using DiGi.Node.UI.Constants;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the last Windows quality update is older than 60 days (09 §6.1). An unknown date is not old.
        /// </summary>
        /// <param name="osUpdatedAt">The time of the last quality update, or null when it is unknown.</param>
        /// <param name="now">The time now.</param>
        /// <returns>true when the tray should warn.</returns>
        public static bool IsWindowsUpdateOld(DateTimeOffset? osUpdatedAt, DateTimeOffset now)
        {
            return osUpdatedAt is DateTimeOffset dateTimeOffset && now - dateTimeOffset > Timing.WindowsUpdateAge;
        }
    }
}
