using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        // The line goes to a pipe and never into a page, so letters such as "ł" stay as they are.
        private static readonly JsonSerializerOptions jsonSerializerOptions_WorkerLine = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>
        /// Creates the line that tells the worker what to run.
        /// </summary>
        /// <param name="packageManifest">The verified manifest of the package.</param>
        /// <param name="paths">The place of each file on this computer, by its path in the manifest.</param>
        /// <param name="inputJson">The input of the job as JSON text, or null.</param>
        /// <param name="checkpointJson">The checkpoint to continue from, or null to start from the beginning.</param>
        /// <param name="scratchDirectory">The folder the job may write to.</param>
        /// <param name="inputPaths">The unpacked files of each input of a step by its name, or null for a task.</param>
        /// <returns>The line without its end, or null when the package has no entry point or the place of a file is missing.</returns>
        public static string? NodeWorkerStartLine(PackageManifest? packageManifest, IReadOnlyDictionary<string, string>? paths, string? inputJson, string? checkpointJson, string? scratchDirectory, IReadOnlyDictionary<string, IReadOnlyList<string>>? inputPaths = null)
        {
            if (paths is null || scratchDirectory is null || packageManifest?.EntryPoint is not PackageEntryPoint { Assembly: not null, Type: not null } packageEntryPoint)
            {
                return null;
            }

            JsonObject jsonObject_Files = [];
            foreach (PackageFile packageFile in packageManifest.Files ?? [])
            {
                if (packageFile.Path is null || !paths.TryGetValue(packageFile.Path, out string? path))
                {
                    return null;
                }

                jsonObject_Files[packageFile.Path] = path;
            }

            JsonObject jsonObject = new()
            {
                [WorkerMessage.Type] = WorkerMessage.Start,
                [WorkerMessage.Assembly] = packageEntryPoint.Assembly,
                [WorkerMessage.EntryType] = packageEntryPoint.Type,
                [WorkerMessage.IsStep] = packageManifest.Kind == PackageKind.Step,
                [WorkerMessage.Files] = jsonObject_Files,
                [WorkerMessage.Json] = inputJson,
                [WorkerMessage.CheckpointJson] = checkpointJson,
                [WorkerMessage.ScratchDirectory] = scratchDirectory,
                [WorkerMessage.CheckpointBytes] = DiGi.Node.Constants.Limit.CheckpointJsonBytes,
                [WorkerMessage.ResultBytes] = DiGi.Node.Constants.Limit.ResultJsonBytes,
            };

            if (packageManifest.Kind == PackageKind.Step)
            {
                if (inputPaths is null || NodeStepRequest(inputJson) is not DiGi.Node.Classes.NodeStepRequest nodeStepRequest)
                {
                    return null;
                }

                JsonArray jsonArray_Inputs = [];
                foreach (NodeStepRequestInput nodeStepRequestInput in nodeStepRequest.Inputs ?? [])
                {
                    List<string> sha256s = nodeStepRequestInput.Sha256s ?? [];
                    if (nodeStepRequestInput.Name is not string name || !inputPaths.TryGetValue(name, out IReadOnlyList<string>? paths_Input) || paths_Input.Count != sha256s.Count)
                    {
                        return null;
                    }

                    List<string>? fileNames = nodeStepRequestInput.FileNames;
                    List<string>? mediaTypes = nodeStepRequestInput.MediaTypes;
                    JsonArray jsonArray_Artifacts = [];
                    for (int i = 0; i < sha256s.Count; i++)
                    {
                        jsonArray_Artifacts.Add((JsonNode)new JsonObject()
                        {
                            [WorkerMessage.Path] = paths_Input[i],
                            [WorkerMessage.Sha256] = sha256s[i],
                            [WorkerMessage.FileName] = i < fileNames?.Count ? fileNames[i] : null,
                            [WorkerMessage.MediaType] = i < mediaTypes?.Count ? mediaTypes[i] : null,
                        });
                    }

                    jsonArray_Inputs.Add((JsonNode)new JsonObject()
                    {
                        [WorkerMessage.Name] = name,
                        [WorkerMessage.IsObject] = nodeStepRequestInput.Kind == NodeArtifactKind.Object,
                        [WorkerMessage.ExpectedCount] = nodeStepRequestInput.ExpectedCount,
                        [WorkerMessage.ActualCount] = nodeStepRequestInput.ActualCount,
                        [WorkerMessage.Artifacts] = jsonArray_Artifacts,
                    });
                }

                JsonArray jsonArray_Outputs = [];
                foreach (PackagePort packagePort in packageManifest.Outputs ?? [])
                {
                    jsonArray_Outputs.Add((JsonNode)new JsonObject()
                    {
                        [WorkerMessage.Name] = packagePort.Name,
                        [WorkerMessage.IsObject] = packagePort.Kind == NodeArtifactKind.Object,
                        [WorkerMessage.IsSingle] = packagePort.Count == PackagePortCount.One,
                        [WorkerMessage.MediaTypes] = new JsonArray([.. (packagePort.MediaTypes ?? []).ConvertAll(x => (JsonNode)x)]),
                    });
                }

                // The step sees its parameters alone; the worker knows the rest.
                jsonObject[WorkerMessage.Json] = nodeStepRequest.ParametersJson;
                jsonObject[WorkerMessage.Inputs] = jsonArray_Inputs;
                jsonObject[WorkerMessage.Outputs] = jsonArray_Outputs;
            }

            return jsonObject.ToJsonString(jsonSerializerOptions_WorkerLine);
        }
    }
}
