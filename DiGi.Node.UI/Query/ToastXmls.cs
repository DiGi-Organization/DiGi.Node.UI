using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the toasts of the new events of one read. A long absence does not flood the screen: decisions and security events come first, then the newest, and one more toast says how many are left for the Activity list.
        /// </summary>
        /// <param name="nodeEvents">The events to tell about, or null.</param>
        /// <param name="count">How many events get a toast of their own.</param>
        /// <returns>The XML of each toast, the newest event last of those with a toast of their own, followed by the summary when events are left.</returns>
        public static List<string> ToastXmls(IEnumerable<NodeEvent>? nodeEvents, int count = 5)
        {
            List<NodeEvent> nodeEvents_All = nodeEvents is null ? [] : [.. nodeEvents.Where(x => !string.IsNullOrWhiteSpace(x.Text))];

            List<NodeEvent> nodeEvents_Shown = [.. nodeEvents_All
                .OrderByDescending(x => x.Severity is NodeEventSeverity.Decision or NodeEventSeverity.Security)
                .ThenByDescending(x => x.CreatedAt)
                .Take(Math.Max(1, count))
                .OrderBy(x => x.CreatedAt)];

            List<string> result = [];
            foreach (NodeEvent nodeEvent in nodeEvents_Shown)
            {
                if (ToastXml(nodeEvent) is string toastXml)
                {
                    result.Add(toastXml);
                }
            }

            int rest = nodeEvents_All.Count - nodeEvents_Shown.Count;
            if (rest > 0)
            {
                string text = string.Format(CultureInfo.CurrentCulture, "{0} more events: open Activity in DiGi Node.", rest);

                // No event has this id, so a click opens the window without choosing one.
                if (ToastXml(new NodeEvent(Guid.Empty, NodeEventType.Undefined, NodeEventSeverity.Notice, NodeEventActor.Undefined, null, null, null, null, null, null, text)) is string toastXml_Rest)
                {
                    result.Add(toastXml_Rest);
                }
            }

            return result;
        }
    }
}
