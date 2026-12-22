using System;
using System.IO;
using System.Text;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes the text to the file atomically, so that a power cut at any moment leaves either the old file or the new one, never a broken one.
        /// <para>The text is written as UTF-8 without a byte order mark to the temporary file <paramref name="path"/> + ".tmp", flushed to the disk and closed; the temporary file then replaces the target file when it exists, or takes its place when it does not. The parent directory of <paramref name="path"/> is created when missing.</para>
        /// </summary>
        /// <param name="path">The path of the file to write; null or white space is unusable.</param>
        /// <param name="text">The text to write as UTF-8 without a byte order mark; null is unusable.</param>
        /// <returns>true when the file was written; false when <paramref name="path"/> is null or white space, <paramref name="text"/> is null, or an IOException or UnauthorizedAccessException occurred.</returns>
        public static bool WriteAllTextAtomically(string? path, string? text)
        {
            if (string.IsNullOrWhiteSpace(path) || text is null)
            {
                return false;
            }

            string temporaryPath = path + ".tmp";

            void DeleteTemporary()
            {
                try
                {
                    if (System.IO.File.Exists(temporaryPath))
                    {
                        System.IO.File.Delete(temporaryPath);
                    }
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            try
            {
                string? directoryPath = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrWhiteSpace(directoryPath))
                {
                    System.IO.Directory.CreateDirectory(directoryPath);
                }

                UTF8Encoding utf8Encoding = new(false);
                byte[] textBytes = utf8Encoding.GetBytes(text);

                using (FileStream fileStream = new(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    fileStream.Write(textBytes, 0, textBytes.Length);
                    fileStream.Flush(flushToDisk: true);
                }

                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Replace(temporaryPath, path, null);
                }
                else
                {
                    System.IO.File.Move(temporaryPath, path);
                }

                return true;
            }
            catch (IOException)
            {
                DeleteTemporary();
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                DeleteTemporary();
                return false;
            }
        }
    }
}