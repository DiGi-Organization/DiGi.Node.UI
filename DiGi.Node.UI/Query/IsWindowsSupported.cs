using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether DiGi Node may run on this Windows at all: Windows 11 or newer, 64-bit, not a server edition (09 §6.1).
        /// </summary>
        /// <param name="version">The version of Windows.</param>
        /// <param name="is64BitOperatingSystem">Whether Windows is 64-bit.</param>
        /// <param name="installationType">The kind of installation Windows names, for example "Client" or "Server"; an unknown kind passes.</param>
        /// <returns>true when the tray may start.</returns>
        public static bool IsWindowsSupported(Version? version, bool is64BitOperatingSystem, string? installationType)
        {
            // A server edition has the build numbers of Windows 11 too.
            return is64BitOperatingSystem && version is not null && version >= new Version(10, 0, Constants.WindowsVersion.Windows11Build) && installationType?.StartsWith("Server", StringComparison.OrdinalIgnoreCase) != true;
        }
    }
}
