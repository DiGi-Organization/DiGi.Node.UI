using DiGi.Node.UI.Classes;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the part that runs packages: the launcher of the workers, the caches with a connection of their own, and the self-check. Nothing runs yet, and a missing worker shows as a failed self-check.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="workerDirectory">The folder of the program, which holds the worker and the package of the self-check.</param>
        /// <param name="nodeSession">The session the packages are downloaded with.</param>
        /// <param name="func_NodeSettingOptions">Gets the current settings.</param>
        /// <returns>The host. The caller disposes it.</returns>
        internal static WindowsNodeWorkerHost WindowsNodeWorkerHost(string dataDirectory, string workerDirectory, NodeSession nodeSession, Func<NodeSettingOptions> func_NodeSettingOptions)
        {
            string path_Worker = Path.Combine(workerDirectory, Constants.FileName.Worker);
            string? workerVersion = File.Exists(path_Worker) ? FileVersionInfo.GetVersionInfo(path_Worker).FileVersion : null;

            // Apart from the control requests, so that a download never holds up a lease (16 §8.1). A package is hashed as it was sent, so nothing is unpacked on the way.
            // The time limit of the client would cover the sending of a whole part; the calls have limits of their own.
            HttpClient httpClient = new(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false, AutomaticDecompression = DecompressionMethods.None }) { BaseAddress = Query.NodeServerUri(), Timeout = Timeout.InfiniteTimeSpan };
            NodeWebAPIClient nodeWebAPIClient = new(httpClient, typeof(WindowsNodeWorkerHost).Assembly.GetName().Version?.ToString(3));

            NodeWorkerLauncher nodeWorkerLauncher = new(path_Worker, NodeProcessorCores());
            NodePackageCache nodePackageCache = new(dataDirectory, new NodeJobChannel(nodeSession, nodeWebAPIClient), Query.ReleasePackageKeys(), func_NodeSettingOptions);
            NodeArtifactCache nodeArtifactCache = new(dataDirectory, nodeWebAPIClient, func_NodeSettingOptions);

            // Always the real server, also in a trial build: the address of a server on this computer proves nothing about the network.
            NodeCanary nodeCanary = new(nodeWorkerLauncher.Start, dataDirectory, workerDirectory, new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri));

            return new WindowsNodeWorkerHost(nodeWorkerLauncher, nodePackageCache, nodeArtifactCache, nodeCanary, Path.Combine(workerDirectory, Constants.FileName.Canary), func_NodeSettingOptions().MaxCpuPercent, workerVersion) { HttpClient = httpClient, NodeOutboxStore = new NodeOutboxStore(dataDirectory) };
        }
    }
}
