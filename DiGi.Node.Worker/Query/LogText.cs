using System;
using System.Globalization;
using System.Text;

namespace DiGi.Node.Worker
{
    internal static partial class Query
    {
        /// <summary>
        /// Gets a message template with its named placeholders replaced by the values, in order. A placeholder without a value stays as it is.
        /// </summary>
        /// <param name="template">The template, for example "Read {Count} buildings".</param>
        /// <param name="values">The values, or null.</param>
        /// <returns>The text.</returns>
        internal static string LogText(string? template, object?[]? values)
        {
            if (string.IsNullOrEmpty(template) || values is null || values.Length == 0)
            {
                return template ?? string.Empty;
            }

            StringBuilder stringBuilder = new();
            int index = 0;
            int position = 0;
            while (position < template.Length)
            {
                int start = template.IndexOf('{', position);
                int end = start < 0 ? -1 : template.IndexOf('}', start);
                if (end < 0 || index == values.Length)
                {
                    break;
                }

                stringBuilder.Append(template, position, start - position);
                stringBuilder.Append(Convert.ToString(values[index], CultureInfo.InvariantCulture));
                index++;
                position = end + 1;
            }

            return stringBuilder.Append(template, position, template.Length - position).ToString();
        }
    }
}
