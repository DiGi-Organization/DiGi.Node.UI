using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the display name to save for the text of the Rename box. Surrounding white space is removed; an empty text and the Windows computer name itself both return to the Windows name.
        /// </summary>
        /// <param name="text">The text the user entered.</param>
        /// <returns>The display name, or null when the Windows computer name is to be used. The result is not checked against the rules of <see cref="NodeSettingErrors"/>.</returns>
        public static string? DisplayName(string? text)
        {
            string? displayName = text?.Trim();

            if (string.IsNullOrEmpty(displayName) || string.Equals(displayName, Environment.MachineName, StringComparison.Ordinal))
            {
                return null;
            }

            return displayName;
        }
    }
}
