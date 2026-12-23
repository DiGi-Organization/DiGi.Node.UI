using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The final transitions the server has not confirmed (16 §6.1): <c>outbox\&lt;jobId&gt;.json</c>, written atomically, and the refused ones in <c>outbox\rejected</c>. The outputs of a finished step lie beside its entry in <c>outbox\&lt;jobId&gt;</c>. They are written first, so a folder without an entry belongs to nothing.
    /// </summary>
    public class NodeOutboxStore
    {
        private readonly string dataDirectory;

        private readonly TimeProvider? timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutboxStore"/> class.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeOutboxStore(string dataDirectory, TimeProvider? timeProvider = null)
        {
            this.dataDirectory = dataDirectory;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Deletes the outputs no entry names: the tray ended while it collected them, and the job runs again. Only for the start, before any job runs.
        /// </summary>
        public void Clean()
        {
            string directory = Path.Combine(dataDirectory, DirectoryName.Outbox);
            if (!Directory.Exists(directory))
            {
                return;
            }

            foreach (string path in Directory.GetDirectories(directory))
            {
                // Other folders are not outputs, such as the one of the refused transitions.
                if (Guid.TryParseExact(Path.GetFileName(path), "D", out Guid jobId) && !Contains(jobId))
                {
                    Modify.TryDeleteDirectory(path);
                }
            }
        }

        /// <summary>
        /// Gets whether a transition of a job waits.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>true when one waits.</returns>
        public bool Contains(Guid jobId)
        {
            return File.Exists(EntryPath(jobId));
        }

        /// <summary>
        /// Deletes the outputs of a job whose result nobody wants.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void DiscardOutputs(Guid jobId)
        {
            Modify.TryDeleteDirectory(OutputDirectory(jobId));
        }

        /// <summary>
        /// Gets the waiting transitions, the oldest first. A file that cannot be read is moved to the refused ones.
        /// </summary>
        /// <returns>The entries.</returns>
        public List<NodeOutboxEntry> Entries()
        {
            List<NodeOutboxEntry> result = [];

            string directory = Path.Combine(dataDirectory, DirectoryName.Outbox);
            if (!Directory.Exists(directory))
            {
                return result;
            }

            foreach (string path in Directory.GetFiles(directory, "*.json"))
            {
                try
                {
                    if (JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                    {
                        NodeOutboxEntry nodeOutboxEntry = new(jsonObject);
                        if (nodeOutboxEntry.JobId != Guid.Empty)
                        {
                            result.Add(nodeOutboxEntry);
                            continue;
                        }
                    }

                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: an outbox file is damaged and is set aside", nameof(NodeOutboxStore));
                    Move(path);
                }
                catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException)
                {
                    Serilog.Modify.Log(exception, "{Type}: an outbox file is damaged and is set aside", nameof(NodeOutboxStore));
                    Move(path);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // Read again with the next round.
                    Serilog.Modify.Log(exception, "{Type}: an outbox file could not be read", nameof(NodeOutboxStore));
                }
            }

            result.Sort((x, y) => x.CreatedAt.CompareTo(y.CreatedAt));

            return result;
        }

        /// <summary>
        /// Gets the size of the outputs that wait for their upload. Refused ones and those without an entry are not counted: they only wait to be deleted.
        /// </summary>
        /// <returns>The bytes on the disk.</returns>
        public long OutputBytes()
        {
            long result = 0;
            try
            {
                DirectoryInfo directoryInfo = new(Path.Combine(dataDirectory, DirectoryName.Outbox));
                if (!directoryInfo.Exists)
                {
                    return result;
                }

                foreach (DirectoryInfo directoryInfo_Job in directoryInfo.EnumerateDirectories())
                {
                    if (Guid.TryParseExact(directoryInfo_Job.Name, "D", out Guid jobId) && Contains(jobId))
                    {
                        result += directoryInfo_Job.EnumerateFiles().Sum(x => x.Length);
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // A folder that is deleted meanwhile; the next look counts again.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Debug, "{Type}: the waiting outputs could not be counted ({Error})", nameof(NodeOutboxStore), exception.GetType().Name);
            }

            return result;
        }

        /// <summary>
        /// Gets the folder with the outputs of a job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>The path; the folder exists only for a step with outputs.</returns>
        public string OutputDirectory(Guid jobId)
        {
            return Path.Combine(dataDirectory, DirectoryName.Outbox, jobId.ToString("D", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Keeps a refused transition and its outputs for diagnostics, away from the waiting ones.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void Reject(Guid jobId)
        {
            Move(EntryPath(jobId));
        }

        /// <summary>
        /// Removes a transition the server accepted, and its outputs.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void Remove(Guid jobId)
        {
            try
            {
                File.Delete(EntryPath(jobId));
                DiscardOutputs(jobId);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // The server answers a repeat with 200, so a file that stays is posted once more.
                Serilog.Modify.Log(exception, "{Type}: an outbox file could not be deleted", nameof(NodeOutboxStore));
            }
        }

        /// <summary>
        /// Deletes the refused transitions and their outputs older than 7 days.
        /// </summary>
        public void Sweep()
        {
            string directory = Path.Combine(dataDirectory, DirectoryName.Outbox, DirectoryName.Rejected);
            if (!Directory.Exists(directory))
            {
                return;
            }

            DateTime now = (timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime;
            foreach (string path in Directory.GetFileSystemEntries(directory))
            {
                try
                {
                    if (now - File.GetLastWriteTimeUtc(path) < Timing.RejectedOutbox)
                    {
                        continue;
                    }

                    if (Directory.Exists(path))
                    {
                        Modify.TryDeleteDirectory(path);
                    }
                    else
                    {
                        File.Delete(path);
                    }
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(exception, "{Type}: a refused transition could not be deleted", nameof(NodeOutboxStore));
                }
            }
        }

        /// <summary>
        /// Writes a transition, before its first post. One without outputs takes the place of those collected before, which are deleted.
        /// </summary>
        /// <param name="nodeOutboxEntry">The transition.</param>
        /// <returns>true when it is on disk.</returns>
        public bool Write(NodeOutboxEntry nodeOutboxEntry)
        {
            if (!Modify.WriteAllTextAtomically(EntryPath(nodeOutboxEntry.JobId), nodeOutboxEntry.ToJsonObject()?.ToJsonString()))
            {
                return false;
            }

            if (!(nodeOutboxEntry.Outputs?.Count > 0))
            {
                DiscardOutputs(nodeOutboxEntry.JobId);
            }

            return true;
        }

        private string EntryPath(Guid jobId)
        {
            return OutputDirectory(jobId) + ".json";
        }

        // The 7 days count from the refusal. The entry goes first: one without its outputs must not wait for delivery.
        private void Move(string path)
        {
            try
            {
                string directory = Path.Combine(dataDirectory, DirectoryName.Outbox, DirectoryName.Rejected);
                Directory.CreateDirectory(directory);

                string path_Rejected = Path.Combine(directory, Path.GetFileName(path));
                File.Move(path, path_Rejected, true);
                DateTime now = (timeProvider ?? TimeProvider.System).GetUtcNow().UtcDateTime;
                File.SetLastWriteTimeUtc(path_Rejected, now);

                string directory_Outputs = Path.ChangeExtension(path, null);
                string directory_Rejected = Path.ChangeExtension(path_Rejected, null);
                Modify.TryDeleteDirectory(directory_Rejected);
                if (Directory.Exists(directory_Outputs))
                {
                    Directory.Move(directory_Outputs, directory_Rejected);
                    Directory.SetLastWriteTimeUtc(directory_Rejected, now);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: an outbox file could not be set aside", nameof(NodeOutboxStore));
            }
        }
    }
}
