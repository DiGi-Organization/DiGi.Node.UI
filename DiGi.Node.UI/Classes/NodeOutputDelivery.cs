using DiGi.Node.Enums;
using DiGi.Node.UI.Enums;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// How the upload of the outputs of a job stands.
    /// </summary>
    public class NodeOutputDelivery
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutputDelivery"/> class.
        /// </summary>
        /// <param name="nodeOutputDeliveryState">How it stands.</param>
        /// <param name="nodeJobReason">Why the job fails, when it does.</param>
        /// <param name="message">What the server said, or null.</param>
        public NodeOutputDelivery(NodeOutputDeliveryState nodeOutputDeliveryState, NodeJobReason nodeJobReason = NodeJobReason.Undefined, string? message = null)
        {
            State = nodeOutputDeliveryState;
            Reason = nodeJobReason;
            Message = message;
        }

        /// <summary>
        /// Gets how it stands.
        /// </summary>
        public NodeOutputDeliveryState State { get; }

        /// <summary>
        /// Gets why the job fails, when it does.
        /// </summary>
        public NodeJobReason Reason { get; }

        /// <summary>
        /// Gets what the server said, or null.
        /// </summary>
        public string? Message { get; }
    }
}
