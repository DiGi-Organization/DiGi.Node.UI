using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the mailto address the operating system opens to write an e-mail: the address must be a plain e-mail address, because it is handed to the shell without further escaping.
        /// </summary>
        /// <param name="address">The e-mail address the server sent; it must be a plain address with exactly one @, at least one character before the @ and a dot after it, and without whitespace, control characters or characters that could end the address or start another part of the command.</param>
        /// <param name="subject">The subject the mail opens with; null counts as an empty subject.</param>
        /// <returns>The address to open, or null when the address is missing or does not pass.</returns>
        public static Uri? MailUri(string? address, string? subject)
        {
            if (string.IsNullOrEmpty(address) || address.Length > 254)
            {
                return null;
            }

            int at = address.IndexOf('@');
            if (at < 1 || at != address.LastIndexOf('@') || address.IndexOf('.', at) < 0)
            {
                return null;
            }

            foreach (char character in address)
            {
                if (char.IsWhiteSpace(character) || char.IsControl(character) || "?&%#\\/,;:<>\"()[]|^{}'`".Contains(character.ToString()))
                {
                    return null;
                }
            }

            // An address such as a@b..c passes the checks above and is still no address: it gives the window that only copies.
            return Uri.TryCreate("mailto:" + address + "?subject=" + Uri.EscapeDataString(subject ?? string.Empty), UriKind.Absolute, out Uri? result) ? result : null;
        }
    }
}