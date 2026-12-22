using System;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets when an event happened, in the time of the computer: "today 09:14", "yesterday 17:02" or "12 Dec 09:14".
        /// </summary>
        /// <param name="createdAt">The time of the event, or null when unknown.</param>
        /// <param name="now">The time now.</param>
        /// <returns>The text, empty when the time is unknown.</returns>
        public static string EventTimeText(DateTimeOffset? createdAt, DateTimeOffset now)
        {
            if (createdAt is null)
            {
                return string.Empty;
            }

            DateTime dateTime = createdAt.Value.ToLocalTime().DateTime;
            int days = (now.ToLocalTime().Date - dateTime.Date).Days;

            string time = dateTime.ToString("HH:mm", CultureInfo.InvariantCulture);

            return days switch
            {
                0 => "today " + time,
                1 => "yesterday " + time,
                _ => dateTime.ToString("d MMM", CultureInfo.InvariantCulture) + " " + time
            };
        }
    }
}
