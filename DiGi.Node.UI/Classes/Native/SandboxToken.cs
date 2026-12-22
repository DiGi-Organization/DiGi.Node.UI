using System;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Reads from the token of a process which sandbox Windows really gave it. The worker compiles this file too.
    /// </summary>
    internal static class SandboxToken
    {
        private const int TokenIsAppContainer = 29;

        private const int TokenSecurityAttributes = 39;

        // Windows 11 answers the documented question for LPAC (class 46) with an error; it marks the token with this attribute.
        private const string LpacAttribute = "WIN://NOALLAPPPKG";

        /// <summary>
        /// Gets the sandbox of a token, as the number the manifest uses: 1 for a plain AppContainer, 2 for LPAC, 0 for none or when Windows does not tell.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>The number of the sandbox.</returns>
        internal static int Sandbox(nint token)
        {
            nint buffer = Marshal.AllocHGlobal(sizeof(uint));
            try
            {
                if (!GetTokenInformation(token, TokenIsAppContainer, buffer, sizeof(uint), out _) || Marshal.ReadInt32(buffer) == 0)
                {
                    return 0;
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }

            GetTokenInformation(token, TokenSecurityAttributes, 0, 0, out uint length);
            if (length == 0)
            {
                return 0;
            }

            buffer = Marshal.AllocHGlobal((nint)length);
            try
            {
                if (!GetTokenInformation(token, TokenSecurityAttributes, buffer, length, out _))
                {
                    return 0;
                }

                // Version (2), Reserved (2), Count (4), pointer to the attributes; each of them: Name (UNICODE_STRING, 16),
                // Type (2), Reserved (2), Flags (4), ValueCount (4), padding (4), pointer to the values.
                const int size_Attribute = 40;
                int count = Marshal.ReadInt32(buffer, 4);
                nint attributes = Marshal.ReadIntPtr(buffer, 8);
                for (int i = 0; i < count; i++)
                {
                    nint attribute = attributes + (i * size_Attribute);
                    string name = Marshal.PtrToStringUni(Marshal.ReadIntPtr(attribute, 8), (ushort)Marshal.ReadInt16(attribute) / sizeof(char));
                    if (string.Equals(name, LpacAttribute, StringComparison.OrdinalIgnoreCase))
                    {
                        return 2;
                    }
                }

                return 1;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetTokenInformation(nint token, int informationClass, nint information, uint length, out uint returnLength);
    }
}
