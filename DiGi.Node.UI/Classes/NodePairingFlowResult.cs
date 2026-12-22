using DiGi.Node.UI.Enums;
using System;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The end of a pairing.
    /// </summary>
    public class NodePairingFlowResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingFlowResult"/> class.
        /// </summary>
        /// <param name="status">How the pairing ended.</param>
        /// <param name="nodeId">The id of the machine after a successful pairing, else null.</param>
        /// <param name="message">What to tell the user after a pairing that did not succeed, else null.</param>
        public NodePairingFlowResult(NodePairingStatus status, Guid? nodeId, string? message)
        {
            Status = status;
            NodeId = nodeId;
            Message = message;
        }

        /// <summary>
        /// Gets how the pairing ended.
        /// </summary>
        public NodePairingStatus Status { get; }

        /// <summary>
        /// Gets the id of the machine after a successful pairing, else null.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets what to tell the user after a pairing that did not succeed, else null.
        /// </summary>
        public string? Message { get; }
    }
}
