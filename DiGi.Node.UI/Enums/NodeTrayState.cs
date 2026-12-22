namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// The state of this machine as the tray icon, the hover text and the main window show it.
    /// </summary>
    public enum NodeTrayState
    {
        /// <summary>
        /// The machine is not connected to a DiGi account.
        /// </summary>
        NotPaired,

        /// <summary>
        /// The machine is connected and ready for a job.
        /// </summary>
        Available,

        /// <summary>
        /// A job is running.
        /// </summary>
        Busy,

        /// <summary>
        /// The user paused the machine; it makes no claims.
        /// </summary>
        Paused,

        /// <summary>
        /// The server cannot be reached.
        /// </summary>
        Disconnected,

        /// <summary>
        /// A downloaded update waits to be installed.
        /// </summary>
        UpdateAvailable,

        /// <summary>
        /// The Windows build is below the one the server needs for jobs.
        /// </summary>
        WindowsTooOld
    }
}
