using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the reason why a full package on this computer is not the released one (09 §4.1): it must hold exactly the files of the signed index, each with its size and SHA-256, and nothing else. The package itself has no hash to compare, because one rebuilt from a delta is another ZIP.
        /// </summary>
        /// <param name="path">The package.</param>
        /// <param name="packageFiles">The files of the signed index.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The reason, or null when the package is the released one.</returns>
        public static async Task<string?> ReleasePackageRejectionMessageAsync(string path, IEnumerable<PackageFile>? packageFiles, CancellationToken cancellationToken = default)
        {
            Dictionary<string, PackageFile> dictionary = new(StringComparer.Ordinal);
            foreach (PackageFile packageFile in packageFiles ?? [])
            {
                if (packageFile.Path is null || !dictionary.TryAdd(packageFile.Path, packageFile))
                {
                    return "The index lists a file without a path or twice";
                }
            }

            if (dictionary.Count == 0)
            {
                return "The index lists no files";
            }

            try
            {
                FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                await using (fileStream.ConfigureAwait(false))
                {
                    using ZipArchive zipArchive = new(fileStream, ZipArchiveMode.Read);
                    byte[] bytes = new byte[128 * 1024];
                    foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.Entries)
                    {
                        // Each file is taken out once it was seen, so a second one of the same name is one too many.
                        if (!dictionary.Remove(zipArchiveEntry.FullName, out PackageFile? packageFile))
                        {
                            return "The package holds a file that is not in the index: " + zipArchiveEntry.FullName;
                        }

                        using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                        long size = 0;
                        Stream stream = await zipArchiveEntry.OpenAsync(cancellationToken).ConfigureAwait(false);
                        await using (stream.ConfigureAwait(false))
                        {
                            int count;

                            // What is written in the ZIP about the size is not trusted: reading ends with the first byte too many.
                            while (size <= packageFile.Size && (count = await stream.ReadAsync(bytes, cancellationToken).ConfigureAwait(false)) > 0)
                            {
                                incrementalHash.AppendData(bytes, 0, count);
                                size += count;
                            }
                        }

                        if (size != packageFile.Size || !string.Equals(System.Convert.ToHexStringLower(incrementalHash.GetHashAndReset()), packageFile.Sha256, StringComparison.Ordinal))
                        {
                            return "The package holds another file than the index: " + zipArchiveEntry.FullName;
                        }
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException or NotSupportedException)
            {
                return string.Concat("The package cannot be read (", exception.GetType().Name, ")");
            }

            return dictionary.Count == 0 ? null : "The package misses files of the index";
        }
    }
}
