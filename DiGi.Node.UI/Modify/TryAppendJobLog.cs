using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Appends lines to the local log of a job, each with its time. A log that reached 10 MiB stays as it is, so that a job cannot fill the disk through it.
        /// </summary>
        /// <param name="path">The file. Its folder has to exist and must not be writable for the job.</param>
        /// <param name="lines">The lines.</param>
        /// <param name="dateTimeOffset">The time of the lines.</param>
        /// <returns>False when the file could not be written.</returns>
        public static bool TryAppendJobLog(string path, IEnumerable<string> lines, DateTimeOffset dateTimeOffset)
        {
            const long maxLength = 10 * 1024 * 1024;

            try
            {
                FileInfo fileInfo = new(path);
                if (fileInfo.Exists && fileInfo.Length >= maxLength)
                {
                    return true;
                }

                string time = dateTimeOffset.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ ", CultureInfo.InvariantCulture);

                // A line break inside a line would look like a line of its own.
                File.AppendAllLines(path, lines.Select(x => time + x.ReplaceLineEndings(" ")));
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the log of a job could not be written", nameof(TryAppendJobLog));
                return false;
            }
        }
    }
}
