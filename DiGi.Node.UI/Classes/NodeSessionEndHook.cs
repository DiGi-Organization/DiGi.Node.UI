using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Takes the end of the Windows session over from WPF, which ends the process already at the question, also when another application then keeps Windows running. The question is answered with yes and nothing else happens; only the confirmed end is passed on.
    /// </summary>
    public class NodeSessionEndHook : IDisposable
    {
        private const int Index_WindowProcedure = -4;
        private const uint Message_EndSession = 0x0016;
        private const uint Message_QueryEndSession = 0x0011;

        private readonly Action action_Ended;

        // Kept, so that the windows do not call a delegate that was collected.
        private readonly WindowProcedure windowProcedure;

        private readonly Dictionary<IntPtr, IntPtr> windowProcedures = [];

        private bool isEnded;

        /// <summary>
        /// Takes the windows of the calling thread over, so it is created on the thread of the application once it runs.
        /// </summary>
        /// <param name="action_Ended">What to do when the session does end; the process is ended by Windows after it returns.</param>
        public NodeSessionEndHook(Action action_Ended)
        {
            this.action_Ended = action_Ended;
            windowProcedure = OnMessage;

            EnumThreadWindows(GetCurrentThreadId(), OnWindow, IntPtr.Zero);
        }

        private delegate bool WindowEnumeration(IntPtr windowHandle, IntPtr parameter);

        private delegate IntPtr WindowProcedure(IntPtr windowHandle, uint message, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Gives the windows their own procedures back.
        /// </summary>
        public void Dispose()
        {
            foreach (KeyValuePair<IntPtr, IntPtr> keyValuePair in windowProcedures)
            {
                SetWindowLongPtr(keyValuePair.Key, Index_WindowProcedure, keyValuePair.Value);
            }

            windowProcedures.Clear();
            GC.SuppressFinalize(this);
        }

        [DllImport("user32.dll", EntryPoint = "CallWindowProcW")]
        private static extern IntPtr CallWindowProc(IntPtr windowProcedure, IntPtr windowHandle, uint message, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumThreadWindows(uint threadId, WindowEnumeration windowEnumeration, IntPtr parameter);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        private static extern IntPtr GetWindowLongPtr(IntPtr windowHandle, int index);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr(IntPtr windowHandle, int index, IntPtr value);

        private IntPtr OnMessage(IntPtr windowHandle, uint message, IntPtr wParam, IntPtr lParam)
        {
            if (message == Message_QueryEndSession)
            {
                return 1;
            }

            // Every window hears the end; it is acted on once.
            if (message == Message_EndSession && wParam != IntPtr.Zero && !isEnded)
            {
                isEnded = true;
                action_Ended();
            }

            return windowProcedures.TryGetValue(windowHandle, out IntPtr windowProcedure_Previous) ? CallWindowProc(windowProcedure_Previous, windowHandle, message, wParam, lParam) : IntPtr.Zero;
        }

        private bool OnWindow(IntPtr windowHandle, IntPtr parameter)
        {
            // Known before it is replaced, since a message can arrive at once.
            windowProcedures[windowHandle] = GetWindowLongPtr(windowHandle, Index_WindowProcedure);
            SetWindowLongPtr(windowHandle, Index_WindowProcedure, Marshal.GetFunctionPointerForDelegate(windowProcedure));
            return true;
        }
    }
}
