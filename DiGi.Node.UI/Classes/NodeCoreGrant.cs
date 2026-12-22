using System.Numerics;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The logical processors one job runs on. No other job runs on them.
    /// </summary>
    public class NodeCoreGrant
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCoreGrant"/> class.
        /// </summary>
        /// <param name="group">The processor group.</param>
        /// <param name="mask">The logical processors in that group, one bit each.</param>
        public NodeCoreGrant(ushort group, ulong mask)
        {
            Group = group;
            Mask = mask;
        }

        /// <summary>
        /// Gets the processor group.
        /// </summary>
        public ushort Group { get; }

        /// <summary>
        /// Gets the logical processors in the group, one bit each.
        /// </summary>
        public ulong Mask { get; }

        /// <summary>
        /// Gets the number of threads the job may use.
        /// </summary>
        public int Threads => BitOperations.PopCount(Mask);
    }
}
