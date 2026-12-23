namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The names of the files in the data folder.
    /// </summary>
    public static class FileName
    {
        /// <summary>
        /// The node id and the names of the node keys; it holds no secret.
        /// </summary>
        public const string Identity = "identity.json";

        /// <summary>
        /// The settings of the tray application; it holds no secret.
        /// </summary>
        public const string Settings = "settings.json";

        /// <summary>
        /// What the tray remembers between starts and the user does not set; it holds no secret.
        /// </summary>
        public const string State = "state.json";

        /// <summary>
        /// The last benchmark and the computer it was measured on.
        /// </summary>
        public const string Benchmark = "benchmark.json";

        /// <summary>
        /// The package of the self-check and the benchmark, in the folder of the program.
        /// </summary>
        public const string Canary = "DiGi.Node.Canary.dll";

        /// <summary>
        /// The local copy of the log of a job, in the part of its folder the job cannot reach.
        /// </summary>
        public const string JobLog = "job.log";

        /// <summary>
        /// The program that runs one job, in the folder of the program.
        /// </summary>
        public const string Worker = "DiGi.Node.Worker.exe";

        /// <summary>
        /// The jobs this computer holds (16 §6.1); it holds no secret.
        /// </summary>
        public const string Journal = "journal.json";

        /// <summary>
        /// How far the uploads of a waiting job have come, in its folder in the outbox.
        /// </summary>
        public const string Upload = "upload.json";

        /// <summary>
        /// The events about this machine of the last 30 days, the list the window shows; it holds no secret.
        /// </summary>
        public const string Events = "events.json";

        /// <summary>
        /// The newest list of server keys, as a release key signed it (07 §5); it holds no secret. Outside the program folder, so that an update or a repair brings no older one back.
        /// </summary>
        public const string KeyList = "keylist.json";
    }
}
