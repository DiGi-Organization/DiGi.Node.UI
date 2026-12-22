namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A physical core of the computer.
    /// </summary>
    public class NodeProcessorCore
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeProcessorCore"/> class.
        /// </summary>
        /// <param name="group">The processor group, 0 on a computer with at most 64 logical processors.</param>
        /// <param name="mask">The logical processors of the core in that group, one bit each.</param>
        public NodeProcessorCore(ushort group, ulong mask)
        {
            Group = group;
            Mask = mask;
        }

        /// <summary>
        /// Gets the processor group.
        /// </summary>
        public ushort Group { get; }

        /// <summary>
        /// Gets the logical processors of the core in its group, one bit each.
        /// </summary>
        public ulong Mask { get; }
    }
}
