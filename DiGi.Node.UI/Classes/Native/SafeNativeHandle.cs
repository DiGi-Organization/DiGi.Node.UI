using Microsoft.Win32.SafeHandles;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A handle of Windows that is closed exactly once.
    /// </summary>
    internal sealed class SafeNativeHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SafeNativeHandle"/> class without a handle.
        /// </summary>
        public SafeNativeHandle()
            : base(true)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SafeNativeHandle"/> class.
        /// </summary>
        /// <param name="value">The handle to own.</param>
        public SafeNativeHandle(nint value)
            : base(true)
        {
            SetHandle(value);
        }

        /// <inheritdoc/>
        protected override bool ReleaseHandle()
        {
            return NativeMethods.CloseHandle(handle) != 0;
        }
    }
}
