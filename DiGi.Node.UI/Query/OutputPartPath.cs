using System.Globalization;
using System.IO;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets where a part of an output waits for its upload. The files are numbered, because a name the package gives may be one Windows keeps for a device.
        /// </summary>
        /// <param name="directory">The folder of the job in the outbox.</param>
        /// <param name="index">The place of the output in the outbox entry, from 0.</param>
        /// <param name="number">The number of the part, from 1, as the server counts.</param>
        /// <returns>The path.</returns>
        public static string OutputPartPath(string directory, int index, int number)
        {
            return Path.Combine(directory, string.Concat(index.ToString(CultureInfo.InvariantCulture), ".", number.ToString(CultureInfo.InvariantCulture), ".gz"));
        }
    }
}
