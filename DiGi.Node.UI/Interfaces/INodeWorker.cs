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
        /// Gets the task that ends when the job ends, with how it ended.
        /// </summary>
        Task<NodeWorkerOutcome> Completion { get; }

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

        /// <summary>
        /// Changes the processor share of the job while it runs.
        /// </summary>
        /// <param name="cpuPercent">The share of the whole machine, 1 to 100.</param>
        void SetCpuPercent(int cpuPercent);
    }
}
