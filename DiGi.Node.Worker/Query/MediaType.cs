using System;
using System.Collections.Generic;
using System.IO;

namespace DiGi.Node.Worker
{
    internal static partial class Query
    {
        // Only for an output that takes several kinds of files.
        private static readonly Dictionary<string, string> mediaTypes_Extension = new(StringComparer.OrdinalIgnoreCase)
        {
            [".csv"] = "text/csv",
            [".geojson"] = "application/geo+json",
            [".glb"] = "model/gltf-binary",
            [".gltf"] = "model/gltf+json",
            [".htm"] = "text/html",
            [".html"] = "text/html",
            [".jpeg"] = "image/jpeg",
            [".jpg"] = "image/jpeg",
            [".json"] = "application/json",
            [".pdf"] = "application/pdf",
            [".png"] = "image/png",
            [".svg"] = "image/svg+xml",
            [".tif"] = "image/tiff",
            [".tiff"] = "image/tiff",
            [".txt"] = "text/plain",
            [".xml"] = "application/xml",
            [".zip"] = "application/zip",
        };

        /// <summary>
        /// Gets the media type of an output file: the only one the output takes, whatever the file is called, or the one of several that belongs to the ending of its name.
        /// </summary>
        /// <param name="fileName">The name of the file.</param>
        /// <param name="mediaTypes">The media types the output takes.</param>
        /// <returns>The media type as the manifest writes it, or null when none fits.</returns>
        internal static string? MediaType(string? fileName, IReadOnlyList<string> mediaTypes)
        {
            if (mediaTypes.Count == 1)
            {
                return mediaTypes[0];
            }

            if (!mediaTypes_Extension.TryGetValue(Path.GetExtension(fileName) ?? string.Empty, out string? mediaType))
            {
                return null;
            }

            foreach (string result in mediaTypes)
            {
                if (string.Equals(result, mediaType, StringComparison.OrdinalIgnoreCase))
                {
                    return result;
                }
            }

            return null;
        }
    }
}
