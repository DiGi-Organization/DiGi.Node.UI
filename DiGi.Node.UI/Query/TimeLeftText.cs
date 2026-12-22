using System;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how much time is left as text, rounded down, such as "8 min left".
        /// </summary>
        /// <param name="timeSpan">The time, or null when there is no limit.</param>
        /// <returns>The text, or null without a limit.</returns>
        public static string? TimeLeftText(TimeSpan? timeSpan)
        {
            if (timeSpan is not TimeSpan timeSpan_Value)
            {
                return null;
            }

            if (timeSpan_Value < TimeSpan.FromMinutes(1))
            {
                return "less than a minute left";
            }

            return timeSpan_Value < TimeSpan.FromHours(1)
                ? string.Format(CultureInfo.InvariantCulture, "{0} min left", timeSpan_Value.Minutes)
                : string.Format(CultureInfo.InvariantCulture, "{0} h {1} min left", (long)timeSpan_Value.TotalHours, timeSpan_Value.Minutes);
        }
    }
}
