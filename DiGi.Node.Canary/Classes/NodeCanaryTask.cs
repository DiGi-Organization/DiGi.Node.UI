using DiGi.Node.Runtime.Interfaces;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace DiGi.Node.Canary.Classes
{
    /// <summary>
    /// The package that checks the sandbox from inside (07 §4.3) and measures the speed of the computer (04 §3.2). It adds numbers, tries what it is told to, and tells what happened; the tray judges.
    /// <para>Input: <c>values</c>, the numbers to add; <c>probes</c>, by name a list of the kind and its arguments; <c>childProbes</c>, the same for a process it starts; <c>steps</c> and <c>stepMilliseconds</c> for a long run that saves a checkpoint after each step; <c>benchmarkThreads</c> to measure the speed.</para>
    /// </summary>
    public class NodeCanaryTask : INodeTask
    {
        private const string Step = "step";

        /// <inheritdoc/>
        public async Task<string?> ExecuteAsync(INodeJobContext nodeJobContext)
        {
            JsonNode jsonNode = JsonNode.Parse(nodeJobContext.InputJson ?? "{}")!;

            int steps = (int?)jsonNode["steps"] ?? 0;
            int first = nodeJobContext.CheckpointJson is string checkpointJson ? (int?)JsonNode.Parse(checkpointJson)?[Step] ?? 0 : 0;
            for (int i = first; i < steps; i++)
            {
                nodeJobContext.Report(i, steps, "Waiting");
                await Task.Delay((int?)jsonNode["stepMilliseconds"] ?? 1000, nodeJobContext.CancellationToken).ConfigureAwait(false);
                await nodeJobContext.SaveCheckpointAsync(new JsonObject() { [Step] = i + 1 }.ToJsonString(), nodeJobContext.CancellationToken).ConfigureAwait(false);
            }

            JsonObject jsonObject_Probes = [];
            foreach ((string name, JsonNode? jsonNode_Probe) in jsonNode["probes"] as JsonObject ?? [])
            {
                List<string> values = [.. jsonNode_Probe!.AsArray().Select(x => (string)x!)];
                (string outcome, int code) = CanaryProbe.Run(values[0], values[1..]);
                jsonObject_Probes[name] = new JsonArray(outcome, code);
            }

            JsonObject jsonObject = new()
            {
                ["ok"] = true,
                ["sum"] = (jsonNode["values"] as JsonArray ?? []).Sum(x => (int)x!),
                ["first"] = first,
                ["probes"] = jsonObject_Probes,
            };

            if (jsonNode["childProbes"] is JsonNode jsonNode_Child)
            {
                jsonObject["childProbes"] = await RunChildAsync(jsonNode_Child.DeepClone(), nodeJobContext.ScratchDirectory).ConfigureAwait(false);
            }

            if ((int?)jsonNode[Benchmark.Threads] is int threads)
            {
                // No more than the tray granted, which .NET knows as the number of processors.
                threads = Math.Clamp(threads, 1, Environment.ProcessorCount);
                (int singleThread, int multiThread) = ShadingBenchmark.Run(threads, TimeSpan.FromMilliseconds((int?)jsonNode[Benchmark.RunMilliseconds] ?? 800));
                jsonObject[Benchmark.Result] = new JsonArray(singleThread, multiThread, threads);
            }

            return jsonObject.ToJsonString();
        }

        // Starts the worker once more as a child and lets it run this package with the probes. The child gets no sandbox of its own: it has to be in this one.
        private static async Task<JsonNode?> RunChildAsync(JsonNode jsonNode_Probes, string? scratchDirectory)
        {
            string path = typeof(NodeCanaryTask).Assembly.Location;
            string name = Path.GetFileName(path);
            JsonObject jsonObject_Start = new()
            {
                [WorkerMessage.Type] = WorkerMessage.Start,
                [WorkerMessage.Assembly] = name,
                [WorkerMessage.EntryType] = typeof(NodeCanaryTask).FullName,
                [WorkerMessage.IsStep] = false,
                [WorkerMessage.Files] = new JsonObject() { [name] = path },
                [WorkerMessage.Json] = new JsonObject() { ["probes"] = jsonNode_Probes }.ToJsonString(),
                [WorkerMessage.CheckpointJson] = null,
                [WorkerMessage.ScratchDirectory] = scratchDirectory,
                [WorkerMessage.CheckpointBytes] = 1024,
                [WorkerMessage.ResultBytes] = 64 * 1024,
            };

            UTF8Encoding uTF8Encoding = new(false);
            using Process process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                StandardInputEncoding = uTF8Encoding,
                StandardOutputEncoding = uTF8Encoding,
            })!;

            await process.StandardInput.WriteLineAsync(jsonObject_Start.ToJsonString()).ConfigureAwait(false);
            await process.StandardInput.FlushAsync().ConfigureAwait(false);
            while (await process.StandardOutput.ReadLineAsync().ConfigureAwait(false) is string line)
            {
                JsonNode jsonNode = JsonNode.Parse(line)!;
                switch ((string?)jsonNode[WorkerMessage.Type])
                {
                    case WorkerMessage.Result:
                        return JsonNode.Parse((string)jsonNode[WorkerMessage.Json]!)!["probes"]!.DeepClone();

                    case WorkerMessage.Error:
                        throw new InvalidOperationException(string.Concat("The child failed: ", (string?)jsonNode[WorkerMessage.Message]));
                }
            }

            throw new InvalidOperationException("The child ended without a result.");
        }
    }
}
