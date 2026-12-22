using System;
using System.Collections.Generic;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        // GENERIC_WRITE | GENERIC_ALL, which .NET has no names for.
        private const FileSystemRights GenericWriteRights = (FileSystemRights)0x50000000;

        /// <summary>
        /// Lets sandboxes read and start what is in a folder, and reads the rights back: an update that replaced the folder dropped them (07 §4.2).
        /// </summary>
        /// <param name="path">The folder.</param>
        /// <param name="sids">The security identifiers to grant it to.</param>
        /// <returns>True when each of them can read the folder and none of them can change it.</returns>
        internal static bool TryGrantSandboxRead(string path, IReadOnlyCollection<string> sids)
        {
            const FileSystemRights rights = FileSystemRights.ReadAndExecute | FileSystemRights.Synchronize;
            const FileSystemRights rights_Forbidden = FileSystemRights.Write | FileSystemRights.Delete | FileSystemRights.DeleteSubdirectoriesAndFiles | FileSystemRights.ChangePermissions | FileSystemRights.TakeOwnership | GenericWriteRights;

            try
            {
                DirectoryInfo directoryInfo = new(path);
                bool isGranted(string sid)
                {
                    FileSystemRights rights_Granted = 0;
                    foreach (FileSystemAccessRule fileSystemAccessRule in directoryInfo.GetAccessControl(AccessControlSections.Access).GetAccessRules(true, true, typeof(SecurityIdentifier)))
                    {
                        if (fileSystemAccessRule.IdentityReference.Value != sid)
                        {
                            continue;
                        }

                        if (fileSystemAccessRule.AccessControlType == AccessControlType.Deny || (fileSystemAccessRule.FileSystemRights & rights_Forbidden) != 0)
                        {
                            return false;
                        }

                        // Only what the files in the folder get too.
                        if (fileSystemAccessRule.InheritanceFlags == (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit) && fileSystemAccessRule.PropagationFlags == PropagationFlags.None)
                        {
                            rights_Granted |= fileSystemAccessRule.FileSystemRights;
                        }
                    }

                    return (rights_Granted & rights) == rights;
                }

                List<string> sids_Missing = [];
                foreach (string sid in sids)
                {
                    if (!isGranted(sid))
                    {
                        sids_Missing.Add(sid);
                    }
                }

                if (sids_Missing.Count == 0)
                {
                    return true;
                }

                DirectorySecurity directorySecurity = directoryInfo.GetAccessControl(AccessControlSections.Access);
                foreach (string sid in sids_Missing)
                {
                    directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sid), rights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                }

                directoryInfo.SetAccessControl(directorySecurity);

                if (sids_Missing.TrueForAll(isGranted))
                {
                    return true;
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the rights of the sandbox on a folder are not the expected ones", nameof(TryGrantSandboxRead));
                return false;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or PrivilegeNotHeldException)
            {
                Serilog.Modify.Log(exception, "{Type}: a folder could not be opened to the sandbox", nameof(TryGrantSandboxRead));
                return false;
            }
        }
    }
}
