namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The end of a download that received everything the server announced, or of an upload the server took in full. Whether downloaded bytes are the right ones is not known yet.
    /// </summary>
    public class NodeTransfer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTransfer"/> class.
        /// </summary>
        /// <param name="length">The length of what was transferred, in bytes.</param>
        public NodeTransfer(long length)
        {
            Length = length;
        }

        /// <summary>
        /// Gets the length of what was transferred, in bytes.
        /// </summary>
        public long Length { get; }
    }
}
