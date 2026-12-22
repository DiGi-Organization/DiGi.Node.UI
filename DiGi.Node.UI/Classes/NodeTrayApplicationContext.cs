using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Resources;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The tray application of DiGi Node: one per Windows user, with its icon, its menu and its window.
    /// </summary>
    public class NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<MainWindow>
    {
        private readonly CancellationTokenSource cancellationTokenSource = new();

        private readonly HttpClient? httpClient;

        private readonly NodePairingFlow? nodePairingFlow;

        private readonly NodeSession? nodeSession;

        private readonly string? path_Identity;

        private readonly string? path_Settings;

        private readonly ToolStripMenuItem? toolStripMenuItem_Pause;

        private CancellationTokenSource? cancellationTokenSource_Connection;

        private CancellationTokenSource? cancellationTokenSource_Pairing;

        private bool isPairing;

        private bool? startWithWindows_Applied;

        private Task? task_Connection;

        private Task? task_Pairing;

        private Uri? uri_Pairing;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayApplicationContext"/> class: it reads the data folder, builds the tray, applies Start with Windows and, for a paired machine, starts the connection to the server. A second start and a blocked start do none of this.
        /// </summary>
        /// <param name="dataDirectory">The data folder that holds the settings and the identity.</param>
        /// <param name="showWindowOnStartup">Whether the window is shown: true for a start by the user, false for a start by Windows.</param>
        public NodeTrayApplicationContext(string dataDirectory, bool showWindowOnStartup)
            : base("DiGi Node", new DiGi.UI.Windows.Classes.TrayApplicationContextOptions() { SingleInstanceName = "DiGi.Node.UI", ShowWindowOnStartup = showWindowOnStartup, HideOnMinimize = true, HideOnDeactivate = false })
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || NotifyIcon?.ContextMenuStrip is not ContextMenuStrip contextMenuStrip)
            {
                return;
            }

            SetIcon(SmallIcon());

            // The base menu holds Open, a separator and Exit; these go between Open and the separator.
            toolStripMenuItem_Pause = new ToolStripMenuItem("Pause", null, (object? s, EventArgs e) => TogglePause());
            contextMenuStrip.Items.Insert(1, toolStripMenuItem_Pause);
            contextMenuStrip.Items.Insert(2, new ToolStripMenuItem("Cancel current job") { Enabled = false });
            contextMenuStrip.Items.Insert(3, new ToolStripMenuItem("Open in browser", null, (object? s, EventArgs e) => Open(Address.Nodes)));

            path_Settings = Path.Combine(dataDirectory, FileName.Settings);
            path_Identity = Path.Combine(dataDirectory, FileName.Identity);

            // A redirect is not an answer of the node web API, and a token must not follow one.
            httpClient = new HttpClient(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false })
            {
                BaseAddress = new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri)
            };

            CngNodeKeyStore cngNodeKeyStore = new();
            NodeWebAPIClient nodeWebAPIClient = new(httpClient, typeof(NodeTrayApplicationContext).Assembly.GetName().Version?.ToString(3));

            nodeSession = new NodeSession(cngNodeKeyStore, nodeWebAPIClient, path_Identity);
            nodeSession.StateChanged += OnSessionStateChanged;
            nodePairingFlow = new NodePairingFlow(cngNodeKeyStore, nodeWebAPIClient, path_Identity);

            mainWindow.SetData(Create.NodeSettingOptions(path_Settings), path_Settings, IsPaired());
            mainWindow.NodeSettingOptionsChanged += OnNodeSettingOptionsChanged;
            mainWindow.ConnectRequested += OnConnectRequested;
            mainWindow.PairingCancelRequested += OnPairingCancelRequested;
            mainWindow.PairingPageRequested += OnPairingPageRequested;

            UpdateTray();
            ApplyStartWithWindows();
            StartConnection();

            static Icon? SmallIcon()
            {
                try
                {
                    StreamResourceInfo? streamResourceInfo = System.Windows.Application.GetResourceStream(new Uri(ResourceName.Icon));
                    if (streamResourceInfo?.Stream is not Stream stream)
                    {
                        return null;
                    }

                    using (stream)
                    {
                        return new Icon(stream, SystemInformation.SmallIconSize);
                    }
                }
                catch (IOException)
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Ends the connection and a running pairing and waits a moment for them, so that a cancelled pairing cleans up before the process ends.
        /// </summary>
        public void Stop()
        {
            if (cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            cancellationTokenSource.Cancel();

            List<Task> tasks = [];
            if (task_Connection is not null)
            {
                tasks.Add(task_Connection);
            }

            if (task_Pairing is not null)
            {
                tasks.Add(task_Pairing);
            }

            try
            {
                Task.WaitAll([.. tasks], TimeSpan.FromSeconds(5));
            }
            catch (AggregateException)
            {
                // The requested cancellation.
            }

            httpClient?.Dispose();
        }

        /// <summary>
        /// Creates the window of this application.
        /// </summary>
        /// <returns>The window.</returns>
        protected override MainWindow GetWindow()
        {
            return new MainWindow();
        }

        /// <summary>
        /// Returns the text shown while the pointer rests on the tray icon: the name of the machine and its state.
        /// </summary>
        /// <returns>The text, or null when there is no window.</returns>
        protected override string? GetHoverText()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return null;
            }

            return Query.HoverText(Query.MachineName(mainWindow.NodeSettingOptions), mainWindow.StateText);
        }

        private void ApplyStartWithWindows()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return;
            }

            bool startWithWindows = mainWindow.NodeSettingOptions.StartWithWindows;
            if (startWithWindows == startWithWindows_Applied)
            {
                return;
            }

            if (Modify.SetStartWithWindows(startWithWindows, Environment.ProcessPath, RegistryName.RunSubKey, RegistryName.RunValue))
            {
                startWithWindows_Applied = startWithWindows;
                return;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the Run entry could not be changed to {StartWithWindows}", nameof(NodeTrayApplicationContext), startWithWindows);
            mainWindow.ShowError("Windows did not accept the change of Start with Windows.");
        }

        private void OnNodeSettingOptionsChanged(object? sender, EventArgs e)
        {
            UpdateTray();
            ApplyStartWithWindows();
        }

        private static void Open(string address)
        {
            try
            {
                using Process? process = Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
            }
            catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
            {
                Serilog.Modify.Log(exception, "{Type}: the browser could not be opened", nameof(NodeTrayApplicationContext));
            }
        }

        private bool IsPaired()
        {
            return Create.NodeIdentity(path_Identity) is NodeIdentity nodeIdentity && nodeIdentity.NodeId is not null && !string.IsNullOrWhiteSpace(nodeIdentity.KeyName);
        }

        private async void OnConnectRequested(object? sender, EventArgs e)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodePairingFlow is null || isPairing || cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            isPairing = true;
            uri_Pairing = null;

            using CancellationTokenSource cancellationTokenSource_Temp = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource.Token);
            cancellationTokenSource_Pairing = cancellationTokenSource_Temp;
            CancellationToken cancellationToken = cancellationTokenSource_Temp.Token;

            NodePairingFlowResult? nodePairingFlowResult = null;
            string? message = null;
            try
            {
                mainWindow.ShowPairing();

                // The connection of an earlier pairing must not touch identity.json while the pairing writes it.
                await StopConnectionAsync();

                string machineName = Query.MachineName(mainWindow.NodeSettingOptions);
                Task<NodePairingFlowResult> task = Task.Run(() => nodePairingFlow.PairAsync(machineName, x => mainWindow.Dispatcher.BeginInvoke(() => ShowPairingCode(x, cancellationToken)), cancellationToken), cancellationToken);
                task_Pairing = task;

                nodePairingFlowResult = await task;
                message = nodePairingFlowResult.Message;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the pairing failed", nameof(NodeTrayApplicationContext));
                message = "The pairing failed. The log of DiGi Node says why.";
            }

            isPairing = false;
            cancellationTokenSource_Pairing = null;

            if (cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            if (nodePairingFlowResult?.Status == NodePairingStatus.Paired)
            {
                mainWindow.SetData(mainWindow.NodeSettingOptions, path_Settings, true);
            }

            mainWindow.EndPairing(message);
            UpdateTray();
            StartConnection();
        }

        private void OnPairingCancelRequested(object? sender, EventArgs e)
        {
            cancellationTokenSource_Pairing?.Cancel();
        }

        private void OnPairingPageRequested(object? sender, EventArgs e)
        {
            if (uri_Pairing is not null)
            {
                Open(uri_Pairing.AbsoluteUri);
            }
        }

        private void OnSessionStateChanged(object? sender, EventArgs e)
        {
            Window?.Dispatcher.BeginInvoke(() =>
            {
                MainWindow? mainWindow = Window;
                if (mainWindow is null || nodeSession is null)
                {
                    return;
                }

                mainWindow.SetSessionState(nodeSession.State, nodeSession.MinimumVersion, nodeSession.IsKeyUnavailable);
                UpdateTray();
            });
        }

        private void ShowPairingCode(NodePairingResult nodePairingResult, CancellationToken cancellationToken)
        {
            // The pairing may have ended while this waited for the dispatcher.
            MainWindow? mainWindow = Window;
            if (mainWindow is null || !isPairing || cancellationToken.IsCancellationRequested)
            {
                return;
            }

            uri_Pairing = Query.PairingUri(nodePairingResult.VerificationUri, nodePairingResult.UserCode);
            mainWindow.ShowPairingCode(nodePairingResult.UserCode, uri_Pairing?.AbsoluteUri);

            if (uri_Pairing is not null)
            {
                Open(uri_Pairing.AbsoluteUri);
            }
        }

        private void StartConnection()
        {
            if (nodeSession is null || task_Connection is not null || cancellationTokenSource.IsCancellationRequested || !IsPaired())
            {
                return;
            }

            cancellationTokenSource_Connection = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource.Token);
            CancellationToken cancellationToken = cancellationTokenSource_Connection.Token;
            NodeConnectionLoop nodeConnectionLoop = new(nodeSession);

            task_Connection = Task.Run(() => nodeConnectionLoop.RunAsync(cancellationToken), cancellationToken);
        }

        private async Task StopConnectionAsync()
        {
            CancellationTokenSource? cancellationTokenSource_Temp = cancellationTokenSource_Connection;
            Task? task = task_Connection;
            if (cancellationTokenSource_Temp is null || task is null)
            {
                return;
            }

            cancellationTokenSource_Temp.Cancel();
            try
            {
                await task;
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Temp.IsCancellationRequested)
            {
            }

            cancellationTokenSource_Temp.Dispose();
            cancellationTokenSource_Connection = null;
            task_Connection = null;
        }

        private void TogglePause()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || mainWindow.Apply(x => x.Paused = !x.Paused))
            {
                return;
            }

            // The reason is written in the window, which may be hidden.
            mainWindow.WindowState = System.Windows.WindowState.Normal;
            mainWindow.Show();
            mainWindow.Activate();
        }

        private void UpdateTray()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return;
            }

            NodeTrayState nodeTrayState = mainWindow.TrayState;
            Color? color = Query.IndicatorColor(nodeTrayState);

            SetIndicator(color, TimeSpan.Zero);
            SetIndicatorVisible(color is not null);
            TooltipText = GetHoverText() ?? string.Empty;

            if (toolStripMenuItem_Pause is not null)
            {
                toolStripMenuItem_Pause.Text = mainWindow.NodeSettingOptions.Paused ? "Resume" : "Pause";
            }
        }
    }
}
