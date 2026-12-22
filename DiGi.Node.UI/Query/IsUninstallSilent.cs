using System;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the installer uninstalls silently, from its command line: it carries <c>--silent</c> or <c>-s</c>.
        /// </summary>
        /// <param name="commandLine">The command line of the installer. When it is unknown the uninstall is not silent; its question answers itself, so nothing can hang.</param>
        /// <returns>True when nobody may be asked.</returns>
        public static bool IsUninstallSilent(string? commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return false;
            }

            // The path of the program may hold a space and even such a word; it is quoted then.
            string text = commandLine.Trim();
            int index = text.StartsWith('"') ? text.IndexOf('"', 1) : text.IndexOf(' ', StringComparison.Ordinal);
            return index > 0 && text[(index + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries).Any(x => x is "--silent" or "-s");
        }
    }
}
