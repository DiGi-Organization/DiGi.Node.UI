using Microsoft.Win32;
using System;
using System.IO;
using System.Security;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the kind of installation Windows names, for example "Client" or "Server".
        /// </summary>
        /// <returns>The kind, or null when it cannot be read.</returns>
        public static string? InstallationType()
        {
            try
            {
                using RegistryKey registryKey_Machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                using RegistryKey? registryKey = registryKey_Machine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");

                return registryKey?.GetValue("InstallationType") as string;
            }
            catch (Exception exception) when (exception is SecurityException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
