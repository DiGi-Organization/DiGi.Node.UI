namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The names and limits of the JSON lines between the tray and the worker (06 §3). The worker compiles this file too, so both sides always agree.
    /// </summary>
    internal static class WorkerMessage
    {
        /// <summary>
        /// The largest size of one line in bytes: the largest result with room for its escaped quotes.
        /// </summary>
        internal const int LineBytes = 4 * 1024 * 1024;

        /// <summary>
        /// The member that names the type of a line.
        /// </summary>
        internal const string Type = "type";

        /// <summary>
        /// To the worker: the job to run.
        /// </summary>
        internal const string Start = "start";

        /// <summary>
        /// To the worker: stop, with a last checkpoint if there is one.
        /// </summary>
        internal const string Cancel = "cancel";

        /// <summary>
        /// To the worker: the checkpoint of this number and all before it were accepted.
        /// </summary>
        internal const string CheckpointSaved = "checkpointSaved";

        /// <summary>
        /// From the worker: it runs, in this sandbox.
        /// </summary>
        internal const string Started = "started";

        /// <summary>
        /// From the worker: the progress of the job.
        /// </summary>
        internal const string Progress = "progress";

        /// <summary>
        /// From the worker: a line for the log of the job.
        /// </summary>
        internal const string Log = "log";

        /// <summary>
        /// From the worker: a checkpoint.
        /// </summary>
        internal const string Checkpoint = "checkpoint";

        /// <summary>
        /// From the worker: the job finished.
        /// </summary>
        internal const string Result = "result";

        /// <summary>
        /// From the worker: the job failed.
        /// </summary>
        internal const string Error = "error";

        /// <summary>
        /// The assembly of the entry point.
        /// </summary>
        internal const string Assembly = "assembly";

        /// <summary>
        /// The type of the entry point.
        /// </summary>
        internal const string EntryType = "entryType";

        /// <summary>
        /// The files of the package: the path in the manifest and the path on this computer.
        /// </summary>
        internal const string Files = "files";

        /// <summary>
        /// The input, checkpoint or result as JSON text.
        /// </summary>
        internal const string Json = "json";

        /// <summary>
        /// The checkpoint to continue from.
        /// </summary>
        internal const string CheckpointJson = "checkpointJson";

        /// <summary>
        /// The folder the job may write to.
        /// </summary>
        internal const string ScratchDirectory = "scratchDirectory";

        /// <summary>
        /// The largest size of a checkpoint in bytes.
        /// </summary>
        internal const string CheckpointBytes = "checkpointBytes";

        /// <summary>
        /// The largest size of the result in bytes.
        /// </summary>
        internal const string ResultBytes = "resultBytes";

        /// <summary>
        /// The sandbox the worker found itself in.
        /// </summary>
        internal const string Sandbox = "sandbox";

        /// <summary>
        /// The number of a checkpoint.
        /// </summary>
        internal const string Id = "id";

        /// <summary>
        /// The number of finished units.
        /// </summary>
        internal const string Current = "current";

        /// <summary>
        /// The number of all units.
        /// </summary>
        internal const string Total = "total";

        /// <summary>
        /// The text of a progress, a log line or an error.
        /// </summary>
        internal const string Message = "message";

        /// <summary>
        /// The level of a log line, as a number.
        /// </summary>
        internal const string Level = "level";

        /// <summary>
        /// The type of an error.
        /// </summary>
        internal const string ErrorType = "errorType";

        /// <summary>
        /// Whether the job failed because it got no more memory.
        /// </summary>
        internal const string OutOfMemory = "outOfMemory";
    }
}
