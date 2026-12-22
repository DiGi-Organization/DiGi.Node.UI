using System;
using System.Diagnostics;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What belongs to the sandbox of one job. A start fills it step by step; disposing it takes back whatever is there, in the order Windows needs.
    /// </summary>
    internal sealed class NodeSandbox : IDisposable
    {
        private static readonly TimeSpan exitTimeout = TimeSpan.FromSeconds(5);

        private int isDisposed;

        /// <summary>
        /// Gets or sets the folder the job may write to.
        /// </summary>
        public string? Directory { get; set; }

        /// <summary>
        /// Gets or sets the Job Object of the job.
        /// </summary>
        public NodeJobObject? NodeJobObject { get; set; }

        /// <summary>
        /// Gets or sets the process.
        /// </summary>
        public NodeSandboxProcess? NodeSandboxProcess { get; set; }

        /// <summary>
        /// Gets or sets the profile.
        /// </summary>
        public NodeSandboxProfile? NodeSandboxProfile { get; set; }

        /// <summary>
        /// Gets or sets what gives the processors and the memory of the job back.
        /// </summary>
        public Action? Release { get; set; }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref isDisposed, 1) != 0)
            {
                return;
            }

            // The process may not be in its job yet. A folder or a profile in use cannot be deleted, so the end is waited for.
            NodeSandboxProcess?.Terminate();
            NodeJobObject?.Terminate();
            NodeSandboxProcess?.WaitForExit(exitTimeout);
            long timestamp = Stopwatch.GetTimestamp();
            while (NodeJobObject?.ActiveProcesses > 0 && Stopwatch.GetElapsedTime(timestamp) < exitTimeout)
            {
                Thread.Sleep(10);
            }

            NodeSandboxProcess?.Dispose();
            NodeJobObject?.Dispose();
            NodeSandboxProfile?.Dispose();
            Modify.TryDeleteDirectory(Directory, 10);
            Release?.Invoke();
        }
    }
}
