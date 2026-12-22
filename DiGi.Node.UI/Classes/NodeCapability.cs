namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The capability that opens the package cache to a sandbox: every worker gets this one and no other (07 §4.1).
    /// </summary>
    internal sealed class NodeCapability
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCapability"/> class.
        /// </summary>
        /// <param name="bytes">The security identifier in its binary form.</param>
        /// <param name="sidText">The same identifier as text.</param>
        public NodeCapability(byte[] bytes, string sidText)
        {
            Bytes = bytes;
            SidText = sidText;
        }

        /// <summary>
        /// Gets the security identifier in its binary form.
        /// </summary>
        public byte[] Bytes { get; }

        /// <summary>
        /// Gets the security identifier as text.
        /// </summary>
        public string SidText { get; }
    }
}
