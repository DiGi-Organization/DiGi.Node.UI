using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the one line of a job for the hover text of the tray icon (08 §2): its name, its progress and, while it is offline, how long it goes on.
        /// </summary>
        /// <param name="nodeJobInfo">The job, or null.</param>
        /// <returns>The line, or null without a job.</returns>
        public static string? JobText(NodeJobInfo? nodeJobInfo)
        {
            if (nodeJobInfo is null)
            {
                return null;
            }

            string result = nodeJobInfo.IsShared && !string.IsNullOrWhiteSpace(nodeJobInfo.MaskedEmail) ? nodeJobInfo.Name + " for " + nodeJobInfo.MaskedEmail : nodeJobInfo.Name;

            string progress = nodeJobInfo.ProgressText;

            if (progress.Length > 0)
            {
                result += " " + progress;
            }

            return nodeJobInfo.IsOffline && TimeLeftText(nodeJobInfo.TimeLeft) is string text ? result + " (offline, " + text + ")" : result;
        }
    }
}
