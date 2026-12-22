namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// The state of the connection of this machine to the server.
    /// </summary>
    public enum NodeSessionState
    {
        /// <summary>
        /// The machine is not connected to a DiGi account.
        /// </summary>
        NotPaired,

        /// <summary>
        /// The last session request succeeded.
        /// </summary>
        Connected,

        /// <summary>
        /// The server cannot be reached or cannot serve now; also before the first answer.
        /// </summary>
        Offline,

        /// <summary>
        /// The server asks for a newer version of the tray.
        /// </summary>
        UpdateRequired,

        /// <summary>
        /// The server refused the key of this machine several times in a row: the machine was removed from the account.
        /// </summary>
        Refused
    }
}
