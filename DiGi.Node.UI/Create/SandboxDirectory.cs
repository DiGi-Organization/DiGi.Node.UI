using DiGi.Node.UI.Classes;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        // Everything but changing the rights and the owner.
        private const string SandboxRights_Write = "0x1301bf";

        // Read and execute.
        private const string SandboxRights_Read = "0x1200a9";

        /// <summary>
        /// Creates a folder that only Windows, this user and one sandbox can open. The rights are part of the same call, so there is no moment without them; a path that already exists is refused, also a link (07 §4.2).
        /// </summary>
        /// <param name="path">The new folder.</param>
        /// <param name="sid">The security identifier of the sandbox or of a capability.</param>
        /// <param name="isWritable">Whether the sandbox may also write.</param>
        /// <returns>The path, or null when the folder could not be created.</returns>
        internal static unsafe string? SandboxDirectory(string path, string sid, bool isWritable)
        {
            using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
            string sddl = string.Concat("D:P(A;OICI;FA;;;SY)(A;OICI;FA;;;", windowsIdentity.User!.Value, ")(A;OICI;", isWritable ? SandboxRights_Write : SandboxRights_Read, ";;;", sid, ")");
            RawSecurityDescriptor rawSecurityDescriptor = new(sddl);
            byte[] bytes = new byte[rawSecurityDescriptor.BinaryLength];
            rawSecurityDescriptor.GetBinaryForm(bytes, 0);

            // The random name protects nothing when the folder around it leads somewhere else.
            DirectoryInfo? directoryInfo = Directory.GetParent(path);
            if (directoryInfo?.Exists != true || directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the folder for a sandbox folder is missing or a link", nameof(SandboxDirectory));
                return null;
            }

            fixed (byte* pointer = bytes)
            {
                NativeMethods.SecurityAttributes securityAttributes = new() { Length = (uint)sizeof(NativeMethods.SecurityAttributes), SecurityDescriptor = (nint)pointer };
                if (NativeMethods.CreateDirectory(path, &securityAttributes) == 0)
                {
                    Serilog.Modify.Log(new Win32Exception(Marshal.GetLastPInvokeError()), "{Type}: a sandbox folder could not be created", nameof(SandboxDirectory));
                    return null;
                }
            }

            return path;
        }
    }
}
