using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Shares the logical processors among the running jobs so that no two jobs use the same one (06 §3.2). Whole physical cores go first, so jobs share a core only when nothing else is left.
    /// <para>A job stays inside one processor group: on a computer with several groups it gets at most the size of one.</para>
    /// </summary>
    public class NodeCoreAllocator
    {
        private readonly Lock @lock = new();
        private readonly Dictionary<Guid, NodeCoreGrant> nodeCoreGrants = [];
        private readonly List<NodeProcessorCore> nodeProcessorCores;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCoreAllocator"/> class.
        /// </summary>
        /// <param name="nodeProcessorCores">The physical cores of the computer.</param>
        public NodeCoreAllocator(IEnumerable<NodeProcessorCore>? nodeProcessorCores)
        {
            this.nodeProcessorCores = nodeProcessorCores is null ? [] : [.. nodeProcessorCores];
        }

        /// <summary>
        /// Gives the logical processors of a job back. An unknown job changes nothing.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void Release(Guid jobId)
        {
            lock (@lock)
            {
                nodeCoreGrants.Remove(jobId);
            }
        }

        /// <summary>
        /// Takes logical processors for a job. When fewer are free than asked for, the job gets what is free, but never less than its minimum.
        /// </summary>
        /// <param name="jobId">The job. One that already has a grant gets no second one.</param>
        /// <param name="threads">The number of threads the server granted.</param>
        /// <param name="minThreads">The lowest number of threads the package runs with.</param>
        /// <param name="nodeCoreGrant">The logical processors of the job, or null without success.</param>
        /// <returns>True when the job can start.</returns>
        public bool TryTake(Guid jobId, int threads, int minThreads, out NodeCoreGrant? nodeCoreGrant)
        {
            nodeCoreGrant = null;
            minThreads = Math.Max(1, minThreads);
            if (threads < minThreads)
            {
                return false;
            }

            lock (@lock)
            {
                if (nodeCoreGrants.ContainsKey(jobId))
                {
                    return false;
                }

                // The fullest group that still fits the job, so that a large job finds room later; without one the group with the most room.
                List<(ushort Group, int Free)> groups = nodeProcessorCores.GroupBy(x => x.Group).Select(x => (x.Key, x.Sum(y => BitOperations.PopCount(Free(y))))).ToList();
                List<(ushort Group, int Free)> groups_Fitting = groups.FindAll(x => x.Free >= threads);
                if (groups.Count == 0)
                {
                    return false;
                }

                (ushort group, int free) = groups_Fitting.Count > 0 ? groups_Fitting.MinBy(x => x.Free) : groups.MaxBy(x => x.Free);
                if (free < minThreads)
                {
                    return false;
                }

                NodeCoreGrant result = new(group, Mask(group, Math.Min(threads, free)));
                nodeCoreGrants[jobId] = result;
                nodeCoreGrant = result;
                return true;
            }
        }

        private ulong Free(NodeProcessorCore nodeProcessorCore)
        {
            ulong result = nodeProcessorCore.Mask;
            foreach (NodeCoreGrant nodeCoreGrant in nodeCoreGrants.Values)
            {
                if (nodeCoreGrant.Group == nodeProcessorCore.Group)
                {
                    result &= ~nodeCoreGrant.Mask;
                }
            }

            return result;
        }

        private ulong Mask(ushort group, int threads)
        {
            List<(ulong Free, bool IsWhole)> cores = nodeProcessorCores.FindAll(x => x.Group == group).ConvertAll(x => (Free(x), Free(x) == x.Mask));
            ulong result = 0;

            // Whole cores that fit.
            foreach ((ulong free, bool isWhole) in cores)
            {
                if (isWhole && BitOperations.PopCount(free) <= threads)
                {
                    result |= free;
                    threads -= BitOperations.PopCount(free);
                }
            }

            // The rest from cores already shared, then by splitting one.
            foreach ((ulong free, bool _) in cores.OrderBy(x => x.IsWhole))
            {
                ulong rest = free & ~result;
                while (threads > 0 && rest != 0)
                {
                    ulong bit = rest & (~rest + 1);
                    result |= bit;
                    rest &= ~bit;
                    threads--;
                }
            }

            return result;
        }
    }
}
