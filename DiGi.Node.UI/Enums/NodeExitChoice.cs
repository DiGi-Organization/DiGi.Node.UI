using System.ComponentModel;

namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// What the user chose when the tray was asked to exit while a job runs (16 §6.3).
    /// </summary>
    [Description("Node Exit Choice")]
    public enum NodeExitChoice
    {
        /// <summary>
        /// Nothing was chosen: the tray keeps running.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The jobs are given back and the tray exits.
        /// </summary>
        [Description("Hand back")] HandBack = 1,

        /// <summary>
        /// The jobs are canceled and the tray exits.
        /// </summary>
        [Description("Cancel")] Cancel = 2,
    }
}
