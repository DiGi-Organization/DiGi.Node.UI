using System.ComponentModel;

namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// What the user chose when an update was asked for while a job runs (09 §5).
    /// </summary>
    [Description("Node Update Choice")]
    public enum NodeUpdateChoice
    {
        /// <summary>
        /// Nothing was chosen: there is no update now.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The jobs are canceled and the update is installed.
        /// </summary>
        [Description("Cancel")] Cancel = 1,

        /// <summary>
        /// No new job starts, and the update is installed when the running ones ended.
        /// </summary>
        [Description("When finished")] WhenFinished = 2,
    }
}
