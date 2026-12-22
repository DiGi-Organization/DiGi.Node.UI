using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What the data folder keeps of the held jobs (16 §6.1): journal.json, the claim of each job and its job folder. Every file is written atomically. Thread-safe; one instance per data folder.
    /// <para>The claim is kept without its job token and outside the job folder, which the job can write: a restarted tray starts the worker again from it.</para>
    /// </summary>
    public class NodeJobStore
    {
        private readonly string dataDirectory;

        private readonly Lock @lock = new();

        private bool isDamaged;

        private List<NodeJournalEntry>? nodeJournalEntries;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobStore"/> class.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        public NodeJobStore(string dataDirectory)
        {
            this.dataDirectory = dataDirectory;
        }

        /// <summary>
        /// Gets the claim of a held job, without its job token.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>The claim, or null when it cannot be read.</returns>
        public NodeJobClaimResult? Claim(Guid jobId)
        {
            string path = ClaimPath(jobId);

            try
            {
                if (File.Exists(path) && JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                {
                    NodeJobClaimResult result = new(jsonObject);
                    if (result.JobId == jobId)
                    {
                        return result;
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
                Serilog.Modify.Log(exception, "{Type}: the claim of job {JobId} could not be read", nameof(NodeJobStore), jobId);
            }

            return null;
        }

        /// <summary>
        /// Deletes what an interrupted write or an earlier job left behind (16 §6.2): <c>*.tmp</c> and <c>*.partial</c> files, and the job folders and claims the journal does not name. A damaged journal names nothing reliably, so then no job folder is deleted.
        /// <para>Directly in the data folder only the temporary file of the journal goes: the identity and the settings are written beside this call, and a write replaces its own leftover.</para>
        /// </summary>
        public void Clean()
        {
            EnumerationOptions enumerationOptions = new() { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = true };

            if (Directory.Exists(dataDirectory))
            {
                string directory_Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(dataDirectory));

                // Links are not followed: a job folder can hold a link to anywhere.
                foreach (string path in Directory.EnumerateFiles(dataDirectory, "*", enumerationOptions).ToList())
                {
                    bool isTemporary = path.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)
                        && (!string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), directory_Root, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetFileName(path), FileName.Journal + ".tmp", StringComparison.OrdinalIgnoreCase));

                    if (isTemporary || path.EndsWith(".partial", StringComparison.OrdinalIgnoreCase))
                    {
                        Delete(path);
                    }
                }
            }

            lock (@lock)
            {
                List<NodeJournalEntry>? nodeJournalEntries_Temp = Load();
                if (nodeJournalEntries_Temp is null || isDamaged)
                {
                    return;
                }

                HashSet<string> names = new(nodeJournalEntries_Temp.Select(x => Name(x.JobId)), StringComparer.OrdinalIgnoreCase);

                string directory_Jobs = Path.Combine(dataDirectory, DirectoryName.Jobs);
                if (Directory.Exists(directory_Jobs))
                {
                    foreach (string path in Directory.GetDirectories(directory_Jobs))
                    {
                        if (!names.Contains(Path.GetFileName(path)))
                        {
                            DeleteDirectory(path);
                        }
                    }
                }

                string directory_Claims = Path.Combine(dataDirectory, DirectoryName.Claims);
                if (Directory.Exists(directory_Claims))
                {
                    foreach (string path in Directory.GetFiles(directory_Claims, "*.json"))
                    {
                        if (!names.Contains(Path.GetFileNameWithoutExtension(path)))
                        {
                            Delete(path);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the held jobs of the journal.
        /// </summary>
        /// <returns>The entries.</returns>
        public List<NodeJournalEntry> Entries()
        {
            lock (@lock)
            {
                return [.. Load() ?? []];
            }
        }

        /// <summary>
        /// Gets the journal entry of a job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>The entry, or null when the job is not held.</returns>
        public NodeJournalEntry? Entry(Guid jobId)
        {
            lock (@lock)
            {
                return Load()?.Find(x => x.JobId == jobId);
            }
        }

        /// <summary>
        /// Gets the folder of a job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <returns>The path of the folder.</returns>
        public string JobDirectory(Guid jobId)
        {
            return Path.Combine(dataDirectory, DirectoryName.Jobs, Name(jobId));
        }

        /// <summary>
        /// Forgets a job: its journal entry, its claim and its job folder.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that ended, so that a newer claim of the same job stays; null forgets the job whatever its claim.</param>
        public void Release(Guid jobId, Guid? claimId = null)
        {
            lock (@lock)
            {
                List<NodeJournalEntry>? nodeJournalEntries_Temp = Load();
                if (nodeJournalEntries_Temp is null)
                {
                    return;
                }

                NodeJournalEntry? nodeJournalEntry = nodeJournalEntries_Temp.Find(x => x.JobId == jobId);
                if (nodeJournalEntry is not null && claimId is Guid claimId_Value && nodeJournalEntry.ClaimId != claimId_Value)
                {
                    return;
                }

                if (nodeJournalEntry is not null)
                {
                    nodeJournalEntries_Temp.Remove(nodeJournalEntry);
                    Save(nodeJournalEntries_Temp);
                }

                Delete(ClaimPath(jobId));
                DeleteDirectory(JobDirectory(jobId));
            }
        }

        /// <summary>
        /// Writes the claim of a job and then its journal entry, and creates the job folder: at a claim and at every resume.
        /// </summary>
        /// <param name="nodeJournalEntry">The entry of the job.</param>
        /// <param name="nodeJobClaimResult">The claim to keep, or null to keep the one on disk. Its job token is not written.</param>
        /// <returns>true when both were written.</returns>
        public bool Write(NodeJournalEntry nodeJournalEntry, NodeJobClaimResult? nodeJobClaimResult = null)
        {
            lock (@lock)
            {
                List<NodeJournalEntry>? nodeJournalEntries_Temp = Load();
                if (nodeJournalEntries_Temp is null)
                {
                    return false;
                }

                if (nodeJobClaimResult is not null && !Modify.WriteAllTextAtomically(ClaimPath(nodeJournalEntry.JobId), Create.NodeJobClaimResult(nodeJobClaimResult, null)?.ToJsonObject()?.ToJsonString()))
                {
                    return false;
                }

                try
                {
                    Directory.CreateDirectory(JobDirectory(nodeJournalEntry.JobId));
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Serilog.Modify.Log(exception, "{Type}: the folder of job {JobId} could not be created", nameof(NodeJobStore), nodeJournalEntry.JobId);
                    return false;
                }

                List<NodeJournalEntry> nodeJournalEntries_New = [.. nodeJournalEntries_Temp.Where(x => x.JobId != nodeJournalEntry.JobId), nodeJournalEntry];
                if (!Save(nodeJournalEntries_New))
                {
                    return false;
                }

                nodeJournalEntries = nodeJournalEntries_New;

                return true;
            }
        }

        private static void Delete(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: a file could not be deleted", nameof(NodeJobStore));
            }
        }

        // A recursive delete removes a link and does not follow it.
        private static void DeleteDirectory(string path)
        {
            try
            {
                DirectoryInfo directoryInfo = new(path);
                if (directoryInfo.Exists)
                {
                    if (!directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
                    {
                        DeleteLinks(directoryInfo);
                    }

                    directoryInfo.Delete(!directoryInfo.Attributes.HasFlag(FileAttributes.ReparsePoint));
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: a job folder could not be deleted", nameof(NodeJobStore));
            }
        }

        // Links go first and are not followed: the recursive delete fails over them.
        private static void DeleteLinks(DirectoryInfo directoryInfo)
        {
            foreach (DirectoryInfo directoryInfo_Child in directoryInfo.GetDirectories())
            {
                if (directoryInfo_Child.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    directoryInfo_Child.Delete();
                }
                else
                {
                    DeleteLinks(directoryInfo_Child);
                }
            }
        }

        private static string Name(Guid jobId)
        {
            return jobId.ToString("D", CultureInfo.InvariantCulture);
        }

        private string ClaimPath(Guid jobId)
        {
            return Path.Combine(dataDirectory, DirectoryName.Claims, Name(jobId) + ".json");
        }

        // Read once; afterwards the list in memory is what the file says.
        private List<NodeJournalEntry>? Load()
        {
            if (nodeJournalEntries is not null)
            {
                return nodeJournalEntries;
            }

            List<NodeJournalEntry> result = [];

            string path = Path.Combine(dataDirectory, FileName.Journal);
            try
            {
                if (File.Exists(path))
                {
                    JsonArray jsonArray = JsonNode.Parse(File.ReadAllText(path)) as JsonArray ?? throw new JsonException("The journal is not a list.");
                    foreach (JsonNode? jsonNode in jsonArray)
                    {
                        if (jsonNode is JsonObject jsonObject && new NodeJournalEntry(jsonObject) is NodeJournalEntry nodeJournalEntry && nodeJournalEntry.JobId != Guid.Empty)
                        {
                            result.Add(nodeJournalEntry);
                        }
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Held by another program for a moment, for example: the next look reads it again.
                Serilog.Modify.Log(exception, "{Type}: the journal could not be read", nameof(NodeJobStore));
                return null;
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException)
            {
                isDamaged = true;
                Serilog.Modify.Log(exception, "{Type}: the journal is damaged", nameof(NodeJobStore));
            }

            nodeJournalEntries = result;

            return result;
        }

        private bool Save(List<NodeJournalEntry> nodeJournalEntries_Save)
        {
            JsonArray jsonArray = [];
            foreach (NodeJournalEntry nodeJournalEntry in nodeJournalEntries_Save)
            {
                jsonArray.Add((JsonNode?)nodeJournalEntry.ToJsonObject());
            }

            bool result = Modify.WriteAllTextAtomically(Path.Combine(dataDirectory, FileName.Journal), jsonArray.ToJsonString());
            if (!result)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the journal could not be written", nameof(NodeJobStore));
            }

            return result;
        }
    }
}
