using DiGi.Node.UI.Classes;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Derives the security identifier of a capability of our own. The same name gives the same identifier on every computer.
        /// </summary>
        /// <param name="name">The name of the capability.</param>
        /// <returns>The capability, or null when Windows refuses the name.</returns>
        internal static unsafe NodeCapability? NodeCapability(string name)
        {
            if (NativeMethods.DeriveCapabilitySidsFromName(name, out nint* sids_Group, out uint count_Group, out nint* sids, out uint count) == 0)
            {
                Serilog.Modify.Log(new Win32Exception(Marshal.GetLastPInvokeError()), "{Type}: the capability {Name} could not be derived", nameof(Classes.NodeCapability), name);
                return null;
            }

            Classes.NodeCapability? result = null;
            if (count > 0)
            {
                SecurityIdentifier securityIdentifier = new(sids[0]);
                byte[] bytes = new byte[securityIdentifier.BinaryLength];
                securityIdentifier.GetBinaryForm(bytes, 0);
                result = new Classes.NodeCapability(bytes, securityIdentifier.Value);
            }

            free(sids_Group, count_Group);
            free(sids, count);
            return result;

            static void free(nint* sids, uint count)
            {
                for (uint i = 0; i < count; i++)
                {
                    NativeMethods.LocalFree(sids[i]);
                }

                NativeMethods.LocalFree((nint)sids);
            }
        }
    }
}
