namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the state of this machine from what the tray knows without a server. A pause comes first, so that it shows on an unpaired machine too; a paired machine that is not paused counts as disconnected until the connection to the server exists.
        /// </summary>
        /// <param name="paired">Whether the machine is connected to a DiGi account.</param>
        /// <param name="paused">Whether the user paused the machine.</param>
        /// <returns>The state to show.</returns>
        public static Enums.NodeTrayState TrayState(bool paired, bool paused)
        {
            if (paused)
            {
                return Enums.NodeTrayState.Paused;
            }

            return paired ? Enums.NodeTrayState.Disconnected : Enums.NodeTrayState.NotPaired;
        }

        /// <summary>
        /// Gets the state of this machine from the state of its connection. A pause comes first. A connected machine shows as available; a refused one and an offline one as disconnected; a required update as an update.
        /// </summary>
        /// <param name="nodeSessionState">The state of the connection.</param>
        /// <param name="paused">Whether the user paused the machine.</param>
        /// <returns>The state to show.</returns>
        public static Enums.NodeTrayState TrayState(Enums.NodeSessionState nodeSessionState, bool paused)
        {
            if (paused)
            {
                return Enums.NodeTrayState.Paused;
            }

            return nodeSessionState switch
            {
                Enums.NodeSessionState.Connected => Enums.NodeTrayState.Available,
                Enums.NodeSessionState.UpdateRequired => Enums.NodeTrayState.UpdateAvailable,
                Enums.NodeSessionState.Offline or Enums.NodeSessionState.Refused => Enums.NodeTrayState.Disconnected,
                _ => Enums.NodeTrayState.NotPaired
            };
        }

        /// <summary>
        /// Gets the state of this machine from the state of its connection and what a connected machine says about itself. A machine that would show as available shows an old Windows first, and then that it is busy or runs a job.
        /// </summary>
        /// <param name="nodeSessionState">The state of the connection.</param>
        /// <param name="paused">Whether the user paused the machine.</param>
        /// <param name="isWindowsTooOld">Whether the Windows build is below the one the server needs.</param>
        /// <param name="nodeBusyReason">The reason the machine is busy, or Undefined when it is not.</param>
        /// <param name="isRunning">Whether a job runs now.</param>
        /// <param name="isSandboxFailed">Whether the check of the sandbox failed, so no job runs.</param>
        /// <returns>The state to show.</returns>
        public static Enums.NodeTrayState TrayState(Enums.NodeSessionState nodeSessionState, bool paused, bool isWindowsTooOld, DiGi.Node.Enums.NodeBusyReason nodeBusyReason, bool isRunning = false, bool isSandboxFailed = false)
        {
            Enums.NodeTrayState result = TrayState(nodeSessionState, paused);
            if (result != Enums.NodeTrayState.Available)
            {
                return result;
            }

            if (isSandboxFailed)
            {
                return Enums.NodeTrayState.Disconnected;
            }

            if (isWindowsTooOld)
            {
                return Enums.NodeTrayState.WindowsTooOld;
            }

            return nodeBusyReason == DiGi.Node.Enums.NodeBusyReason.Undefined && !isRunning ? result : Enums.NodeTrayState.Busy;
        }
    }
}
