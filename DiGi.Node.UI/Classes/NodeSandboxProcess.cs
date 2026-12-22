using DiGi.Node.Enums;
using System;
using System.IO.Pipes;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A process in a sandbox, created suspended, with its three pipes.
    /// </summary>
    internal sealed class NodeSandboxProcess : IDisposable
    {
        private readonly SafeNativeHandle safeNativeHandle_Thread;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSandboxProcess"/> class.
        /// </summary>
        /// <param name="processId">The number of the process.</param>
        /// <param name="safeNativeHandle">The process.</param>
        /// <param name="safeNativeHandle_Thread">Its first thread.</param>
        /// <param name="input">What the process reads.</param>
        /// <param name="output">What the process writes.</param>
        /// <param name="error">What the process writes for diagnostics.</param>
        public NodeSandboxProcess(uint processId, SafeNativeHandle safeNativeHandle, SafeNativeHandle safeNativeHandle_Thread, AnonymousPipeServerStream input, AnonymousPipeServerStream output, AnonymousPipeServerStream error)
        {
            ProcessId = (int)processId;
            Handle = safeNativeHandle;
            this.safeNativeHandle_Thread = safeNativeHandle_Thread;
            Input = input;
            Output = output;
            Error = error;
        }

        /// <summary>
        /// Gets what the process writes for diagnostics.
        /// </summary>
        public AnonymousPipeServerStream Error { get; }

        /// <summary>
        /// Gets the exit code, or null when Windows does not tell. It means something only after the end.
        /// </summary>
        public uint? ExitCode => NativeMethods.GetExitCodeProcess(Handle, out uint exitCode) != 0 ? exitCode : null;

        /// <summary>
        /// Gets the process.
        /// </summary>
        public SafeNativeHandle Handle { get; }

        /// <summary>
        /// Gets what the process reads.
        /// </summary>
        public AnonymousPipeServerStream Input { get; }

        /// <summary>
        /// Gets what the process writes.
        /// </summary>
        public AnonymousPipeServerStream Output { get; }

        /// <summary>
        /// Gets the number of the process.
        /// </summary>
        public int ProcessId { get; }

        /// <summary>
        /// Gets the sandbox Windows really gave the process.
        /// </summary>
        public NodeSandboxMode NodeSandboxMode
        {
            get
            {
                int isOpen = NativeMethods.OpenProcessToken(Handle, NativeMethods.TokenQuery, out SafeNativeHandle safeNativeHandle_Token);
                using (safeNativeHandle_Token)
                {
                    return isOpen == 0 ? NodeSandboxMode.Undefined : (NodeSandboxMode)SandboxToken.Sandbox(safeNativeHandle_Token.DangerousGetHandle());
                }
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            Input.Dispose();
            Output.Dispose();
            Error.Dispose();
            safeNativeHandle_Thread.Dispose();
            Handle.Dispose();
        }

        /// <summary>
        /// Lets the process run.
        /// </summary>
        /// <returns>True on success.</returns>
        public bool TryResume()
        {
            return NativeMethods.ResumeThread(safeNativeHandle_Thread) != uint.MaxValue;
        }

        /// <summary>
        /// Ends the process at once.
        /// </summary>
        public void Terminate()
        {
            NativeMethods.TerminateProcess(Handle, 1);
        }

        /// <summary>
        /// Waits for the end of the process.
        /// </summary>
        /// <param name="timeSpan">The longest wait.</param>
        /// <returns>True when it ended.</returns>
        public bool WaitForExit(TimeSpan timeSpan)
        {
            return NativeMethods.WaitForSingleObject(Handle, (uint)timeSpan.TotalMilliseconds) == 0;
        }
    }
}
