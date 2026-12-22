using System;
using DiGi.Node.Enums;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how the next heartbeat is sent: the long-poll hold asked from the server and the time to wait after an answer before the next request. An idle node with a positive hold long-polls for at most 60 seconds; a node whose budget is full asks again after 5 seconds; every other case waits a clamped nextHeartbeatSeconds.
        /// </summary>
        /// <param name="nodeState">The state the node reports.</param>
        /// <param name="nodeBusyReason">The reason the node is busy.</param>
        /// <param name="maxWaitSeconds">The longest hold the server may keep a long poll, in seconds; a value of 0 or less never long-polls.</param>
        /// <param name="nextHeartbeatSeconds">The preferred time between two heartbeats, in seconds; a value of 0 or less means 15 and a value above 300 means 300.</param>
        /// <returns>The hold in seconds to ask the server for, and the time to wait after an answer before the next request.</returns>
        public static (int WaitSeconds, TimeSpan Pause) HeartbeatTiming(NodeState nodeState, NodeBusyReason nodeBusyReason, int maxWaitSeconds, int nextHeartbeatSeconds)
        {
            if (nodeState == NodeState.Idle && maxWaitSeconds > 0)
            {
                return (Math.Min(maxWaitSeconds, 60), TimeSpan.Zero);
            }

            if (nodeBusyReason == NodeBusyReason.BudgetFull)
            {
                return (0, TimeSpan.FromSeconds(5));
            }

            int heartbeatSeconds = nextHeartbeatSeconds;

            if (heartbeatSeconds <= 0)
            {
                heartbeatSeconds = 15;
            }
            else if (heartbeatSeconds > 300)
            {
                heartbeatSeconds = 300;
            }

            return (0, TimeSpan.FromSeconds(heartbeatSeconds));
        }
    }
}