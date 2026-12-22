using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Sweeps the logger files of a directory: every <c>log-yyyyMMdd.txt</c> or <c>log-yyyyMMdd_NNN.txt</c> file dated before <paramref name="today"/> is moved onto <c>DiGi.Node.UI-yyyy-MM-dd.log</c> or <c>DiGi.Node.UI-yyyy-MM-dd_NNN.log</c>, overwriting an existing file of that name, and every such swept file dated before <paramref name="today"/> minus <paramref name="days"/> days is deleted.
        /// <para>File names are matched with a regular expression that has a match timeout; dates are parsed with <see cref="DateTime.TryParseExact(string, string, IFormatProvider, DateTimeStyles, out DateTime)"/> and the invariant culture. An IOException or an UnauthorizedAccessException on one file is caught and the sweep continues with the next file. Files that do not match the logger names are never touched.</para>
        /// </summary>
        /// <param name="logDirectory">The directory that holds the logger files; null, white space or a missing directory is unusable and the sweep does nothing.</param>
        /// <param name="days">The number of days to keep the swept files; values below 1 count as 1.</param>
        /// <param name="today">The reference date; only files dated before <c>today.Date</c> are moved and only swept files dated before <c>today.Date</c> minus the effective days are deleted.</param>
        public static void SweepLogs(string? logDirectory, int days, System.DateTime today)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                return;
            }

            if (!System.IO.Directory.Exists(logDirectory))
            {
                return;
            }

            System.DateTime todayDate = today.Date;
            int effectiveDays = days < 1 ? 1 : days;
            System.DateTime cutoffDate = todayDate.AddDays(-effectiveDays);

            Regex loggerFileNameRegex = new(@"^log-(\d{8})(?:_(\d{3}))?\.txt$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            Regex sweptFileNameRegex = new(@"^DiGi\.Node\.UI-(\d{4})-(\d{2})-(\d{2})(?:_(\d{3}))?\.log$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

            string[] filePaths;
            try
            {
                filePaths = System.IO.Directory.GetFiles(logDirectory);
            }
            catch (IOException)
            {
                return;
            }
            catch (UnauthorizedAccessException)
            {
                return;
            }

            foreach (string filePath in filePaths)
            {
                string fileName = System.IO.Path.GetFileName(filePath);
                Match match = loggerFileNameRegex.Match(fileName);
                if (!match.Success)
                {
                    continue;
                }

                if (!DateTime.TryParseExact(match.Groups[1].Value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out System.DateTime fileDate))
                {
                    continue;
                }

                if (fileDate >= todayDate)
                {
                    continue;
                }

                string suffix = match.Groups[2].Success ? "_" + match.Groups[2].Value : string.Empty;
                string destinationFileName = "DiGi.Node.UI-" + fileDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + suffix + ".log";
                string destinationPath = System.IO.Path.Combine(logDirectory, destinationFileName);

                try
                {
                    System.IO.File.Move(filePath, destinationPath, true);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            // Listed again, so that a file renamed a moment ago is judged by its date too.
            try
            {
                filePaths = System.IO.Directory.GetFiles(logDirectory);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return;
            }

            foreach (string filePath in filePaths)
            {
                string fileName = System.IO.Path.GetFileName(filePath);
                Match match = sweptFileNameRegex.Match(fileName);
                if (!match.Success)
                {
                    continue;
                }

                string dateString = match.Groups[1].Value + "-" + match.Groups[2].Value + "-" + match.Groups[3].Value;
                if (!DateTime.TryParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out System.DateTime fileDate))
                {
                    continue;
                }

                if (fileDate >= cutoffDate)
                {
                    continue;
                }

                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }
    }
}