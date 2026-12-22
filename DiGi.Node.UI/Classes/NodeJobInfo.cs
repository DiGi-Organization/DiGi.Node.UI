using DiGi.Node.Enums;
using System;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// One held job as the window and the tray show it at one moment.
    /// </summary>
    public class NodeJobInfo
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobInfo"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="name">The name of the job.</param>
        /// <param name="current">How many items are done, or null when the job does not count them.</param>
        /// <param name="total">How many items there are, or null when unknown.</param>
        /// <param name="message">The last message of the job, or null.</param>
        /// <param name="maskedEmail">The account of the job, masked, or null when unknown.</param>
        /// <param name="isShared">Whether the job belongs to an account other than the owner of this machine.</param>
        /// <param name="canHandBack">Whether the job can be given back to the queue.</param>
        /// <param name="isOffline">Whether the last report of the job did not get through.</param>
        /// <param name="isStopping">Whether the job is being stopped.</param>
        public NodeJobInfo(
            Guid jobId,
            string name,
            long? current,
            long? total,
            string? message,
            string? maskedEmail,
            bool isShared,
            bool canHandBack,
            bool isOffline,
            bool isStopping)
        {
            JobId = jobId;
            Name = name;
            Current = current;
            Total = total;
            Message = message;
            MaskedEmail = maskedEmail;
            IsShared = isShared;
            CanHandBack = canHandBack;
            IsOffline = isOffline;
            IsStopping = isStopping;
        }

        /// <summary>
        /// Gets whether the job can be given back to the queue: its package may be restarted and it is not being stopped.
        /// </summary>
        public bool CanHandBack { get; }

        /// <summary>
        /// Gets how many items are done, or null when the job does not count them.
        /// </summary>
        public long? Current { get; }

        /// <summary>
        /// Gets a value indicating whether the share of the work done is unknown.
        /// </summary>
        public bool IsIndeterminate => Percent is null;

        /// <summary>
        /// Gets a value indicating whether the job is held but has no worker now: it was interrupted and continues later.
        /// </summary>
        public bool IsInterrupted { get; init; }

        /// <summary>
        /// Gets a value indicating whether the last report of the job did not get through.
        /// </summary>
        public bool IsOffline { get; }

        /// <summary>
        /// Gets a value indicating whether the job belongs to an account other than the owner of this machine.
        /// </summary>
        public bool IsShared { get; }

        /// <summary>
        /// Gets a value indicating whether the job is being stopped.
        /// </summary>
        public bool IsStopping { get; }

        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId { get; }

        /// <summary>
        /// Gets the account of the job, masked, or null when unknown.
        /// </summary>
        public string? MaskedEmail { get; }

        /// <summary>
        /// Gets the last message of the job, or null.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Gets the sandbox the job runs in, or Undefined before its worker started.
        /// </summary>
        public NodeSandboxMode NodeSandboxMode { get; init; }

        /// <summary>
        /// Gets how long an offline job goes on before the server can no longer take it back, or null while it is not offline.
        /// </summary>
        public TimeSpan? TimeLeft { get; init; }

        /// <summary>
        /// Gets the name of the job.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the account line of a job of another account, or null for a job of the owner.
        /// </summary>
        public string? OwnerText => IsShared ? string.IsNullOrWhiteSpace(MaskedEmail) ? "for another account (shared)" : "for " + MaskedEmail + " (shared)" : null;

        /// <summary>
        /// Gets the share of the work done from 0 to 100, or null when unknown.
        /// </summary>
        public int? Percent => Current is long current && Total is long total && total > 0 ? (int)Math.Clamp(current * 100.0 / total, 0, 100) : null;

        /// <summary>
        /// Gets the share of the work done for a progress bar; 0 when unknown.
        /// </summary>
        public double PercentValue => Percent ?? 0;

        /// <summary>
        /// Gets the counted progress as text, empty when the job does not count.
        /// </summary>
        public string ProgressText => Query.ProgressText(Current, Total);

        /// <summary>
        /// Gets what to say under the progress bar, or null.
        /// </summary>
        public string? StatusText
        {
            get
            {
                if (IsStopping)
                {
                    return "Stopping\u2026";
                }

                return IsOffline ? string.Concat("Offline \u2014 the job continues and reports when the connection is back", TimeLeft is null ? string.Empty : string.Concat(" (", Query.TimeLeftText(TimeLeft), ")"), ".") : Message;
            }
        }

        /// <summary>
        /// Gets the total number of items, or null when unknown.
        /// </summary>
        public long? Total { get; }
    }
}
