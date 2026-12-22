using DiGi.Node.UI.Constants;
using System;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the name of the key that takes the place of another one: <c>DiGi.Node-&lt;nodeId&gt;-&lt;n&gt;</c>, with the number of the current name raised by one.
        /// </summary>
        /// <param name="keyName">The name of the current key; a name without a number counts as number 1.</param>
        /// <param name="nodeId">The id of the machine.</param>
        /// <returns>The name of the next key.</returns>
        public static string NextNodeKeyName(string? keyName, Guid nodeId)
        {
            int number = 1;

            int index = keyName?.LastIndexOf('-') ?? -1;
            if (index >= 0 && int.TryParse(keyName.AsSpan(index + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int number_Current) && number_Current < int.MaxValue)
            {
                number = number_Current;
            }

            return string.Format(CultureInfo.InvariantCulture, "{0}{1:D}-{2}", KeyName.Prefix, nodeId, number + 1);
        }
    }
}
