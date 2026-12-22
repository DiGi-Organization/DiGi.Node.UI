using DiGi.Node.UI.Classes;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes an AppContainer profile with its folder and its part of the registry. A profile that does not exist counts as deleted.
        /// </summary>
        /// <param name="name">The name of the profile.</param>
        /// <returns>True when the profile is gone.</returns>
        internal static bool TryDeleteSandboxProfile(string name)
        {
            int result = NativeMethods.DeleteAppContainerProfile(name);
            if (result >= 0)
            {
                return true;
            }

            Serilog.Modify.Log(Marshal.GetExceptionForHR(result), "{Type}: the sandbox profile {Name} could not be deleted", nameof(TryDeleteSandboxProfile), name);
            return false;
        }
    }
}
