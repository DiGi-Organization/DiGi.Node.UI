using DiGi.Node.Enums;
using System;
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
        /// Gets the id of a stored artifact: the hash of its kind and its uncompressed content (18 §4.1). The types inside are not looked at.
        /// </summary>
        /// <param name="stream">The gzip file from its current position, which is left open. A failure to read it is thrown.</param>
        /// <param name="nodeArtifactKind">What the artifact holds.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The id in lowercase hexadecimal, or null when the kind is unknown, the file cannot be unpacked or its content is larger than allowed.</returns>
        internal static async Task<string?> ArtifactSha256Async(Stream? stream, NodeArtifactKind nodeArtifactKind, CancellationToken cancellationToken = default)
        {
            if (stream is null || nodeArtifactKind is not (NodeArtifactKind.Object or NodeArtifactKind.File))
            {
                return null;
            }

            using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            incrementalHash.AppendData(nodeArtifactKind == NodeArtifactKind.Object ? "digi-object\n"u8 : "digi-file\n"u8);
            try
            {
                GZipStream gZipStream = new(stream, CompressionMode.Decompress, true);
                await using (gZipStream.ConfigureAwait(false))
                {
                    byte[] bytes = new byte[128 * 1024];
                    long length = 0;
                    while (true)
                    {
                        int count = await gZipStream.ReadAsync(bytes, cancellationToken).ConfigureAwait(false);
                        if (count == 0)
                        {
                            break;
                        }

                        length += count;
                        if (length > DiGi.Node.Constants.Limit.ArtifactContentBytes)
                        {
                            return null;
                        }

                        incrementalHash.AppendData(bytes, 0, count);
                    }
                }
            }
            catch (InvalidDataException)
            {
                return null;
            }

            return System.Convert.ToHexStringLower(incrementalHash.GetHashAndReset());
        }
    }
}
