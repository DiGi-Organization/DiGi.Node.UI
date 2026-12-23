using System;
using System.IO;
using System.Security.AccessControl;
using System.Threading;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Deletes a folder a job could write to. Links in it are removed as links and never followed: the recursive delete fails over them, and following one would delete what it points to (18 §12.1).
        /// </summary>
        /// <param name="path">The folder, or null.</param>
        /// <param name="tries">How often a file another program still holds is tried, 100 ms apart.</param>
        /// <returns>True when the folder is gone.</returns>
        public static bool TryDeleteDirectory(string? path, int tries = 1)
        {
            if (string.IsNullOrEmpty(path))
            {
                return true;
            }

            for (int i = 1; ; i++)
            {
                try
                {
                    DirectoryInfo directoryInfo = new(path);
                    if (directoryInfo.Exists)
                    {
                        bool isLink = directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint);
                        if (!isLink)
                        {
                            release(directoryInfo);
                        }

                        directoryInfo.Delete(!isLink);
                    }

                    return true;
                }
                catch (DirectoryNotFoundException)
                {
                    return true;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    if (i >= tries)
                    {
                        Serilog.Modify.Log(exception, "{Type}: a job folder could not be deleted", nameof(TryDeleteDirectory));
                        return false;
                    }

                    Thread.Sleep(100);
                }
            }

            // Takes away what would stop the deleting: links, files marked as read-only, and rights a job took from this account on a folder of its own.
            static void release(DirectoryInfo directoryInfo)
            {
                FileSystemInfo[] fileSystemInfos;
                try
                {
                    fileSystemInfos = directoryInfo.GetFileSystemInfos();
                }
                catch (UnauthorizedAccessException)
                {
                    // The account owns the folder, so it may give itself the rights of the folder above again.
                    DirectorySecurity directorySecurity = new();
                    directorySecurity.SetAccessRuleProtection(false, false);
                    directoryInfo.SetAccessControl(directorySecurity);
                    fileSystemInfos = directoryInfo.GetFileSystemInfos();
                }

                if (directoryInfo.Attributes.HasFlag(FileAttributes.ReadOnly))
                {
                    directoryInfo.Attributes &= ~FileAttributes.ReadOnly;
                }

                foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
                {
                    if (fileSystemInfo is not DirectoryInfo directoryInfo_Child)
                    {
                        if (fileSystemInfo.Attributes.HasFlag(FileAttributes.ReadOnly) && !fileSystemInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
                        {
                            fileSystemInfo.Attributes &= ~FileAttributes.ReadOnly;
                        }

                        continue;
                    }

                    if (directoryInfo_Child.Attributes.HasFlag(FileAttributes.ReparsePoint))
                    {
                        directoryInfo_Child.Delete();
                    }
                    else
                    {
                        release(directoryInfo_Child);
                    }
                }
            }
        }
    }
}
