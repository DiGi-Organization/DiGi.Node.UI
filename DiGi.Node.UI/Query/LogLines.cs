using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the last lines of the log of the tray, across the files the logger writes (<c>log-yyyyMMdd.txt</c>) and the swept ones (<c>DiGi.Node.UI-yyyy-MM-dd.log</c>). A file the logger holds open is read too.
        /// </summary>
        /// <param name="logDirectory">The folder of the log files.</param>
        /// <param name="count">How many lines at most.</param>
        /// <returns>The lines, oldest first, empty when there is no log, or null when the folder or the newest files could not be read.</returns>
        public static List<string>? LogLines(string? logDirectory, int count)
        {
            if (string.IsNullOrWhiteSpace(logDirectory) || count < 1)
            {
                return [];
            }

            Regex regex = new(@"^(?:log-(\d{4})(\d{2})(\d{2})|DiGi\.Node\.UI-(\d{4})-(\d{2})-(\d{2}))(?:_(\d{3}))?\.(?:txt|log)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

            List<string> result = [];
            try
            {
                if (!Directory.Exists(logDirectory))
                {
                    return result;
                }

                // Newest first: the date, then the number of the segment of that day.
                List<(string Date, int Segment, string Path)> files = [];
                foreach (string path in Directory.GetFiles(logDirectory))
                {
                    Match match = regex.Match(Path.GetFileName(path));
                    if (!match.Success)
                    {
                        continue;
                    }

                    string date = match.Groups[1].Success ? match.Groups[1].Value + match.Groups[2].Value + match.Groups[3].Value : match.Groups[4].Value + match.Groups[5].Value + match.Groups[6].Value;
                    int segment = match.Groups[7].Success ? int.Parse(match.Groups[7].Value, CultureInfo.InvariantCulture) : 0;
                    files.Add((date, segment, path));
                }

                foreach ((_, _, string path) in files.OrderByDescending(x => x.Date, StringComparer.Ordinal).ThenByDescending(x => x.Segment))
                {
                    result.InsertRange(0, Tail(path, count - result.Count));
                    if (result.Count >= count)
                    {
                        break;
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return null;
            }

            return result;

            // The end of the file only: a day of a busy machine is large.
            static List<string> Tail(string path, int count_Tail)
            {
                using FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

                long length = fileStream.Length;
                for (int size = 64 * 1024; ; size *= 2)
                {
                    long start = Math.Max(0, length - size);
                    fileStream.Seek(start, SeekOrigin.Begin);

                    byte[] bytes = new byte[length - start];
                    int read = fileStream.ReadAtLeast(bytes, bytes.Length, false);

                    List<string> lines = [.. Encoding.UTF8.GetString(bytes, 0, read).Split('\n').Select(x => x.TrimEnd('\r'))];
                    if (lines.Count > 0 && lines[^1].Length == 0)
                    {
                        lines.RemoveAt(lines.Count - 1);
                    }

                    // The first line of a part that does not start the file may be cut.
                    if (start > 0 && lines.Count > 0)
                    {
                        lines.RemoveAt(0);
                    }

                    if (start == 0 || lines.Count >= count_Tail || size >= 4 * 1024 * 1024)
                    {
                        if (start == 0 && lines.Count > 0)
                        {
                            lines[0] = lines[0].TrimStart('\uFEFF');
                        }

                        return lines.Count > count_Tail ? lines.GetRange(lines.Count - count_Tail, count_Tail) : lines;
                    }
                }
            }
        }
    }
}
