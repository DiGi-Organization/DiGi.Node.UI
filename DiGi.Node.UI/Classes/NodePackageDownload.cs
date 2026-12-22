namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The end of a download that received everything the server announced. Whether the bytes are the right ones is not known yet.
    /// </summary>
    public class NodePackageDownload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageDownload"/> class.
        /// </summary>
        /// <param name="length">The length of the package in bytes.</param>
        public NodePackageDownload(long length)
        {
            Length = length;
        }

        /// <summary>
        /// Gets the length of the package in bytes.
        /// </summary>
        public long Length { get; }
    }
}
