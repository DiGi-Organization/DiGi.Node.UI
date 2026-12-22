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
        public const string Run = @"Global\" + ProductName.Id + ".Run";

        /// <summary>
        /// The manual-reset event a waiting profile sets.
        /// </summary>
        public const string RunWaiting = @"Global\" + ProductName.Id + ".Run.Waiting";

        /// <summary>
        /// The start of the name of every sandbox profile; the number of the job follows.
        /// </summary>
        public const string SandboxProfilePrefix = ProductName.Id + ".Worker.";

        /// <summary>
        /// The capability that opens the package cache to a sandbox (07 §4.1).
        /// </summary>
        public const string PackageCacheCapability = "DiGi.Node.PackageCache";
    }
}
