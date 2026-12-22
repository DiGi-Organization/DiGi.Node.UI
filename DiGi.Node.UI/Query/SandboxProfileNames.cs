using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        private const string SandboxProfileSubKey = @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppContainer\Mappings";

        /// <summary>
        /// Gets the names of the AppContainer profiles of this user that start with a text.
        /// </summary>
        /// <param name="prefix">The start of the names.</param>
        /// <returns>The names.</returns>
        internal static List<string> SandboxProfileNames(string prefix)
        {
            List<string> result = [];
            try
            {
                using RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey(SandboxProfileSubKey);
                foreach (string name in registryKey?.GetSubKeyNames() ?? [])
                {
                    using RegistryKey? registryKey_Profile = registryKey!.OpenSubKey(name);
                    if (registryKey_Profile?.GetValue("Moniker") is string moniker && moniker.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(moniker);
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or SecurityException)
            {
                Serilog.Modify.Log(exception, "{Type}: the sandbox profiles could not be listed", nameof(SandboxProfileNames));
            }

            return result;
        }
    }
}
