namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The names of the objects all Windows profiles of one computer share (15 §10).
    /// </summary>
    public static class ObjectName
    {
        /// <summary>
        /// The mutex the profile that runs jobs holds.
        /// </summary>
        public const string Run = @"Global\DiGi.Node.Run";

        /// <summary>
        /// The manual-reset event a waiting profile sets.
        /// </summary>
        public const string RunWaiting = @"Global\DiGi.Node.Run.Waiting";
    }
}
