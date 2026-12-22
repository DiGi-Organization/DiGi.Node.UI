using System;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What the tray asks of Windows while a job runs: that idle sleep is held off and that the session does not end without saying why (16 §6.3).
    /// <para>Both are requests of the calling thread, so every member is called from the thread that owns the window.</para>
    /// </summary>
    public class NodePowerRequest : IDisposable
    {
        private const uint ContinuousState = 0x80000000;

        private const uint SystemRequiredState = 0x00000001;

        private readonly IntPtr windowHandle;

        private string? blockReason;

        private bool isKeptAwake;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePowerRequest"/> class.
        /// </summary>
        /// <param name="windowHandle">The window that shows the reason when the session ends.</param>
        public NodePowerRequest(IntPtr windowHandle)
        {
            this.windowHandle = windowHandle;
        }

        /// <summary>
        /// Says why the session should not end yet, or takes the reason back.
        /// </summary>
        /// <param name="reason">The text Windows shows, or null.</param>
        public void BlockShutdown(string? reason)
        {
            if (reason == blockReason)
            {
                return;
            }

            // A reason is replaced by taking it back first.
            if (blockReason is not null)
            {
                ShutdownBlockReasonDestroy(windowHandle);
            }

            blockReason = reason is not null && ShutdownBlockReasonCreate(windowHandle, reason) ? reason : null;
        }

        /// <summary>
        /// Takes both requests back.
        /// </summary>
        public void Dispose()
        {
            KeepAwake(false);
            BlockShutdown(null);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Holds idle sleep off, or lets the computer sleep again. A closed lid and a chosen sleep are not held off.
        /// </summary>
        /// <param name="value">Whether idle sleep is held off.</param>
        public void KeepAwake(bool value)
        {
            if (value == isKeptAwake)
            {
                return;
            }

            isKeptAwake = value;
            _ = SetThreadExecutionState(value ? ContinuousState | SystemRequiredState : ContinuousState);
        }

        [DllImport("kernel32.dll")]
        private static extern uint SetThreadExecutionState(uint esFlags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShutdownBlockReasonCreate(IntPtr hWnd, string pwszReason);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShutdownBlockReasonDestroy(IntPtr hWnd);
    }
}
