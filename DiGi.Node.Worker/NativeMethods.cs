using System;
using System.Runtime.InteropServices;

namespace DiGi.Node.Worker
{
    /// <summary>
    /// The Windows functions of the worker.
    /// </summary>
    internal static class NativeMethods
    {
        internal const int StandardInput = -10;

        internal const int StandardOutput = -11;

        internal const int StandardError = -12;

        // GetCurrentProcessToken: a fixed value that needs no opening and no closing.
        internal const int CurrentProcessToken = -4;

        [DllImport("kernel32.dll")]
        internal static extern IntPtr GetStdHandle(int standardHandle);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetStdHandle(int standardHandle, IntPtr handle);
    }
}
