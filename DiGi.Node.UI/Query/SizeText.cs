using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets a size as the user reads it, in MB below 1 GB and else in GB, at least 1 MB.
        /// </summary>
        /// <param name="bytes">The size in bytes.</param>
        /// <returns>The text, for example "1.2 GB".</returns>
        public static string SizeText(long bytes)
        {
            const double mebibyte = 1024 * 1024;
            double megabytes = bytes / mebibyte;

            return megabytes >= 1023.5
                ? string.Format(CultureInfo.InvariantCulture, "{0:0.0} GB", megabytes / 1024)
                : string.Format(CultureInfo.InvariantCulture, "{0:0} MB", megabytes < 1 ? 1 : megabytes);
        }
    }
}
