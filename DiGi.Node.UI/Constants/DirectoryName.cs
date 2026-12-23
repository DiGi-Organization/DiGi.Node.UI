namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The names of the folders of the tray application.
    /// </summary>
    public static class DirectoryName
    {
        /// <summary>
        /// The data folder under the local application data of the user. It is separate from the install folder, which a repair or an uninstall deletes (D6).
        /// </summary>
        public const string Data = ProductName.Id + ".Data";

        /// <summary>
        /// The folder of the job folders, inside the data folder.
        /// </summary>
        public const string Jobs = "jobs";

        /// <summary>
        /// The folder of the log files, inside the data folder; the shared logger writes there.
        /// </summary>
        public const string Logs = "logs";

        /// <summary>
        /// The folder of the claims of the held jobs, inside the data folder; a restarted tray starts the worker again from it. It is not inside a job folder, which the job can write.
        /// </summary>
        public const string Claims = "claims";

        /// <summary>
        /// The folder of the final transitions the server has not confirmed, inside the data folder.
        /// </summary>
        public const string Outbox = "outbox";

        /// <summary>
        /// The folder of the refused final transitions, inside <see cref="Outbox"/>.
        /// </summary>
        public const string Rejected = "rejected";

        /// <summary>
        /// The folder of the unpacked package files, inside the data folder. Sandboxes can read it.
        /// </summary>
        public const string Files = "files";

        /// <summary>
        /// The folder of the downloaded packages and unfinished downloads, inside the data folder. Closed to sandboxes.
        /// </summary>
        public const string Packages = "packages";

        /// <summary>
        /// The folder of the cached input files and unfinished downloads of them, inside the data folder. Closed to sandboxes.
        /// </summary>
        public const string Artifacts = "artifacts";

        /// <summary>
        /// The folder of the native tools of packages, inside the data folder. Sandboxes can read it and start what is in it, and never write to it.
        /// </summary>
        public const string Tools = "tools";

        /// <summary>
        /// The folder of the checked and unpacked inputs of a step, inside its job folder. Only the sandbox of that job can read it.
        /// </summary>
        public const string Inputs = "inputs";

        /// <summary>
        /// The folder of the downloaded inputs of a job that is not the owner's, inside its job folder. Closed to sandboxes and deleted before the job starts.
        /// </summary>
        public const string Downloads = "downloads";

        /// <summary>
        /// The folder of the sandbox self-check, inside the data folder. It exists only while the check runs.
        /// </summary>
        public const string Canary = "canary";
    }
}
