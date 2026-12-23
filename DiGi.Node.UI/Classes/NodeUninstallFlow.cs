using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Interfaces;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What DiGi Node removes when Windows uninstalls it (09 §7): the start with Windows, the machine in the account, the node keys and its data. The installer has ended the tray and its jobs before, and ends this program after 60 seconds.
    /// <para>A step that fails is logged and the next one runs, because there is no second try.</para>
    /// </summary>
    public class NodeUninstallFlow
    {
        // The downloaded scripts and tools: the only thing worth keeping, and the only thing the user is asked about.
        private static readonly string[] directoryNames_Cache = [DirectoryName.Files, DirectoryName.Packages, DirectoryName.Tools];

        private readonly string dataDirectory;

        private readonly INodeKeyStore nodeKeyStore;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUninstallFlow"/> class.
        /// </summary>
        /// <param name="nodeKeyStore">Where the node keys are kept.</param>
        /// <param name="nodeWebAPIClient">The client of the server.</param>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        public NodeUninstallFlow(INodeKeyStore nodeKeyStore, NodeWebAPIClient nodeWebAPIClient, string dataDirectory)
        {
            this.nodeKeyStore = nodeKeyStore;
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.dataDirectory = dataDirectory;
        }

        /// <summary>
        /// Gets the sub key of HKEY_CURRENT_USER with the programs that start with Windows; tests use their own.
        /// </summary>
        public string RunSubKey { get; init; } = RegistryName.RunSubKey;

        /// <summary>
        /// Gets the sub key of HKEY_CURRENT_USER with the identities of notifications; tests use their own.
        /// </summary>
        public string ApplicationUserModelSubKey { get; init; } = RegistryName.ApplicationUserModelSubKey;

        /// <summary>
        /// Gets the start of the names of the sandbox profiles; tests use their own.
        /// </summary>
        public string SandboxProfilePrefix { get; init; } = ObjectName.SandboxProfilePrefix;

        /// <summary>
        /// Gets the longest time the server is tried.
        /// </summary>
        public TimeSpan TellLimit { get; init; } = Timing.UninstallTell;

        /// <summary>
        /// Gets the time by which the question is answered, counted from the start.
        /// </summary>
        public TimeSpan Limit { get; init; } = Timing.UninstallLimit;

        /// <summary>
        /// Uninstalls. Everything that has to go is gone before the user is asked about the rest.
        /// </summary>
        /// <param name="func_Keep">Asks on the calling thread whether the downloaded scripts and tools stay, given their size in bytes and the time to answer; true keeps them. Null asks nobody and removes everything.</param>
        /// <returns>True when nothing that had to go is left on this computer.</returns>
        public bool Run(Func<long, TimeSpan, bool>? func_Keep)
        {
            long timestamp = Stopwatch.GetTimestamp();

            bool result = Step("the start with Windows", () => Modify.SetStartWithWindows(false, null, RunSubKey, RegistryName.RunValue));

            // Before the keys and the identity go: the request is signed with the node key (04 §2.6). On another thread, because the calling one may be that of a window.
            result &= Step("the machine", () => Task.Run(async () => await new NodeRemovalFlow(nodeKeyStore, nodeWebAPIClient, Path.Combine(dataDirectory, FileName.Identity)) { TellLimit = TellLimit }.RemoveAsync().ConfigureAwait(false) is not null).GetAwaiter().GetResult());
            result &= Step("the data", DeleteData);
            result &= Step("the identity of notifications", DeleteApplicationUserModel);
            result &= Step("the sandbox profiles", () => Modify.DeleteSandboxProfiles(SandboxProfilePrefix));

            long size = 0;
            Step("the size of the downloads", () =>
            {
                size = directoryNames_Cache.Select(x => new DirectoryInfo(Path.Combine(dataDirectory, x))).Where(x => x.Exists).Sum(x => x.EnumerateFiles("*", new EnumerationOptions() { RecurseSubdirectories = true, IgnoreInaccessible = true }).Sum(y => y.Length));
                return true;
            });

            bool isKept = false;
            TimeSpan timeSpan = Limit - Stopwatch.GetElapsedTime(timestamp);
            if (func_Keep is not null && size > 0 && timeSpan > TimeSpan.Zero)
            {
                // A question that cannot be shown keeps nothing.
                Step("the question", () =>
                {
                    isKept = func_Keep(size, timeSpan < Timing.UninstallQuestion ? timeSpan : Timing.UninstallQuestion);
                    return true;
                });
            }

            if (!isKept)
            {
                result &= Step("the downloads", () => directoryNames_Cache.Aggregate(true, (x, y) => Modify.TryDeleteDirectory(Path.Combine(dataDirectory, y), 10) && x));
                result &= Step("the data folder", () => Modify.TryDeleteDirectory(dataDirectory, 10));
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: uninstalled in {Seconds} s (complete: {Complete}, downloads kept: {Kept})", nameof(NodeUninstallFlow), (int)Stopwatch.GetElapsedTime(timestamp).TotalSeconds, result, isKept);

            return result;
        }

        private static bool Step(string name, Func<bool> func)
        {
            try
            {
                if (func())
                {
                    return true;
                }

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {Step} could not be removed completely", nameof(NodeUninstallFlow), name);
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: {Step} failed", nameof(NodeUninstallFlow), name);
            }

            return false;
        }

        private bool DeleteApplicationUserModel()
        {
            using RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey(ApplicationUserModelSubKey, true);
            registryKey?.DeleteSubKeyTree(RegistryName.ApplicationUserModelId, false);
            return true;
        }

        // Everything but the downloads, also what a later version may add.
        private bool DeleteData()
        {
            DirectoryInfo directoryInfo = new(dataDirectory);
            if (!directoryInfo.Exists)
            {
                return true;
            }

            bool result = true;
            foreach (FileSystemInfo fileSystemInfo in directoryInfo.GetFileSystemInfos())
            {
                if (fileSystemInfo is DirectoryInfo)
                {
                    if (!directoryNames_Cache.Contains(fileSystemInfo.Name, StringComparer.OrdinalIgnoreCase))
                    {
                        // The programs that were just ended may hold a file for a moment.
                        result &= Modify.TryDeleteDirectory(fileSystemInfo.FullName, 10);
                    }

                    continue;
                }

                result &= Step(fileSystemInfo.Name, () =>
                {
                    fileSystemInfo.Attributes = FileAttributes.Normal;
                    fileSystemInfo.Delete();
                    return true;
                });
            }

            return result;
        }
    }
}
