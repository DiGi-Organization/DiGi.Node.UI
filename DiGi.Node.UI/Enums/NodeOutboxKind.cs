using System.ComponentModel;

namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// How a job ended, which decides the route its end is reported on.
    /// </summary>
    [Description("Node Outbox Kind")]
    public enum NodeOutboxKind
    {
        /// <summary>
        /// Not set.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The job finished and has a result.
        /// </summary>
        [Description("Complete")] Complete = 1,

        /// <summary>
        /// The job failed.
        /// </summary>
        [Description("Fail")] Fail = 2,

        /// <summary>
        /// The job was canceled.
        /// </summary>
        [Description("Canceled")] Canceled = 3,

        /// <summary>
        /// The job was handed back at the machine (<c>abandon</c> with <c>HandedBack</c>).
        /// </summary>
        [Description("Abandon")] Abandon = 4,
    }
}
