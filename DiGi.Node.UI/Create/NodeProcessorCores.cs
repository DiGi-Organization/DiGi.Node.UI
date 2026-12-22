using DiGi.Node.UI.Classes;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the physical cores of this computer, of all processor groups.
        /// </summary>
        /// <returns>The cores, or an empty list when Windows does not tell.</returns>
        public static unsafe List<NodeProcessorCore> NodeProcessorCores()
        {
            const int relationProcessorCore = 0;

            // One record per core: Relationship (4), Size (4), Flags (1), EfficiencyClass (1), Reserved (20),
            // GroupCount (2), then one GROUP_AFFINITY; a core is always in one group.
            const int offset_Size = 4;
            const int offset_GroupMask = 32;

            List<NodeProcessorCore> result = [];
            uint length = 0;
            NativeMethods.GetLogicalProcessorInformationEx(relationProcessorCore, null, ref length);
            byte[] bytes = new byte[length];
            fixed (byte* pointer = bytes)
            {
                if (length == 0 || NativeMethods.GetLogicalProcessorInformationEx(relationProcessorCore, pointer, ref length) == 0)
                {
                    return result;
                }
            }

            int offset = 0;
            while (offset < length)
            {
                int size = BitConverter.ToInt32(bytes, offset + offset_Size);
                if (size <= 0)
                {
                    break;
                }

                NativeMethods.GroupAffinity groupAffinity = MemoryMarshal.Read<NativeMethods.GroupAffinity>(bytes.AsSpan(offset + offset_GroupMask));
                result.Add(new NodeProcessorCore(groupAffinity.Group, groupAffinity.Mask));
                offset += size;
            }

            return result;
        }
    }
}
