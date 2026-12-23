using DiGi.Node.Runtime.Classes;
using DiGi.Node.Runtime.Interfaces;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.Worker.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker
{
    /// <summary>
    /// Runs one job and ends. It is started by the tray inside the sandbox and talks to it in JSON lines (06 §3).
    /// </summary>
    internal static class Program
    {
        private const int ExitCode_Failed = 1;

        private const int ExitCode_NoStart = 2;

        private const int ExitCode_NoTray = 3;

        private static void Main()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            // The pipes belong to the protocol alone: whatever a package prints, native code included, goes to the error output.
            Stream stream_Output = Console.OpenStandardOutput();
            using StreamReader streamReader = new(Console.OpenStandardInput(), new UTF8Encoding(false));
            NativeMethods.SetStdHandle(NativeMethods.StandardOutput, NativeMethods.GetStdHandle(NativeMethods.StandardError));
            NativeMethods.SetStdHandle(NativeMethods.StandardInput, IntPtr.Zero);
            Console.SetOut(Console.Error);
            Console.SetIn(TextReader.Null);

            NodeWorkerChannel nodeWorkerChannel = new(stream_Output);

            // An exception on a thread the job started itself ends the process; this says why.
            AppDomain.CurrentDomain.UnhandledException += (_, x) =>
            {
                if (x.ExceptionObject is Exception exception)
                {
                    nodeWorkerChannel.WriteError(exception);
                }
            };

            string? line = streamReader.ReadLine();
            if (line is null)
            {
                Environment.Exit(ExitCode_NoStart);
            }

            nodeWorkerChannel.Write(WorkerMessage.Started, x => x.WriteNumber(WorkerMessage.Sandbox, SandboxToken.Sandbox(NativeMethods.CurrentProcessToken)));

            int exitCode;
            try
            {
                exitCode = Run(line!, streamReader, nodeWorkerChannel) ? 0 : ExitCode_Failed;
            }
            catch (Exception exception)
            {
                nodeWorkerChannel.WriteError(exception);
                Console.Error.WriteLine(exception);
                exitCode = ExitCode_Failed;
            }

            // Not a return: a thread the job left behind would keep the process alive.
            Environment.Exit(exitCode);
        }

        // False when the job itself said that it failed; everything else that goes wrong is thrown.
        private static bool Run(string line, StreamReader streamReader, NodeWorkerChannel nodeWorkerChannel)
        {
            using JsonDocument jsonDocument = JsonDocument.Parse(line);
            JsonElement jsonElement = jsonDocument.RootElement;

            Dictionary<string, string> paths = [];
            foreach (JsonProperty jsonProperty in jsonElement.GetProperty(WorkerMessage.Files).EnumerateObject())
            {
                paths[jsonProperty.Name] = jsonProperty.Value.GetString()!;
            }

            // A step has a folder of its own beside its outputs, so what it writes there never meets them.
            bool isStep = jsonElement.GetProperty(WorkerMessage.IsStep).GetBoolean();
            string directory = jsonElement.GetProperty(WorkerMessage.ScratchDirectory).GetString()!;
            string scratchDirectory = isStep ? Directory.CreateDirectory(Path.Combine(directory, "scratch")).FullName : directory;

            using NodeJobContext nodeJobContext = new(
                nodeWorkerChannel,
                jsonElement.GetProperty(WorkerMessage.Json).GetString(),
                jsonElement.GetProperty(WorkerMessage.CheckpointJson).GetString(),
                scratchDirectory,
                jsonElement.GetProperty(WorkerMessage.CheckpointBytes).GetInt32());

            Thread thread = new(() => Listen(streamReader, nodeJobContext)) { IsBackground = true };
            thread.Start();

            NodePackageLoadContext nodePackageLoadContext = new(paths);
            string entryType = jsonElement.GetProperty(WorkerMessage.EntryType).GetString()!;
            Type type = nodePackageLoadContext.LoadEntry(jsonElement.GetProperty(WorkerMessage.Assembly).GetString()!).GetType(entryType, true)!;
            object? entry = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.DoNotWrapExceptions, null, null, null);

            string? resultJson;
            if (isStep)
            {
                INodeStep nodeStep = entry as INodeStep ?? throw new InvalidOperationException(string.Concat("The type ", entryType, " is no INodeStep."));
                using NodeStepContext nodeStepContext = new(nodeJobContext, new NodePackageSerializer(nodePackageLoadContext), nodeWorkerChannel, jsonElement, Path.Combine(directory, WorkerMessage.OutputsDirectory));

                NodeStepResult nodeStepResult = Task.Run(() => nodeStep.ExecuteAsync(nodeStepContext)).GetAwaiter().GetResult() ?? throw new InvalidOperationException("The step gave no result.");
                nodeJobContext.End();
                if (!nodeStepResult.IsSucceeded)
                {
                    nodeWorkerChannel.WriteError("StepFailed", nodeStepResult.Message ?? "The step failed and gave no reason.");
                    return false;
                }

                nodeStepContext.Close();

                // The server takes no finished step without a result.
                resultJson = nodeStepResult.SummaryJson ?? "{}";
            }
            else
            {
                INodeTask nodeTask = entry as INodeTask ?? throw new InvalidOperationException(string.Concat("The type ", entryType, " is no INodeTask."));

                // On the thread pool, where nothing waits for this thread.
                resultJson = Task.Run(() => nodeTask.ExecuteAsync(nodeJobContext)).GetAwaiter().GetResult();
                nodeJobContext.End();
            }

            if (resultJson is not null)
            {
                int resultBytes = jsonElement.GetProperty(WorkerMessage.ResultBytes).GetInt32();
                if (Encoding.UTF8.GetByteCount(resultJson) > resultBytes)
                {
                    throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"The result is larger than {resultBytes / 1024} KiB."));
                }

                if (!NodeJobContext.IsJson(resultJson))
                {
                    throw new InvalidOperationException("The result is not valid JSON.");
                }
            }

            nodeWorkerChannel.Write(WorkerMessage.Result, x => x.WriteString(WorkerMessage.Json, resultJson));
            return true;
        }

        // The lines of the tray after the first one. The tray is trusted, so a line that cannot be read ends the worker.
        private static void Listen(StreamReader streamReader, NodeJobContext nodeJobContext)
        {
            try
            {
                while (streamReader.ReadLine() is string line)
                {
                    using JsonDocument jsonDocument = JsonDocument.Parse(line);
                    switch (jsonDocument.RootElement.GetProperty(WorkerMessage.Type).GetString())
                    {
                        case WorkerMessage.Cancel:
                            nodeJobContext.Cancel();
                            break;

                        case WorkerMessage.CheckpointSaved:
                            nodeJobContext.Acknowledge(jsonDocument.RootElement.GetProperty(WorkerMessage.Id).GetInt64());
                            break;
                    }
                }
            }
            catch (IOException)
            {
            }

            // The tray is gone.
            Environment.Exit(ExitCode_NoTray);
        }
    }
}
