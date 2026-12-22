namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The name all names on a computer start with: folders, registry values, keys and shared objects.
    /// </summary>
    public static class ProductName
    {
#if NODE_TRIAL
        /// <summary>
        /// The name of a trial build. Everything it leaves on a computer is its own, so a trial can be installed and uninstalled beside the real DiGi Node.
        /// </summary>
        public const string Id = "DiGi.Node.Trial";
#else
        /// <summary>
        /// The id of the package and the start of every name on the computer.
        /// </summary>
        public const string Id = "DiGi.Node";
#endif
    }
}
