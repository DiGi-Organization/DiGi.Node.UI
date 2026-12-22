using DiGi.Node.UI.Classes;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a new AppContainer profile without any capability. One of the same name, left by a tray that crashed, is deleted first: its folder may hold what another run of the job wrote.
        /// </summary>
        /// <param name="name">The name of the profile, at most 64 characters.</param>
        /// <returns>The profile, or null when Windows refuses it.</returns>
        internal static NodeSandboxProfile? NodeSandboxProfile(string name)
        {
            int result = NativeMethods.CreateAppContainerProfile(name, name, name, 0, 0, out nint sid);
            if ((uint)result == NativeMethods.ErrorAlreadyExists && Modify.TryDeleteSandboxProfile(name))
            {
                result = NativeMethods.CreateAppContainerProfile(name, name, name, 0, 0, out sid);
            }

            if (result != 0)
            {
                Serilog.Modify.Log(Marshal.GetExceptionForHR(result), "{Type}: the sandbox profile {Name} could not be created", nameof(Classes.NodeSandboxProfile), name);
                return null;
            }

            return new Classes.NodeSandboxProfile(name, sid, new SecurityIdentifier(sid).Value);
        }
    }
}
