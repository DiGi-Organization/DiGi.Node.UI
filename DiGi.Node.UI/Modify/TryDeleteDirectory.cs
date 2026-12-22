using System;
using System.IO;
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
                            deleteLinks(directoryInfo);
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

            static void deleteLinks(DirectoryInfo directoryInfo)
            {
                foreach (DirectoryInfo directoryInfo_Child in directoryInfo.GetDirectories())
                {
                    if (directoryInfo_Child.Attributes.HasFlag(FileAttributes.ReparsePoint))
                    {
                        directoryInfo_Child.Delete();
                    }
                    else
                    {
                        deleteLinks(directoryInfo_Child);
                    }
                }
            }
        }
    }
}
