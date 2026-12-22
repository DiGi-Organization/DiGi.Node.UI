using System;
using System.IO;
using System.Threading;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads a file of the data folder, waiting for a program that holds it for a moment, such as a backup or an antivirus scan: a file that is held is not a damaged one.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <param name="attempts">How often it is tried, 100 ms apart.</param>
        /// <returns>The text, or null when the file does not exist or could not be read.</returns>
        public static string? FileText(string? path, int attempts = 20)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    return File.Exists(path) ? File.ReadAllText(path) : null;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    if (attempt >= attempts)
                    {
                        return null;
                    }

                    Thread.Sleep(100);
                }
            }
        }
    }
}
