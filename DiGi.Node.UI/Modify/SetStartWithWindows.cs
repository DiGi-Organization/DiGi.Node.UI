using Microsoft.Win32;
using System;
using System.IO;
using System.Security;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Adds or removes the entry that starts the application when Windows starts; the entry lives under HKEY_CURRENT_USER in the sub key <paramref name="subKeyName"/>.
        /// </summary>
        /// <param name="startWithWindows">true to add the entry, false to remove it.</param>
        /// <param name="path">The full path of the executable that is started.</param>
        /// <param name="subKeyName">The name of the sub key of HKEY_CURRENT_USER, e.g. the Windows Run key; tests use their own key.</param>
        /// <param name="valueName">The name of the value under the sub key.</param>
        /// <returns>true when the value was added or removed, false when the given names are null or white space, when there is no command or when the registry refused the change.</returns>
        public static bool SetStartWithWindows(bool startWithWindows, string? path, string? subKeyName, string? valueName)
        {
            if (string.IsNullOrWhiteSpace(subKeyName) || string.IsNullOrWhiteSpace(valueName))
            {
                return false;
            }

            try
            {
                if (startWithWindows)
                {
                    string? command = Query.RunCommand(path);

                    if (command is null)
                    {
                        return false;
                    }

                    using (RegistryKey? registryKey = Registry.CurrentUser.CreateSubKey(subKeyName))
                    {
                        if (registryKey is null)
                        {
                            return false;
                        }

                        registryKey.SetValue(valueName, command, RegistryValueKind.String);
                    }

                    return true;
                }

                using (RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey(subKeyName, writable: true))
                {
                    if (registryKey is null)
                    {
                        return true;
                    }

                    registryKey.DeleteValue(valueName, throwOnMissingValue: false);
                }

                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or SecurityException)
            {
                return false;
            }
        }
    }
}