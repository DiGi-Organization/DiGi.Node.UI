using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the SHA-256 of a file, read while nobody can write to it.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The hash in lowercase hexadecimal, or null when the file is missing or cannot be read.</returns>
        public static async Task<string?> Sha256Async(string path, CancellationToken cancellationToken = default)
        {
            try
            {
                FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.Asynchronous | FileOptions.SequentialScan);
                await using (fileStream.ConfigureAwait(false))
                {
                    return System.Convert.ToHexStringLower(await SHA256.HashDataAsync(fileStream, cancellationToken).ConfigureAwait(false));
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
