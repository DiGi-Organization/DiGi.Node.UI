namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the one line with the version of the tray and the state of the sandbox, such as "Version 0.1.0 · Sandbox OK".
        /// </summary>
        /// <param name="version">The version of the tray, or null when unknown.</param>
        /// <param name="hasWorkerHost">Whether this version has a part that runs packages.</param>
        /// <param name="sandboxOk">The result of the sandbox check, or null before one.</param>
        /// <returns>The line.</returns>
        public static string VersionText(string? version, bool hasWorkerHost, bool? sandboxOk)
        {
            string sandbox = !hasWorkerHost ? "No sandbox check yet" : sandboxOk switch
            {
                true => "Sandbox OK",
                false => "Sandbox check failed",
                null => "Sandbox not checked yet"
            };

            return "Version " + (string.IsNullOrWhiteSpace(version) ? "unknown" : version) + " \u00b7 " + sandbox;
        }
    }
}
