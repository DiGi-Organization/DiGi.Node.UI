using System.ComponentModel;

namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// How the upload of the outputs of a job stands.
    /// </summary>
    public enum NodeOutputDeliveryState
    {
        /// <summary>
        /// Not known.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The outputs are on their way.
        /// </summary>
        [Description("Sending")] Sending = 1,

        /// <summary>
        /// The server has every output: the end of the job can be posted.
        /// </summary>
        [Description("Delivered")] Delivered = 2,

        /// <summary>
        /// The server takes nothing for this claim anymore.
        /// </summary>
        [Description("Refused")] Refused = 3,

        /// <summary>
        /// The server cannot take the outputs, so the job fails.
        /// </summary>
        [Description("Failed")] Failed = 4
    }
}
