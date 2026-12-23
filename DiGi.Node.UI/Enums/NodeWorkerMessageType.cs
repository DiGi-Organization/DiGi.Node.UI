using System.ComponentModel;

namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// What a line of the worker says.
    /// </summary>
    [Description("Node Worker Message Type")]
    public enum NodeWorkerMessageType
    {
        /// <summary>
        /// Not set.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The worker runs.
        /// </summary>
        [Description("Started")] Started = 1,

        /// <summary>
        /// The progress of the job.
        /// </summary>
        [Description("Progress")] Progress = 2,

        /// <summary>
        /// A line for the log of the job.
        /// </summary>
        [Description("Log")] Log = 3,

        /// <summary>
        /// A checkpoint.
        /// </summary>
        [Description("Checkpoint")] Checkpoint = 4,

        /// <summary>
        /// The job finished.
        /// </summary>
        [Description("Result")] Result = 5,

        /// <summary>
        /// The job failed.
        /// </summary>
        [Description("Error")] Error = 6,

        /// <summary>
        /// A file of an output of a step is complete.
        /// </summary>
        [Description("Output")] Output = 7,
    }
}
