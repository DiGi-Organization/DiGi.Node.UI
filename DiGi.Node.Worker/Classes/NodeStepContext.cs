using DiGi.Node.Runtime.Enums;
using DiGi.Node.Runtime.Interfaces;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// What a running step sees of the worker. Progress, log and checkpoints are those of every job.
    /// </summary>
    internal sealed class NodeStepContext : INodeStepContext, IDisposable
    {
        private readonly NodeJobContext nodeJobContext;
        private readonly NodePackageSerializer nodePackageSerializer;
        private readonly Dictionary<string, NodeStepOutput> nodeStepOutputs = new(StringComparer.Ordinal);

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepContext"/> class.
        /// </summary>
        /// <param name="nodeJobContext">What every job has. Its input is the parameters of the step.</param>
        /// <param name="nodePackageSerializer">Reads and writes the objects.</param>
        /// <param name="nodeWorkerChannel">The way to the tray.</param>
        /// <param name="jsonElement">The first line of the tray.</param>
        /// <param name="outputsDirectory">The folder for the outputs.</param>
        public NodeStepContext(NodeJobContext nodeJobContext, NodePackageSerializer nodePackageSerializer, NodeWorkerChannel nodeWorkerChannel, JsonElement jsonElement, string outputsDirectory)
        {
            this.nodeJobContext = nodeJobContext;
            this.nodePackageSerializer = nodePackageSerializer;

            Dictionary<string, INodeStepInput> inputs = new(StringComparer.Ordinal);
            foreach (JsonElement jsonElement_Input in jsonElement.GetProperty(WorkerMessage.Inputs).EnumerateArray())
            {
                bool isObject = jsonElement_Input.GetProperty(WorkerMessage.IsObject).GetBoolean();
                List<NodeStepArtifact> nodeStepArtifacts = [.. jsonElement_Input.GetProperty(WorkerMessage.Artifacts).EnumerateArray().Select(x => new NodeStepArtifact(
                    nodePackageSerializer,
                    nodeJobContext.Log,
                    x.GetProperty(WorkerMessage.Path).GetString()!,
                    isObject,
                    x.GetProperty(WorkerMessage.Sha256).GetString()!,
                    x.GetProperty(WorkerMessage.FileName).GetString(),
                    x.GetProperty(WorkerMessage.MediaType).GetString()))];
                inputs.Add(jsonElement_Input.GetProperty(WorkerMessage.Name).GetString()!, new NodeStepInput(nodeStepArtifacts, jsonElement_Input.GetProperty(WorkerMessage.ExpectedCount).GetInt32(), jsonElement_Input.GetProperty(WorkerMessage.ActualCount).GetInt32()));
            }

            Inputs = inputs.AsReadOnly();

            // The number of the output names its folder, as with the inputs: a name can be one Windows keeps for a device.
            int index = 0;
            foreach (JsonElement jsonElement_Output in jsonElement.GetProperty(WorkerMessage.Outputs).EnumerateArray())
            {
                string name = jsonElement_Output.GetProperty(WorkerMessage.Name).GetString()!;
                nodeStepOutputs.Add(name, new NodeStepOutput(
                    nodeWorkerChannel,
                    name,
                    jsonElement_Output.GetProperty(WorkerMessage.IsObject).GetBoolean(),
                    jsonElement_Output.GetProperty(WorkerMessage.IsSingle).GetBoolean(),
                    [.. jsonElement_Output.GetProperty(WorkerMessage.MediaTypes).EnumerateArray().Select(x => x.GetString()!)],
                    Path.Combine(outputsDirectory, index.ToString(CultureInfo.InvariantCulture))));
                index++;
            }
        }

        /// <inheritdoc/>
        public CancellationToken CancellationToken => nodeJobContext.CancellationToken;

        /// <inheritdoc/>
        public string? CheckpointJson => nodeJobContext.CheckpointJson;

        /// <inheritdoc/>
        public IReadOnlyDictionary<string, INodeStepInput> Inputs { get; }

        /// <inheritdoc/>
        public string? ParametersJson => nodeJobContext.InputJson;

        /// <inheritdoc/>
        public string? ScratchDirectory => nodeJobContext.ScratchDirectory;

        /// <inheritdoc/>
        public async Task AddOutputAsync(string name, object value, CancellationToken cancellationToken = default)
        {
            NodeStepOutput nodeStepOutput = Output(name, true);
            await nodeStepOutput.AddObjectAsync(nodePackageSerializer.Write(value), cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task AddOutputFileAsync(string name, string path, CancellationToken cancellationToken = default)
        {
            NodeStepOutput nodeStepOutput = Output(name, false);

            // A relative path means the folder of the step, whatever the current one is.
            string directory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ScratchDirectory!));
            string path_Full = Path.GetFullPath(path, directory);
            if (!path_Full.StartsWith(string.Concat(directory, Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("An output file must lie in the folder of the step.", nameof(path));
            }

            await nodeStepOutput.AddFileAsync(path_Full, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Takes no more outputs and tells the tray those with objects.
        /// </summary>
        public void Close()
        {
            foreach (NodeStepOutput nodeStepOutput in nodeStepOutputs.Values)
            {
                nodeStepOutput.Close();
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            foreach (NodeStepOutput nodeStepOutput in nodeStepOutputs.Values)
            {
                nodeStepOutput.Dispose();
            }
        }

        /// <inheritdoc/>
        public void Log(NodeLogLevel nodeLogLevel, string? template, params object?[] values)
        {
            nodeJobContext.Log(nodeLogLevel, template, values);
        }

        /// <inheritdoc/>
        public void Report(long current, long? total = null, string? message = null)
        {
            nodeJobContext.Report(current, total, message);
        }

        /// <inheritdoc/>
        public Task<bool> SaveCheckpointAsync(string? checkpointJson, CancellationToken cancellationToken = default)
        {
            return nodeJobContext.SaveCheckpointAsync(checkpointJson, cancellationToken);
        }

        // TODO [NodeToolPackages]: remove once packages of the kind Tool are fetched into the tools folder (phase 3). Until then the tray refuses a step that declares one.
        /// <inheritdoc/>
        public string? ToolDirectory(string toolName)
        {
            return null;
        }

        private NodeStepOutput Output(string name, bool isObject)
        {
            ArgumentNullException.ThrowIfNull(name);
            if (!nodeStepOutputs.TryGetValue(name, out NodeStepOutput? result))
            {
                throw new ArgumentException(string.Concat("The manifest declares no output ", name, "."), nameof(name));
            }

            return result.IsObject == isObject ? result : throw new ArgumentException(string.Concat("The output ", name, result.IsObject ? " takes objects and no files." : " takes files and no objects."), nameof(name));
        }
    }
}
