using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the command line of the program that started this one. The installer does not say whether it runs silently, but its own command line does (09 §7).
        /// </summary>
        /// <returns>The command line, or null when that program has ended or Windows does not tell.</returns>
        internal static unsafe string? ParentCommandLine()
        {
            const int processBasicInformation = 0;
            const int processCommandLineInformation = 60;
            const uint processQueryLimitedInformation = 0x1000;

            // PROCESS_BASIC_INFORMATION is six values as wide as a pointer; the last one is the id of the parent.
            nint* information = stackalloc nint[6];
            if (NativeMethods.NtQueryInformationProcess(-1, processBasicInformation, information, (uint)(6 * sizeof(nint)), out _) < 0)
            {
                return null;
            }

            using SafeNativeHandle safeNativeHandle = NativeMethods.OpenProcess(processQueryLimitedInformation, 0, (uint)information[5]);
            if (safeNativeHandle.IsInvalid)
            {
                return null;
            }

            // A UNICODE_STRING followed by its text: 32767 characters are the longest command line of Windows.
            byte[] buffer = new byte[70000];
            fixed (byte* pointer = buffer)
            {
                if (NativeMethods.NtQueryInformationProcess(safeNativeHandle.DangerousGetHandle(), processCommandLineInformation, pointer, (uint)buffer.Length, out _) < 0)
                {
                    return null;
                }

                ushort length = *(ushort*)pointer;
                char* text = *(char**)(pointer + sizeof(nint));
                return text is null ? null : new string(text, 0, length / sizeof(char));
            }
        }
    }
}
