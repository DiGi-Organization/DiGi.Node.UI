using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the one line of a job for the hover text of the tray icon (08 §2): its name and its progress.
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

            return progress.Length == 0 ? result : result + " " + progress;
        }
    }
}
