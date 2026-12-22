using System.Text.RegularExpressions;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Replaces every secret in the text with "[removed]": tokens starting with digi_node_, digi_job_ or digi_pat_, the token of a Bearer authorization header and JSON web tokens.
        /// </summary>
        /// <param name="text">The text to redact; null passes through.</param>
        /// <returns>The text with every secret replaced by "[removed]", or null when the text is null.</returns>
        public static string? RedactedText(string? text)
        {
            if (text == null)
            {
                return null;
            }

            // The character set of a token: letters, digits and _ - . = + /
            const string tokenCharacters = "A-Za-z0-9_\\-.=+/";

            // A token starting with digi_node_, digi_job_ or digi_pat_ together with all following token characters
            Regex nodeTokenRegex = new($"digi_(?:node|job|pat)_[{tokenCharacters}]*", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
            text = nodeTokenRegex.Replace(text, "[removed]");

            // The token of a Bearer authorization header; the word "Bearer " is kept
            Regex bearerTokenRegex = new($"Bearer[ ]+[{tokenCharacters}]+", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
            text = bearerTokenRegex.Replace(text, "Bearer [removed]");

            // A JSON web token: eyJ followed by token characters with at least two dots
            Regex jsonWebTokenRegex = new($"eyJ[{tokenCharacters}]*\\.[{tokenCharacters}]*\\.[{tokenCharacters}]*", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1));
            text = jsonWebTokenRegex.Replace(text, "[removed]");

            return text;
        }
    }
}