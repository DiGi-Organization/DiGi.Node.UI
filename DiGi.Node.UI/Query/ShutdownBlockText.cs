using DiGi.Node.UI.Classes;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets what Windows shows for this tray on its "apps are preventing shutdown" screen (16 §6.3).
        /// </summary>
        /// <param name="nodeJobInfos">The held jobs, or null.</param>
        /// <returns>The text, or null when no job runs.</returns>
        public static string? ShutdownBlockText(IReadOnlyList<NodeJobInfo>? nodeJobInfos)
        {
            if (nodeJobInfos is null || nodeJobInfos.Count == 0)
            {
                return null;
            }

            return nodeJobInfos[0].Percent is int percent ? string.Format(CultureInfo.CurrentCulture, "A DiGi job is running ({0} %)", percent) : "A DiGi job is running";
        }
    }
}
