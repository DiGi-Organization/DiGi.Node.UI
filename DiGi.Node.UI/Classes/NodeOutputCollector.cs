using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Takes the outputs of a finished step out of its sandbox folder into the outbox, checked and packed into parts (18 §3.1, §4.2). It runs after the last process of the job has ended and before the folder is deleted.
    /// Code of the package wrote that folder, so nothing in it is trusted: neither the files nor the folders between them.
    /// </summary>
    internal sealed class NodeOutputCollector
    {
        // Far below the 64 MiB the server takes, so that a cut on a slow line costs little.
        private const int DefaultPartBytes = 8 * 1024 * 1024;

        private readonly string directory_Outbox;

        private readonly Func<bool>? func_HasSpace;

        private readonly PackageManifest packageManifest;

        private long? checkedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutputCollector"/> class.
        /// </summary>
        /// <param name="packageManifest">The verified manifest of the package.</param>
        /// <param name="directory_Outbox">The folder of the job in the outbox. What it holds from an earlier run is deleted.</param>
        /// <param name="func_HasSpace">Says whether there is still room on the disk, or null.</param>
        public NodeOutputCollector(PackageManifest packageManifest, string directory_Outbox, Func<bool>? func_HasSpace = null)
        {
            this.packageManifest = packageManifest;
            this.directory_Outbox = directory_Outbox;
            this.func_HasSpace = func_HasSpace;
        }

        /// <summary>
        /// Gets the largest size of one output file, unpacked.
        /// </summary>
        public long ContentBytes { get; init; } = DiGi.Node.Constants.Limit.ArtifactContentBytes;

        /// <summary>
        /// Gets the largest number of objects in one output.
        /// </summary>
        public int ElementCount { get; init; } = DiGi.Node.Constants.Limit.ArtifactElements;

        /// <summary>
        /// Gets the largest packed size of all outputs together, or null for the limit of the manifest.
        /// </summary>
        public long? OutputBytes { get; init; }

        /// <summary>
        /// Gets the packed size at which a part ends.
        /// </summary>
        public long PartBytes { get; init; } = DefaultPartBytes;

        /// <summary>
        /// Gets the largest packed size of one output file.
        /// </summary>
        public long StoredBytes { get; init; } = DiGi.Node.Constants.Limit.ArtifactStoredBytes;

        /// <summary>
        /// Gets the longest time for all outputs together.
        /// </summary>
        public TimeSpan Timeout { get; init; } = Timing.Collect;

        /// <summary>
        /// Collects the outputs. When one does not fit, none is kept and the job fails.
        /// </summary>
        /// <param name="directory_Sandbox">The sandbox folder of the job.</param>
        /// <param name="nodeWorkerMessages">The files the worker told, each one once.</param>
        /// <param name="nodeWorkerOutcome">The successful end of the job.</param>
        /// <param name="cancellationToken">The token that ends the collecting; the job then counts as canceled.</param>
        /// <returns>The same end with its outputs, or the end that takes its place.</returns>
        public NodeWorkerOutcome Collect(string directory_Sandbox, IEnumerable<NodeWorkerMessage> nodeWorkerMessages, NodeWorkerOutcome nodeWorkerOutcome, CancellationToken cancellationToken = default)
        {
            NodeWorkerOutcome? result = null;
            List<NodeOutboxOutput> nodeOutboxOutputs = [];
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(Timeout);
            try
            {
                if (!Modify.TryDeleteDirectory(directory_Outbox, 10))
                {
                    return Failed(NodeJobReason.Crash, "Outputs", "The folder of the outputs could not be emptied.");
                }

                Directory.CreateDirectory(directory_Outbox);
                if (Collect(directory_Sandbox, nodeWorkerMessages.ToLookup(x => x.Name!, StringComparer.Ordinal), nodeOutboxOutputs, cancellationTokenSource.Token) is (NodeJobReason nodeJobReason, string message))
                {
                    result = Failed(nodeJobReason, nodeJobReason.ToString(), message);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                result = new NodeWorkerOutcome(NodeOutboxKind.Canceled, NodeJobReason.Undefined, null, null, null, nodeWorkerOutcome.Measures);
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
                result = Failed(NodeJobReason.OutputLimitExceeded, "OutputTimeout", "The outputs took too long to check.");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the outputs of a job could not be collected", nameof(NodeOutputCollector));
                result = func_HasSpace?.Invoke() == false
                    ? Failed(NodeJobReason.Crash, "DiskSpace", "There is not enough free disk space for the outputs.")
                    : Failed(NodeJobReason.Crash, exception.GetType().Name, "The outputs could not be collected.");
            }

            if (result is null)
            {
                return new NodeWorkerOutcome(nodeWorkerOutcome.Kind, nodeWorkerOutcome.Reason, nodeWorkerOutcome.ResultJson, nodeWorkerOutcome.ErrorType, nodeWorkerOutcome.Message, nodeWorkerOutcome.Measures, nodeOutboxOutputs);
            }

            Modify.TryDeleteDirectory(directory_Outbox, 10);
            return result;

            NodeWorkerOutcome Failed(NodeJobReason nodeJobReason, string errorType, string message)
            {
                return new NodeWorkerOutcome(NodeOutboxKind.Fail, nodeJobReason, null, errorType, message, nodeWorkerOutcome.Measures);
            }
        }

        // Without following a link, which could lead to a file of the user. Nothing of the job runs anymore, so what is looked at here is what is opened next.
        private static bool IsPlain(FileSystemInfo fileSystemInfo)
        {
            return fileSystemInfo.Exists && !fileSystemInfo.Attributes.HasFlag(FileAttributes.ReparsePoint);
        }

        // Null when the file is missing or is not a plain file of its own; another name of the same file could belong to somebody else.
        private static FileStream? Open(string path)
        {
            if (!IsPlain(new FileInfo(path)))
            {
                return null;
            }

            FileStream result = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (NativeMethods.GetFileInformationByHandle(result.SafeFileHandle, out NativeMethods.FileInformation fileInformation) != 0 && fileInformation.NumberOfLinks == 1)
            {
                return result;
            }

            result.Dispose();
            return null;
        }

        // Measured at most once a second: it looks at every file of the tray, and a step can give thousands of small ones.
        private bool HasSpace()
        {
            if (func_HasSpace is null || (checkedAt is long timestamp && Stopwatch.GetElapsedTime(timestamp) < TimeSpan.FromSeconds(1)))
            {
                return true;
            }

            checkedAt = Stopwatch.GetTimestamp();
            return func_HasSpace();
        }

        // Null when every output fits, otherwise why not. The counts are those the server compares when the job completes.
        private (NodeJobReason NodeJobReason, string Message)? Collect(string directory_Sandbox, ILookup<string, NodeWorkerMessage> lookup, List<NodeOutboxOutput> nodeOutboxOutputs, CancellationToken cancellationToken)
        {
            string directory_Outputs = Path.Combine(directory_Sandbox, WorkerMessage.OutputsDirectory);
            long outputBytes_All = OutputBytes ?? ((packageManifest.Limits?.OutputMiB ?? 0) * 1024L * 1024L);
            long outputBytes = 0;
            List<string>? typeNames_Closure = packageManifest.TypeNames;
            List<PackagePort> packagePorts = packageManifest.Outputs ?? [];
            for (int i = 0; i < packagePorts.Count; i++)
            {
                PackagePort packagePort = packagePorts[i];
                string directory = Path.Combine(directory_Outputs, i.ToString(CultureInfo.InvariantCulture));
                bool isObject = packagePort.Kind == NodeArtifactKind.Object;
                long count = 0;

                // Before a byte is read: two files can be equal and then count once, but one place takes one file.
                if (packagePort.Count == PackagePortCount.One && lookup[packagePort.Name!].Count() > 1)
                {
                    return mismatch("must hold exactly one element");
                }

                foreach (NodeWorkerMessage nodeWorkerMessage in lookup[packagePort.Name!].OrderBy(x => x.Id))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (isObject ? nodeWorkerMessage.MediaType is not null || nodeWorkerMessage.Id != 0 : packagePort.MediaTypes?.Contains(nodeWorkerMessage.MediaType!) != true)
                    {
                        return mismatch("has another kind than the package says");
                    }

                    if (!isObject && !DiGi.Node.Query.IsArtifactFileName(nodeWorkerMessage.FileName))
                    {
                        return mismatch("has a file name that is not allowed");
                    }

                    using FileStream? fileStream = IsPlain(new DirectoryInfo(directory_Sandbox)) && IsPlain(new DirectoryInfo(directory_Outputs)) && IsPlain(new DirectoryInfo(directory))
                        ? Open(Path.Combine(directory, nodeWorkerMessage.Id.ToString(CultureInfo.InvariantCulture)))
                        : null;
                    if (fileStream is null)
                    {
                        return mismatch("has a file that is missing or a link");
                    }

                    using NodePartStream nodePartStream = new(directory_Outbox, nodeOutboxOutputs.Count, PartBytes, Math.Min(StoredBytes, outputBytes_All));
                    NodeArtifactContentResult nodeArtifactContentResult;
                    try
                    {
                        using TeeStream teeStream = new(fileStream, nodePartStream, HasSpace);
                        nodeArtifactContentResult = DiGi.Node.Query.NodeArtifactContentResult(teeStream, packagePort.Kind, packagePort.Types, typeNames_Closure, ContentBytes, ElementCount, cancellationToken);
                        if (nodeArtifactContentResult.Message is null)
                        {
                            nodePartStream.Complete();
                        }
                    }
                    catch (IOException) when (nodePartStream.IsTooLarge)
                    {
                        return (NodeJobReason.OutputLimitExceeded, string.Concat("The output ", packagePort.Name, " is larger than allowed."));
                    }

                    if (nodeArtifactContentResult.Message is string message)
                    {
                        return nodeArtifactContentResult.ContentBytes > ContentBytes
                            ? (NodeJobReason.OutputLimitExceeded, string.Concat("The output ", packagePort.Name, " is larger than allowed."))
                            : mismatch(string.Concat("was refused: ", message));
                    }

                    // The server counts equal files of one output once, so the second one is not sent.
                    if (nodeOutboxOutputs.Exists(x => x.Name == packagePort.Name && x.Sha256 == nodeArtifactContentResult.Sha256))
                    {
                        for (int j = 1; j <= nodePartStream.PartCount; j++)
                        {
                            File.Delete(Query.OutputPartPath(directory_Outbox, nodeOutboxOutputs.Count, j));
                        }

                        continue;
                    }

                    count += nodeArtifactContentResult.ElementCount ?? 1;
                    outputBytes += nodePartStream.StoredBytes;
                    if (outputBytes > outputBytes_All)
                    {
                        return (NodeJobReason.OutputLimitExceeded, "The outputs are larger than allowed.");
                    }

                    nodeOutboxOutputs.Add(new NodeOutboxOutput(packagePort.Name, packagePort.Kind, nodeArtifactContentResult.Sha256, nodeWorkerMessage.MediaType, nodeWorkerMessage.FileName, nodePartStream.PartCount));
                }

                if (packagePort.Count == PackagePortCount.One && count != 1)
                {
                    return mismatch("must hold exactly one element");
                }

                (NodeJobReason, string) mismatch(string text)
                {
                    return (NodeJobReason.OutputMismatch, string.Concat("The output ", packagePort.Name, " ", text, "."));
                }
            }

            return null;
        }
    }
}
