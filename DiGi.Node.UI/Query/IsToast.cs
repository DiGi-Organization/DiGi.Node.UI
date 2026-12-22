namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether the event has to be shown as a toast in the user interface: only the severities that ask for an answer or that mark a security relevant step are raised, the informational ones stay in the log.
        /// </summary>
        /// <param name="nodeEvent">The event to inspect; a null event carries no severity and is never raised.</param>
        /// <param name="quietWhileWorking">true when the user interface works quietly and the events that only inform about progress are suppressed; false when they are raised as well.</param>
        /// <returns>true for <see cref="DiGi.Node.Enums.NodeEventSeverity.Decision"/> and <see cref="DiGi.Node.Enums.NodeEventSeverity.Security"/> and, when quiet work is not requested, for <see cref="DiGi.Node.Enums.NodeEventSeverity.Notice"/> and <see cref="DiGi.Node.Enums.NodeEventSeverity.Warning"/>; false for a null event, for <see cref="DiGi.Node.Enums.NodeEventSeverity.Undefined"/> and <see cref="DiGi.Node.Enums.NodeEventSeverity.Info"/> and for every other severity.</returns>
        public static bool IsToast(DiGi.Node.Classes.NodeEvent? nodeEvent, bool quietWhileWorking)
        {
            if (nodeEvent == null)
            {
                return false;
            }

            DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity = nodeEvent.Severity;

            switch (nodeEventSeverity)
            {
                case DiGi.Node.Enums.NodeEventSeverity.Decision:
                case DiGi.Node.Enums.NodeEventSeverity.Security:
                    return true;

                case DiGi.Node.Enums.NodeEventSeverity.Notice:
                case DiGi.Node.Enums.NodeEventSeverity.Warning:
                    return !quietWhileWorking;

                default:
                    return false;
            }
        }
    }
}