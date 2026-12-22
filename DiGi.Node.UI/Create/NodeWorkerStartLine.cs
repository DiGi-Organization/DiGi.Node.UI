using DiGi.Node.Classes;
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
        /// <returns>The line without its end, or null when the package has no entry point or the place of a file is missing.</returns>
        public static string? NodeWorkerStartLine(PackageManifest? packageManifest, IReadOnlyDictionary<string, string>? paths, string? inputJson, string? checkpointJson, string? scratchDirectory)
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
                [WorkerMessage.Files] = jsonObject_Files,
                [WorkerMessage.Json] = inputJson,
                [WorkerMessage.CheckpointJson] = checkpointJson,
                [WorkerMessage.ScratchDirectory] = scratchDirectory,
                [WorkerMessage.CheckpointBytes] = DiGi.Node.Constants.Limit.CheckpointJsonBytes,
                [WorkerMessage.ResultBytes] = DiGi.Node.Constants.Limit.ResultJsonBytes,
            };

            return jsonObject.ToJsonString(jsonSerializerOptions_WorkerLine);
        }
    }
}
