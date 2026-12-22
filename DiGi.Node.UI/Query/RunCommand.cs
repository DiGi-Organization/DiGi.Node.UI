using DiGi.Node.UI.Constants;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the command of the Run entry: the quoted path of the executable followed by the argument that keeps the window closed.
        /// </summary>
        /// <param name="path">The full path of the executable.</param>
        /// <returns>The command, or null when <paramref name="path"/> is null or white space.</returns>
        public static string? RunCommand(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            return "\"" + path + "\" " + Argument.Autostart;
        }
    }
}
