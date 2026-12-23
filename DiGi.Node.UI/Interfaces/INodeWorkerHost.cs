using DiGi.Node.Classes;
using DiGi.Node.UI.Classes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// The part that runs packages in the sandbox. The tray decides which job runs and reports it; the host gets the package, checks it and starts the worker.
    /// </summary>
    public interface INodeWorkerHost
    {
        /// <summary>
        /// Gets the version of the runtime contract a package can use, or null when unknown.
        /// </summary>
        int? RuntimeApi { get; }

        /// <summary>
        /// Gets the result of the last sandbox self-check: null before one ran. Only true lets the tray claim a job.
        /// </summary>
        bool? SandboxOk { get; }

        /// <summary>
        /// Gets the version of the worker, or null when unknown.
        /// </summary>
        string? WorkerVersion { get; }

        /// <summary>
        /// Gets or sets the score of this computer on one thread, or null. It goes out with the measures of every job started from now on.
        /// </summary>
        int? SpeedSingle { get; set; }

        /// <summary>
        /// Measures the speed of the computer in the sandbox, within the processor share of the jobs (04 §3.2). It takes about 5 seconds.
        /// </summary>
        /// <param name="threads">The number of threads jobs may use.</param>
        /// <param name="cancellationToken">The token that ends the measurement at once.</param>
        /// <returns>A task with the scores, without a time, or null when there is no valid score or it was cancelled. It ends after the processors are free again.</returns>
        Task<BenchmarkSpecification?> MeasureAsync(int threads, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks that the sandbox stops what it has to stop, and sets <see cref="SandboxOk"/> (07 §4.3). Called after the leftover profiles are deleted and before any job is claimed, and again later while the answer is not true.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the check.</param>
        /// <returns>A task that ends with the check.</returns>
        Task CheckSandboxAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes the sandbox profiles (DiGi.Node.Worker.*) that workers of an earlier run left behind. Called once, before any worker starts (08 §8).
        /// </summary>
        void DeleteLeftoverProfiles();

        /// <summary>
        /// Deletes cached packages and input files that nobody used for a long time or that have no room (08 §8). Called at the start and once a day.
        /// </summary>
        void Sweep();

        /// <summary>
        /// Gets the package of a claimed job and its inputs ready to run: downloaded, verified and unpacked.
        /// </summary>
        /// <param name="nodeJobClaimResult">The claimed job.</param>
        /// <param name="jobDirectory">The folder of the job.</param>
        /// <param name="nodeJobToken">The newest token of the job, which the inputs are downloaded with.</param>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>null when the job can start, else how the job ends without having run, for example a rejected package.</returns>
        Task<NodeWorkerOutcome?> PrepareAsync(NodeJobClaimResult nodeJobClaimResult, string jobDirectory, NodeJobToken nodeJobToken, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sets the processor share of all jobs together, now and for later jobs. What one job leaves unused, another one can use (06 §3.2).
        /// </summary>
        /// <param name="cpuPercent">The share of the whole machine, 1 to 100.</param>
        void SetCpuPercent(int cpuPercent);

        /// <summary>
        /// Starts a worker for a prepared job inside its limits.
        /// </summary>
        /// <param name="nodeJobClaimResult">The claimed job.</param>
        /// <param name="jobDirectory">The folder of the job.</param>
        /// <param name="checkpointJson">The checkpoint to continue from, or null to start from the beginning.</param>
        /// <param name="cancellationToken">The token that cancels the start.</param>
        /// <returns>The running worker, or null when it could not be started.</returns>
        Task<INodeWorker?> StartAsync(NodeJobClaimResult nodeJobClaimResult, string jobDirectory, string? checkpointJson, CancellationToken cancellationToken = default);
    }
}
