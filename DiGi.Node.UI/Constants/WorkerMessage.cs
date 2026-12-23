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

        /// <summary>
        /// From the worker: a file of an output is complete.
        /// </summary>
        internal const string Output = "output";

        /// <summary>
        /// Whether the package is a step and not a task.
        /// </summary>
        internal const string IsStep = "isStep";

        /// <summary>
        /// The inputs of a step, in the order of the request.
        /// </summary>
        internal const string Inputs = "inputs";

        /// <summary>
        /// The outputs a step may give, in the order of the manifest. The number of an output names its folder.
        /// </summary>
        internal const string Outputs = "outputs";

        /// <summary>
        /// The name of an input or output in the manifest.
        /// </summary>
        internal const string Name = "name";

        /// <summary>
        /// Whether an input or output holds objects and not files.
        /// </summary>
        internal const string IsObject = "isObject";

        /// <summary>
        /// Whether an output takes one only.
        /// </summary>
        internal const string IsSingle = "isSingle";

        /// <summary>
        /// The number of elements an input should have.
        /// </summary>
        internal const string ExpectedCount = "expectedCount";

        /// <summary>
        /// The number of elements an input has.
        /// </summary>
        internal const string ActualCount = "actualCount";

        /// <summary>
        /// The artifacts of an input.
        /// </summary>
        internal const string Artifacts = "artifacts";

        /// <summary>
        /// The place of an unpacked artifact on this computer.
        /// </summary>
        internal const string Path = "path";

        /// <summary>
        /// The id of an artifact.
        /// </summary>
        internal const string Sha256 = "sha256";

        /// <summary>
        /// The label of a file, or null for objects.
        /// </summary>
        internal const string FileName = "fileName";

        /// <summary>
        /// The media type of a file, or null for objects.
        /// </summary>
        internal const string MediaType = "mediaType";

        /// <summary>
        /// The media types an output takes; none for objects.
        /// </summary>
        internal const string MediaTypes = "mediaTypes";

        /// <summary>
        /// The folder of the finished outputs, inside the folder the job may write to.
        /// </summary>
        internal const string OutputsDirectory = "outputs";

        /// <summary>
        /// The most files one output of a step may take.
        /// </summary>
        internal const int OutputFiles = 1000;
    }
}
