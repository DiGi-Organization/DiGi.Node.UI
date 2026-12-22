using System.Text;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the start of a text that fits a number of bytes in UTF-8, without cutting a character in two.
        /// </summary>
        /// <param name="text">The text, or null.</param>
        /// <param name="bytes">The most bytes the result may take.</param>
        /// <returns>The text itself when it fits, else its start; null without a text.</returns>
        public static string? TruncatedUtf8(string? text, int bytes)
        {
            if (text is null || Encoding.UTF8.GetByteCount(text) <= bytes)
            {
                return text;
            }

            int count = 0;
            int length = 0;
            foreach (Rune rune in text.EnumerateRunes())
            {
                if (count + rune.Utf8SequenceLength > bytes)
                {
                    break;
                }

                count += rune.Utf8SequenceLength;
                length += rune.Utf16SequenceLength;
            }

            return text[..length];
        }
    }
}
