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
    }
}
