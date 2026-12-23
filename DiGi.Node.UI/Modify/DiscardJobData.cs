using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Gives up what this computer still holds for jobs, after it was paired as another machine: the new one must not report, resume or show the jobs of the old. Unconfirmed ends go to the refused ones, which are kept for some days.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray, or null.</param>
        public static void DiscardJobData(string? dataDirectory)
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                return;
            }

            NodeOutboxStore nodeOutboxStore = new(dataDirectory);
            foreach (NodeOutboxEntry nodeOutboxEntry in nodeOutboxStore.Entries())
            {
                nodeOutboxStore.Reject(nodeOutboxEntry.JobId);
            }

            nodeOutboxStore.Clean();

            NodeJobStore nodeJobStore = new(dataDirectory);
            foreach (NodeJournalEntry nodeJournalEntry in nodeJobStore.Entries())
            {
                nodeJobStore.Release(nodeJournalEntry.JobId);
            }
        }
    }
}
