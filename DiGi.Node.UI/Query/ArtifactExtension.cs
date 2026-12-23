using System;
using System.IO;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the extension the stored copy of an artifact gets from its file name. The name comes from another user, so nothing else of it is ever used for a path.
        /// </summary>
        /// <param name="fileName">The file name of the artifact, or null.</param>
        /// <returns>The extension with its dot, in lowercase, when it is 1 to 8 ASCII letters or digits; else an empty text.</returns>
        public static string ArtifactExtension(string? fileName)
        {
            string extension = Path.GetExtension(fileName) ?? string.Empty;
            return extension.Length is >= 2 and <= 9 && extension.Skip(1).All(char.IsAsciiLetterOrDigit) ? extension.ToLowerInvariant() : string.Empty;
        }
    }
}
