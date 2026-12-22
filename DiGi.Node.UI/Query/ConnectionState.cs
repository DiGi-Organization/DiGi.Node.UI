using DiGi.Node.UI.Enums;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the state of the connection to show from what the sessions and the heartbeats say. A machine that is not paired, removed or too old for a session stays so. A heartbeat that did not get through shows as offline even while the session token is still valid; one that got through shows as connected even while no new session can be opened.
        /// </summary>
        /// <param name="nodeSessionState">The state the session reports.</param>
        /// <param name="isDelivered">Whether the last heartbeat got through, or null before the first one.</param>
        /// <param name="isUpdateRequired">Whether the answer to the heartbeat asks for a newer version.</param>
        /// <returns>The state to show.</returns>
        public static NodeSessionState ConnectionState(NodeSessionState nodeSessionState, bool? isDelivered, bool isUpdateRequired)
        {
            if (nodeSessionState is NodeSessionState.NotPaired or NodeSessionState.Refused or NodeSessionState.UpdateRequired)
            {
                return nodeSessionState;
            }

            if (isDelivered == false)
            {
                return NodeSessionState.Offline;
            }

            if (isUpdateRequired)
            {
                return NodeSessionState.UpdateRequired;
            }

            return isDelivered == true ? NodeSessionState.Connected : nodeSessionState;
        }
    }
}
