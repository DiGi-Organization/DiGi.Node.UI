using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Windows;
using System;
using System.Net.Http;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Removes DiGi Node from this Windows user and from the account while the installer uninstalls it (09 §7). Called on the main thread of the program, which has no window yet.
        /// </summary>
        internal static void Uninstall()
        {
            // Beside the program, which the installer deletes afterwards: a log in the data folder would keep that folder.
            Serilog.Settings.LoggerManager.Directory = AppContext.BaseDirectory;

            using HttpClient httpClient = new(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false }) { BaseAddress = new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri) };
            NodeWebAPIClient nodeWebAPIClient = new(httpClient, typeof(Modify).Assembly.GetName().Version?.ToString(3));

            NodeUninstallFlow nodeUninstallFlow = new(new CngNodeKeyStore(), nodeWebAPIClient, Query.DataDirectory());
            nodeUninstallFlow.Run(Query.IsUninstallSilent(Query.ParentCommandLine()) ? null : (size, timeSpan) =>
            {
                UninstallWindow uninstallWindow = new(size, timeSpan);
                uninstallWindow.ShowDialog();
                return uninstallWindow.IsKept;
            });
        }
    }
}
