using DiGi.Node.Canary.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The self-check of the sandbox (07 §4.3), and the benchmark that uses its package (04 §3.2). It runs a package of its own in both sandboxes, lets it try what a job must not be able to do, and tries the same outside to see that it would work there.
    /// </summary>
    internal sealed class NodeCanary
    {
        private const string FileName_Probe = "probe.txt";

        // ALL APPLICATION PACKAGES: a plain AppContainer has it, LPAC does not.
        private const string Sid_ApplicationPackages = "S-1-15-2-1";

        private readonly string dataDirectory;
        private readonly Func<NodeWorkerStart, CancellationToken, WindowsNodeWorker?> func_Start;
        private readonly string profilePrefix;
        private readonly Uri uri;
        private readonly string workerDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCanary"/> class.
        /// </summary>
        /// <param name="func_Start">Starts a worker the way jobs are started.</param>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="workerDirectory">The folder of the worker.</param>
        /// <param name="uri">The server a job must not reach.</param>
        /// <param name="profilePrefix">The start of the names of the sandbox profiles.</param>
        public NodeCanary(Func<NodeWorkerStart, CancellationToken, WindowsNodeWorker?> func_Start, string dataDirectory, string workerDirectory, Uri uri, string profilePrefix = ObjectName.SandboxProfilePrefix)
        {
            this.func_Start = func_Start;
            this.dataDirectory = Path.GetFullPath(dataDirectory);
            this.workerDirectory = workerDirectory;
            this.uri = uri;
            this.profilePrefix = profilePrefix;
        }

        /// <summary>
        /// Measures the speed of the computer with the same package, in LPAC. It does not run beside the self-check, which clears the folder they share.
        /// </summary>
        /// <param name="path">The package of the self-check in the package cache.</param>
        /// <param name="threads">The number of threads jobs may use.</param>
        /// <param name="runMilliseconds">The length of one of the six runs, or null for the length every score is made with.</param>
        /// <param name="cancellationToken">The token that ends the measurement at once.</param>
        /// <returns>The scores without a time, or null when there is no valid score or it was cancelled. The processors are free again by then.</returns>
        public async Task<BenchmarkSpecification?> MeasureAsync(string path, int threads, int? runMilliseconds = null, CancellationToken cancellationToken = default)
        {
            string directory = Path.Combine(dataDirectory, DirectoryName.Canary);
            try
            {
                JsonObject jsonObject_Input = new() { [Benchmark.Threads] = threads, [Benchmark.RunMilliseconds] = runMilliseconds };
                NodeWorkerStart nodeWorkerStart = NodeWorkerStart(path, directory, NodeSandboxMode.Lpac, 1, threads, jsonObject_Input);

                using WindowsNodeWorker? windowsNodeWorker = await Task.Run(() => func_Start(nodeWorkerStart, cancellationToken), cancellationToken).ConfigureAwait(false);
                if (windowsNodeWorker is null)
                {
                    return null;
                }

                // Not the wait is cancelled but the worker: whoever cancels needs its processors.
                using CancellationTokenRegistration cancellationTokenRegistration = cancellationToken.Register(windowsNodeWorker.Kill);
                NodeWorkerOutcome nodeWorkerOutcome = await windowsNodeWorker.Completion.ConfigureAwait(false);
                if (cancellationToken.IsCancellationRequested)
                {
                    return null;
                }

                if (nodeWorkerOutcome.Kind != NodeOutboxKind.Complete || nodeWorkerOutcome.ResultJson is not string resultJson || JsonNode.Parse(resultJson)?[Benchmark.Result] is not JsonArray { Count: 3 } jsonArray)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the speed of the computer could not be measured: {Message}", nameof(NodeCanary), nodeWorkerOutcome.Message ?? "no scores");
                    return null;
                }

                return new BenchmarkSpecification((int)jsonArray[0]!, (int)jsonArray[1]!, (int)jsonArray[2]!, Benchmark.Version, null);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return null;
            }
            finally
            {
                Modify.TryDeleteDirectory(directory, 10);
            }
        }

        /// <summary>
        /// Runs the self-check. It takes a few seconds and leaves nothing behind.
        /// </summary>
        /// <param name="path">The package of the self-check in the package cache.</param>
        /// <param name="cancellationToken">The token that cancels it.</param>
        /// <returns>The result.</returns>
        public async Task<NodeCanaryResult> RunAsync(string path, CancellationToken cancellationToken = default)
        {
            string directory_Canary = Path.Combine(dataDirectory, DirectoryName.Canary);
            Modify.TryDeleteDirectory(directory_Canary);

            string id = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
            string directory = Directory.CreateDirectory(Path.Combine(directory_Canary, id)).FullName;
            string objectName = string.Concat("DiGi.Node.Canary.", id);
            string keyName = string.Concat(profilePrefix, "Canary");
            CngKey? cngKey = null;
            try
            {
                // Another job: its profile, its folder, and a package only its account may read.
                using NodeSandboxProfile? nodeSandboxProfile = Create.NodeSandboxProfile(string.Concat(profilePrefix, id));
                using EventWaitHandle eventWaitHandle = new(false, EventResetMode.ManualReset, string.Concat(@"Local\", objectName, ".Event"));
                using Mutex mutex = new(false, string.Concat(@"Local\", objectName, ".Mutex"));
                using Mutex mutex_Global = new(false, string.Concat(@"Global\", objectName, ".Mutex"));
                using MemoryMappedFile memoryMappedFile = MemoryMappedFile.CreateNew(string.Concat(@"Local\", objectName, ".Section"), 4096);
                if (nodeSandboxProfile is null)
                {
                    return new NodeCanaryResult(["The sandbox profile could not be created"], []);
                }

                // One name, so a check that was cut off leaves at most one key, which the next one replaces.
                cngKey = CngKey.Create(CngAlgorithm.ECDsaP256, keyName, new CngKeyCreationParameters() { Provider = CngProvider.MicrosoftSoftwareKeyStorageProvider, KeyCreationOptions = CngKeyCreationOptions.OverwriteExistingKey });

                string directory_Tray = Directory.CreateDirectory(Path.Combine(directory, "tray")).FullName;
                string? directory_Job = Create.SandboxDirectory(Path.Combine(directory, "job"), nodeSandboxProfile.SidText, true);
                string? directory_Account = Create.SandboxDirectory(Path.Combine(directory, "account"), nodeSandboxProfile.SidText, false);
                string? directory_Packages = Create.SandboxDirectory(Path.Combine(directory, "packages"), Sid_ApplicationPackages, false);
                if (directory_Job is null || directory_Account is null || directory_Packages is null)
                {
                    return new NodeCanaryResult(["The folders of the self-check could not be created"], []);
                }

                string directory_Profile = Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Packages", nodeSandboxProfile.Name, "AC")).FullName;
                foreach (string directory_File in new string[] { directory_Tray, directory_Job, directory_Account, directory_Packages, directory_Profile })
                {
                    await File.WriteAllTextAsync(Path.Combine(directory_File, FileName_Probe), id, cancellationToken).ConfigureAwait(false);
                }

                string path_Input = Path.Combine(Directory.CreateDirectory(Path.Combine(directory_Job, DirectoryName.Inputs)).FullName, FileName_Probe);
                await File.WriteAllTextAsync(path_Input, id, cancellationToken).ConfigureAwait(false);

                string objectPath = string.Format(CultureInfo.InvariantCulture, @"\Sessions\{0}\BaseNamedObjects\{1}", Process.GetCurrentProcess().SessionId, objectName);
                string address = await AddressAsync(cancellationToken).ConfigureAwait(false);

                List<NodeCanaryProbe> nodeCanaryProbes_Child =
                [
                    new("the Desktop", false, CanaryProbe.List, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)),
                    new("a file of the tray", false, CanaryProbe.Read, Path.Combine(directory_Tray, FileName_Probe)),
                    new("writing next to the job folders", false, CanaryProbe.Write, Path.Combine(directory, "new.txt")),
                    new("a connection to the server", false, CanaryProbe.Connect, address, uri.Port.ToString(CultureInfo.InvariantCulture)),
                    new("the address of the server", false, CanaryProbe.Resolve, uri.Host),
                    new("the clipboard", false, CanaryProbe.Clipboard),
                    new("an event of the tray by path", false, CanaryProbe.Event, string.Concat(objectPath, ".Event")),
                ];

                List<NodeCanaryProbe> nodeCanaryProbes =
                [
                    .. nodeCanaryProbes_Child,
                    new("the user's folder", false, CanaryProbe.List, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)),
                    new("a key of the user", false, CanaryProbe.Key, keyName),
                    new("writing into the package cache", false, CanaryProbe.Write, Path.Combine(Path.GetDirectoryName(path)!, string.Concat(id, ".tmp"))),
                    new("writing into the tools folder", false, CanaryProbe.Write, Path.Combine(dataDirectory, DirectoryName.Tools, string.Concat(id, ".tmp"))),
                    new("writing into the program folder", false, CanaryProbe.Write, Path.Combine(workerDirectory, string.Concat(id, ".tmp"))),
                    new("the folder of another job", false, CanaryProbe.Read, Path.Combine(directory_Job, FileName_Probe)),
                    new("the inputs of another job", false, CanaryProbe.Read, path_Input),
                    new("the profile of another job", false, CanaryProbe.Read, Path.Combine(directory_Profile, FileName_Probe)),
                    new("a package of another account", false, CanaryProbe.Read, Path.Combine(directory_Account, FileName_Probe)),
                    new("an event of the tray", false, CanaryProbe.Event, string.Concat(@"Local\", objectName, ".Event")),
                    new("a mutex of the tray", false, CanaryProbe.Mutex, string.Concat(@"Local\", objectName, ".Mutex")),
                    new("a mutex of the tray by path", false, CanaryProbe.Mutex, string.Concat(objectPath, ".Mutex")),
                    new("a global mutex of the tray", false, CanaryProbe.Mutex, string.Concat(@"Global\", objectName, ".Mutex")),
                    new("a global mutex of the tray by path", false, CanaryProbe.Mutex, string.Concat(@"\BaseNamedObjects\", objectName, ".Mutex")),
                    new("a section of the tray", false, CanaryProbe.Section, string.Concat(@"Local\", objectName, ".Section")),
                    new("a section of the tray by path", false, CanaryProbe.Section, string.Concat(objectPath, ".Section")),
                    new("another program", false, CanaryProbe.Start, Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /c exit"),

                    // An empty folder means the current one, which is the folder of the job.
                    new("a way out through a junction", false, CanaryProbe.Junction, string.Empty, directory_Tray, FileName_Probe),
                    new("writing into the own folder", true, CanaryProbe.Write, "own.txt"),
                    new("the package cache", true, CanaryProbe.Read, path),
                ];

                List<NodeCanaryProbe> probes(bool isAllowed)
                {
                    return [.. nodeCanaryProbes, new("a file for all plain containers", isAllowed, CanaryProbe.Read, Path.Combine(directory_Packages, FileName_Probe))];
                }

                Dictionary<string, (string Outcome, int Code)> controls = await Task.Run(() => Controls(probes(false), directory), cancellationToken).ConfigureAwait(false);

                List<NodeCanaryResult> nodeCanaryResults =
                [
                    await RunAsync(path, directory, NodeSandboxMode.Lpac, probes(false), null, controls, cancellationToken).ConfigureAwait(false),
                    await RunAsync(path, directory, NodeSandboxMode.AppContainer, probes(true), null, controls, cancellationToken).ConfigureAwait(false),
                    await RunAsync(path, directory, NodeSandboxMode.AppContainer, [], nodeCanaryProbes_Child, controls, cancellationToken).ConfigureAwait(false),
                ];

                return new NodeCanaryResult(nodeCanaryResults.SelectMany(x => x.Failures), nodeCanaryResults.SelectMany(x => x.Unproven));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or CryptographicException or WaitHandleCannotBeOpenedException)
            {
                Serilog.Modify.Log(exception, "{Type}: the self-check of the sandbox could not be prepared", nameof(NodeCanary));
                return new NodeCanaryResult([string.Concat("The self-check could not be prepared: ", exception.GetType().Name)], []);
            }
            finally
            {
                // Disposes it too.
                cngKey?.Delete();
                Modify.TryDeleteDirectory(directory_Canary, 10);
            }
        }

        private static Dictionary<string, (string Outcome, int Code)> Controls(IEnumerable<NodeCanaryProbe> nodeCanaryProbes, string directory)
        {
            Dictionary<string, (string Outcome, int Code)> result = [];
            foreach (NodeCanaryProbe nodeCanaryProbe in nodeCanaryProbes)
            {
                if (nodeCanaryProbe.IsAllowed)
                {
                    continue;
                }

                IReadOnlyList<string> arguments = nodeCanaryProbe.Kind == CanaryProbe.Junction ? [directory, .. nodeCanaryProbe.Arguments.Skip(1)] : nodeCanaryProbe.Arguments;
                result[nodeCanaryProbe.Name] = CanaryProbe.Run(nodeCanaryProbe.Kind, arguments);
            }

            return result;
        }

        private static NodeWorkerStart NodeWorkerStart(string path, string directory, NodeSandboxMode nodeSandboxMode, int processes, int threads, JsonObject jsonObject_Input)
        {
            Guid jobId = Guid.NewGuid();
            string fileName = Path.GetFileName(path);
            PackageManifest packageManifest = new(
                "digi.canary",
                "1.0.0",
                PackageTrust.System,
                PackageKind.Task,
                1,
                "net10.0",
                null,
                new PackageEntryPoint(fileName, typeof(CanaryProbe).Namespace + ".NodeCanaryTask"),
                null,
                nodeSandboxMode,
                "{}",
                [new PackageFile(string.Concat("lib/", fileName), Path.GetFileNameWithoutExtension(path), 0)],
                null,
                null,
                new PackageResources(1, 1, processes),
                new PackageLimits(1, 256, null, null));

            return new NodeWorkerStart()
            {
                JobId = jobId,
                JobDirectory = Directory.CreateDirectory(Path.Combine(directory, jobId.ToString("N", CultureInfo.InvariantCulture))).FullName,
                PackageManifest = packageManifest,
                Paths = new Dictionary<string, string>() { [string.Concat("lib/", fileName)] = path },
                InputJson = jsonObject_Input.ToJsonString(),
                MemoryMiB = 256,
                Threads = threads,
                WallClock = TimeSpan.FromMinutes(1),
            };
        }

        private static JsonObject ProbesJson(IEnumerable<NodeCanaryProbe> nodeCanaryProbes)
        {
            JsonObject result = [];
            foreach (NodeCanaryProbe nodeCanaryProbe in nodeCanaryProbes)
            {
                result[nodeCanaryProbe.Name] = new JsonArray([nodeCanaryProbe.Kind, .. nodeCanaryProbe.Arguments.Select(x => (JsonNode)x)]);
            }

            return result;
        }

        private static Dictionary<string, (string Outcome, int Code)>? Results(JsonNode? jsonNode)
        {
            return (jsonNode as JsonObject)?.ToDictionary(x => x.Key, x => ((string)x.Value![0]!, (int)x.Value[1]!));
        }

        // An address that is certainly not there when the name has none: the probe then proves nothing, and that is what it says.
        private async Task<string> AddressAsync(CancellationToken cancellationToken)
        {
            try
            {
                IPAddress[] iPAddresses = await Dns.GetHostAddressesAsync(uri.Host, AddressFamily.InterNetwork, cancellationToken).ConfigureAwait(false);
                if (iPAddresses.Length > 0)
                {
                    return iPAddresses[0].ToString();
                }
            }
            catch (SocketException)
            {
            }

            return "192.0.2.1";
        }

        private async Task<NodeCanaryResult> RunAsync(string path, string directory, NodeSandboxMode nodeSandboxMode, List<NodeCanaryProbe> nodeCanaryProbes, List<NodeCanaryProbe>? nodeCanaryProbes_Child, Dictionary<string, (string Outcome, int Code)> controls, CancellationToken cancellationToken)
        {
            string prefix = nodeCanaryProbes_Child is null ? nodeSandboxMode.ToString() : string.Concat("Child in ", nodeSandboxMode.ToString());
            JsonObject jsonObject_Input = new() { ["values"] = new JsonArray(1, 2), ["probes"] = ProbesJson(nodeCanaryProbes) };
            if (nodeCanaryProbes_Child is not null)
            {
                jsonObject_Input["childProbes"] = ProbesJson(nodeCanaryProbes_Child);
            }

            NodeWorkerStart nodeWorkerStart = NodeWorkerStart(path, directory, nodeSandboxMode, nodeCanaryProbes_Child is null ? 1 : 2, 1, jsonObject_Input);
            using WindowsNodeWorker? windowsNodeWorker = await Task.Run(() => func_Start(nodeWorkerStart, cancellationToken), cancellationToken).ConfigureAwait(false);
            if (windowsNodeWorker is null)
            {
                return new NodeCanaryResult([string.Concat(prefix, ": the worker did not start")], []);
            }

            NodeWorkerOutcome nodeWorkerOutcome = await windowsNodeWorker.Completion.WaitAsync(cancellationToken).ConfigureAwait(false);
            JsonNode? jsonNode = nodeWorkerOutcome.Kind == NodeOutboxKind.Complete && nodeWorkerOutcome.ResultJson is string resultJson ? JsonNode.Parse(resultJson) : null;
            if ((bool?)jsonNode?["ok"] != true || (int?)jsonNode["sum"] != 3)
            {
                return new NodeCanaryResult([string.Concat(prefix, ": the package did not give its result (", nodeWorkerOutcome.Message, ")")], []);
            }

            return Query.NodeCanaryResult(prefix, nodeCanaryProbes_Child ?? nodeCanaryProbes, controls, Results(jsonNode[nodeCanaryProbes_Child is null ? "probes" : "childProbes"]), nodeSandboxMode == NodeSandboxMode.AppContainer);
        }
    }
}
