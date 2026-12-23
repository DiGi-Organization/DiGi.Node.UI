using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Gives a new file or folder its final name. A virus scanner or the search index can hold what was just written for a moment, so it is tried several times, 100 ms apart.
        /// </summary>
        /// <param name="path_Source">The file or folder. A file replaces the one with the new name; a folder needs a free name.</param>
        /// <param name="path_Target">The new name on the same disk.</param>
        /// <param name="tries">How often it is tried. The error of the last try is thrown.</param>
        /// <param name="cancellationToken">The token that cancels the wait.</param>
        /// <returns>A task that ends when it has the new name.</returns>
        internal static async Task MoveAsync(string path_Source, string path_Target, int tries = 20, CancellationToken cancellationToken = default)
        {
            for (int i = 1; ; i++)
            {
                try
                {
                    if (Directory.Exists(path_Source))
                    {
                        Directory.Move(path_Source, path_Target);
                    }
                    else
                    {
                        File.Move(path_Source, path_Target, true);
                    }

                    return;
                }
                catch (Exception exception) when (i < tries && exception is (IOException or UnauthorizedAccessException) and not (FileNotFoundException or DirectoryNotFoundException))
                {
                    await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                }
            }
        }
    }
}
