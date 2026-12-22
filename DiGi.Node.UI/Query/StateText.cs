using DiGi.Node.UI.Enums;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the English text of a state, as the main window and the hover text show it.
        /// </summary>
        /// <param name="nodeTrayState">The state of the machine.</param>
        /// <returns>The text of the state.</returns>
        public static string StateText(NodeTrayState nodeTrayState)
        {
            return nodeTrayState switch
            {
                NodeTrayState.NotPaired => "Not paired",
                NodeTrayState.Available => "Available",
                NodeTrayState.Busy => "Busy",
                NodeTrayState.Paused => "Paused",
                NodeTrayState.Disconnected => "Disconnected",
                NodeTrayState.UpdateAvailable => "Update available",
                _ => string.Empty
            };
        }

        /// <summary>
        /// Gets the English text of a state of the connection.
        /// </summary>
        /// <param name="nodeSessionState">The state of the connection.</param>
        /// <returns>The text of the state.</returns>
        public static string StateText(NodeSessionState nodeSessionState)
        {
            return nodeSessionState switch
            {
                NodeSessionState.NotPaired => "Not paired",
                NodeSessionState.Connected => "Connected",
                NodeSessionState.Offline => "Offline",
                NodeSessionState.UpdateRequired => "Update required",
                NodeSessionState.Refused => "Removed",
                _ => string.Empty
            };
        }
    }
}
