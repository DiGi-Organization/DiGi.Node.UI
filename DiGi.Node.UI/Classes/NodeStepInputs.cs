using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Puts the inputs of a step into the folder of its job, unpacked, once each of them has the right id and only types the package allows (18 §4.4). Sandboxes cannot read the folder until the launcher opens it to the one of the job.
    /// </summary>
    internal sealed class NodeStepInputs
    {
        // A stored file can be damaged; a second damaged copy is no accident.
        private const int Tries = 2;

        private readonly NodeArtifactCache nodeArtifactCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepInputs"/> class.
        /// </summary>
        /// <param name="nodeArtifactCache">Gets the files.</param>
        public NodeStepInputs(NodeArtifactCache nodeArtifactCache)
        {
            this.nodeArtifactCache = nodeArtifactCache;
        }

        /// <summary>
        /// Gets the inputs of a claimed step ready. The folder of the inputs exists only when every one of them passed.
        /// </summary>
        /// <param name="nodeJobClaimResult">The claimed job; its input is a <see cref="NodeStepRequest"/>.</param>
        /// <param name="packageManifest">The verified manifest of the package.</param>
        /// <param name="jobDirectory">The folder of the job.</param>
        /// <param name="nodeJobToken">The newest token of the job.</param>
        /// <param name="cancellationToken">The token that cancels the work.</param>
        /// <returns>The unpacked files of each input by its name, in the order of the request, or how the job ends without them.</returns>
        public async Task<(IReadOnlyDictionary<string, IReadOnlyList<string>>? Paths, NodeWorkerOutcome? NodeWorkerOutcome)> PrepareAsync(NodeJobClaimResult nodeJobClaimResult, PackageManifest packageManifest, string jobDirectory, NodeJobToken nodeJobToken, CancellationToken cancellationToken = default)
        {
            string directory = Path.Combine(jobDirectory, DirectoryName.Inputs);
            string directory_New = string.Concat(directory, ".new");
            string directory_Downloads = Path.Combine(jobDirectory, DirectoryName.Downloads);

            // What an earlier start of the same job left; it was checked then, but not since.
            if (!Modify.TryDeleteDirectory(directory, 10) || !Modify.TryDeleteDirectory(directory_New, 10))
            {
                return (null, Failed(NodeJobReason.Crash, "Inputs", "The folder of the inputs could not be emptied."));
            }

            if (Request(nodeJobClaimResult.InputJson) is not NodeStepRequest nodeStepRequest)
            {
                return (null, Rejected("The input of the job is not the one of a step"));
            }

            // Without a named owner the job counts as somebody else's.
            string? directory_Private = nodeJobClaimResult.JobOwner?.IsNodeOwner == true ? null : directory_Downloads;

            Dictionary<string, IReadOnlyList<string>> result = new(StringComparer.Ordinal);
            NodeWorkerOutcome? nodeWorkerOutcome = null;
            try
            {
                Directory.CreateDirectory(directory_New);

                List<PackagePort> packagePorts = packageManifest.Inputs ?? [];
                List<string>? typeNames_Closure = packageManifest.TypeNames;
                foreach (NodeStepRequestInput nodeStepRequestInput in nodeStepRequest.Inputs ?? [])
                {
                    // The number of the input names its folder: a name can differ from another one by its case only, or be one Windows keeps for a device.
                    int index_Port = packagePorts.FindIndex(x => x.Name == nodeStepRequestInput.Name);
                    if (index_Port < 0 || packagePorts[index_Port].Kind != nodeStepRequestInput.Kind || result.ContainsKey(nodeStepRequestInput.Name!))
                    {
                        nodeWorkerOutcome = Rejected("The job gives an input the package does not have");
                        break;
                    }

                    string name = index_Port.ToString(CultureInfo.InvariantCulture);
                    Directory.CreateDirectory(Path.Combine(directory_New, name));

                    List<string> sha256s = nodeStepRequestInput.Sha256s ?? [];
                    List<string>? fileNames = nodeStepRequestInput.FileNames;
                    List<string> paths = [];
                    for (int i = 0; i < sha256s.Count && nodeWorkerOutcome is null; i++)
                    {
                        string path = Path.Combine(name, string.Concat(i.ToString(CultureInfo.InvariantCulture), Query.ArtifactExtension(fileNames is not null && i < fileNames.Count ? fileNames[i] : null)));
                        nodeWorkerOutcome = await UnpackAsync(nodeJobClaimResult.JobId, sha256s[i], packagePorts[index_Port], typeNames_Closure, Path.Combine(directory_New, path), directory_Private, nodeJobToken, cancellationToken).ConfigureAwait(false);
                        paths.Add(Path.Combine(directory, path));
                    }

                    if (nodeWorkerOutcome is not null)
                    {
                        break;
                    }

                    result[nodeStepRequestInput.Name!] = paths;
                }

                if (nodeWorkerOutcome is null)
                {
                    await Modify.MoveAsync(directory_New, directory, cancellationToken: cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the inputs of job {JobId} could not be prepared", nameof(NodeStepInputs), nodeJobClaimResult.JobId);
                nodeWorkerOutcome = nodeArtifactCache.TryMakeSpace()
                    ? Failed(NodeJobReason.Crash, exception.GetType().Name, "The inputs could not be prepared.")
                    : Failed(NodeJobReason.Crash, "DiskSpace", "There is not enough free disk space for the inputs.");
            }

            // Nothing of it is needed anymore, and it is somebody else's.
            Modify.TryDeleteDirectory(directory_Downloads, 10);
            if (nodeWorkerOutcome is not null)
            {
                Modify.TryDeleteDirectory(directory_New, 10);
                return (null, nodeWorkerOutcome);
            }

            return (result, null);
        }

        private static NodeWorkerOutcome Failed(NodeJobReason nodeJobReason, string errorType, string message)
        {
            return new NodeWorkerOutcome(NodeOutboxKind.Fail, nodeJobReason, null, errorType, message, null);
        }

        private static NodeWorkerOutcome Rejected(string message)
        {
            return Failed(NodeJobReason.PackageRejected, "InputRejected", message);
        }

        private static NodeStepRequest? Request(string? inputJson)
        {
            try
            {
                return inputJson is not null && JsonNode.Parse(inputJson) is JsonObject jsonObject ? new NodeStepRequest(jsonObject) : null;
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException or NotSupportedException)
            {
                return null;
            }
        }

        // Checks and unpacks one file in one pass. What did not pass is deleted before anything can read it.
        private async Task<NodeWorkerOutcome?> UnpackAsync(
            Guid jobId,
            string? sha256,
            PackagePort packagePort,
            List<string>? typeNames_Closure,
            string path,
            string? directory_Private,
            NodeJobToken nodeJobToken,
            CancellationToken cancellationToken)
        {
            for (int i = 1; ; i++)
            {
                (FileStream? fileStream, NodeWorkerOutcome? nodeWorkerOutcome) = await nodeArtifactCache.OpenAsync(jobId, sha256, packagePort.Kind, directory_Private, nodeJobToken, cancellationToken).ConfigureAwait(false);
                if (fileStream is null)
                {
                    return nodeWorkerOutcome;
                }

                await using (fileStream.ConfigureAwait(false))
                {
                    NodeArtifactContentResult nodeArtifactContentResult;
                    FileStream fileStream_New = new(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    await using (fileStream_New.ConfigureAwait(false))
                    {
                        GZipStream gZipStream = new(fileStream, CompressionMode.Decompress, true);
                        await using (gZipStream.ConfigureAwait(false))
                        {
                            using TeeStream teeStream = new(gZipStream, fileStream_New, () => nodeArtifactCache.TryMakeSpace());
                            nodeArtifactContentResult = DiGi.Node.Query.NodeArtifactContentResult(teeStream, packagePort.Kind, packagePort.Types, typeNames_Closure, cancellationToken: cancellationToken);
                        }
                    }

                    if (nodeArtifactContentResult.Message is null && string.Equals(nodeArtifactContentResult.Sha256, sha256, StringComparison.Ordinal))
                    {
                        return null;
                    }

                    File.Delete(path);

                    // A forbidden type and a damaged file look the same until the whole content is hashed.
                    fileStream.Position = 0;
                    if (string.Equals(await Query.ArtifactSha256Async(fileStream, packagePort.Kind, cancellationToken).ConfigureAwait(false), sha256, StringComparison.Ordinal))
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: an input of job {JobId} was refused ({Message})", nameof(NodeStepInputs), jobId, nodeArtifactContentResult.Message ?? string.Empty);
                        return Rejected(string.Format(CultureInfo.InvariantCulture, "The input {0} was refused: {1}", packagePort.Name, nodeArtifactContentResult.Message));
                    }
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the stored input {Sha256} is damaged and is fetched again", nameof(NodeStepInputs), sha256!);
                await nodeArtifactCache.DiscardDamagedAsync(sha256!, packagePort.Kind, directory_Private, cancellationToken).ConfigureAwait(false);
                if (i >= Tries)
                {
                    return Failed(NodeJobReason.Crash, "ArtifactCache", "An input file is damaged on this computer.");
                }
            }
        }
    }
}
