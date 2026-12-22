using System;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the sentence that announces the day from which this version gets no more jobs (D91).
        /// </summary>
        /// <param name="version">The installed version.</param>
        /// <param name="version_Next">The next lowest version of the server, or null.</param>
        /// <param name="nextAt">The moment from which it counts, or null.</param>
        /// <param name="now">The current time, whose offset gives the day the user reads.</param>
        /// <returns>The sentence, or null when nothing is announced, this version is high enough, or the moment has passed: then the server itself says that an update is required.</returns>
        public static string? UpdateAnnouncementText(string? version, string? version_Next, DateTimeOffset? nextAt, DateTimeOffset now)
        {
            if (nextAt is not DateTimeOffset dateTimeOffset || dateTimeOffset <= now || !DiGi.Node.Query.IsVersionNewer(version_Next, version))
            {
                return null;
            }

            return string.Format(CultureInfo.InvariantCulture, "Update before {0:d MMMM}, or this machine gets no more jobs.", dateTimeOffset.ToOffset(now.Offset));
        }
    }
}
