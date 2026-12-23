using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using System;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// One running job. Disposing it ends whatever of it still runs.
    /// </summary>
    public interface INodeWorker : IDisposable
    {
        /// <summary>
        /// Occurs when the job reports progress, log lines or a checkpoint. It is raised on any thread.
        /// </summary>
        event EventHandler<NodeWorkerReport>? Reported;

        /// <summary>
        /// Gets whether the signed manifest lets the job run on battery. It can only forbid (08 §5.1).
        /// </summary>
        bool AllowOnBattery { get; }

        /// <summary>
        /// Gets the task that ends when the job ends, with how it ended.
        /// </summary>
        Task<NodeWorkerOutcome> Completion { get; }

        /// <summary>
        /// Gets whether the job has given its result and only its outputs are still taken. Nothing of it runs anymore, so there is little to gain by stopping it.
        /// </summary>
        bool IsCollecting { get; }

        /// <summary>
        /// Gets the sandbox the job runs in, as Windows applied it.
        /// </summary>
        NodeSandboxMode NodeSandboxMode { get; }

        /// <summary>
        /// Gets whether the job uses the graphics processor.
        /// </summary>
        bool UsesGpu { get; }

        /// <summary>
        /// Asks the job to stop by itself; it may answer with a last checkpoint.
        /// </summary>
        void Cancel();

        /// <summary>
        /// Ends the job at once, whatever its code does.
        /// </summary>
        void Kill();
    }
}
