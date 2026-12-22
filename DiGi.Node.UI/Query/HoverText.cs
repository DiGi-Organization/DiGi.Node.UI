namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the tooltip of the tray icon, the name followed by the state text, shortened to the Windows limit of 127 characters.
        /// </summary>
        /// <param name="name">The name shown before the state; when it is null or white space it is omitted.</param>
        /// <param name="nodeTrayState">The state of this machine as the tray icon shows it.</param>
        /// <returns>The tooltip text, never longer than 127 characters; the name is shortened with a single ellipsis when needed.</returns>
        public static string HoverText(string? name, Enums.NodeTrayState nodeTrayState)
        {
            const int maxLength = 127;

            string stateText = StateText(nodeTrayState);

            if (string.IsNullOrWhiteSpace(name))
            {
                return stateText;
            }

            string suffix = " \u2014 " + stateText;

            if (name.Length + suffix.Length <= maxLength)
            {
                return name + suffix;
            }

            int nameLength = maxLength - suffix.Length - 1;

            if (nameLength < 0)
            {
                nameLength = 0;
            }

            if (nameLength > 0 && char.IsHighSurrogate(name[nameLength - 1]))
            {
                nameLength--;
            }

            return string.Concat(name.AsSpan(0, nameLength), "\u2026", suffix);
        }
    }
}