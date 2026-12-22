using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Windows;
using Microsoft.Win32;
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

        private readonly NodeWebAPIClient? nodeWebAPIClient;

        private readonly string? path_Identity;

        private readonly string? path_Settings;

        private readonly string? path_State;

        private readonly ToolStripMenuItem? toolStripMenuItem_Pause;

        private readonly WindowsNodeMachine? windowsNodeMachine;

        private CancellationTokenSource? cancellationTokenSource_Connection;

        private CancellationTokenSource? cancellationTokenSource_Pairing;

        private bool isPairing;

        // The heartbeat runs beside the connection loop, on the same token.
        private NodeHeartbeatLoop? nodeHeartbeatLoop;

        private NodeTrayData nodeTrayData = new(false, null);

        private NodeTrayState? nodeTrayState_Indicator;

        private bool? startWithWindows_Applied;

        private Task? task_Connection;

        private Task? task_Heartbeat;

        private Task? task_Pairing;

        private Uri? uri_Pairing;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayApplicationContext"/> class: it reads the data folder, builds the tray, applies Start with Windows and, for a paired machine, starts the connection to the server and the heartbeat. A second start and a blocked start do none of this.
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
            path_State = Path.Combine(dataDirectory, FileName.State);

            // A redirect is not an answer of the node web API, and a token must not follow one.
            httpClient = new HttpClient(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false })
            {
                BaseAddress = new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri)
            };

            CngNodeKeyStore cngNodeKeyStore = new();
            nodeWebAPIClient = new NodeWebAPIClient(httpClient, typeof(NodeTrayApplicationContext).Assembly.GetName().Version?.ToString(3));
            windowsNodeMachine = new WindowsNodeMachine(dataDirectory);

            nodeSession = new NodeSession(cngNodeKeyStore, nodeWebAPIClient, path_Identity);
            nodeSession.StateChanged += OnSessionStateChanged;
            nodePairingFlow = new NodePairingFlow(cngNodeKeyStore, nodeWebAPIClient, path_Identity, nodeMachine: windowsNodeMachine);

            nodeTrayData = Create.NodeTrayData(path_State);

            mainWindow.SetData(Create.NodeSettingOptions(path_Settings), path_Settings, IsPaired());
            mainWindow.SetBudgetNoticeClosed(nodeTrayData.IsBudgetNoticeClosed);
            mainWindow.BudgetNoticeClosed += OnBudgetNoticeClosed;
            mainWindow.NodeSettingOptionsChanged += OnNodeSettingOptionsChanged;
            mainWindow.ConnectRequested += OnConnectRequested;
            mainWindow.PairingCancelRequested += OnPairingCancelRequested;
            mainWindow.PairingPageRequested += OnPairingPageRequested;

            UpdateTray();
            ApplyStartWithWindows();
            StartConnection();
            ReadSpecification();

            // A static event: Stop takes the handler away again.
            SystemEvents.PowerModeChanged += OnPowerModeChanged;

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
        /// Ends the connection, the heartbeat and a running pairing and waits a moment for them, so that a cancelled pairing cleans up before the process ends.
        /// </summary>
        public void Stop()
        {
            if (cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            SystemEvents.PowerModeChanged -= OnPowerModeChanged;

            cancellationTokenSource.Cancel();

            List<Task> tasks = [];
            if (task_Connection is not null)
            {
                tasks.Add(task_Connection);
            }

            if (task_Heartbeat is not null)
            {
                tasks.Add(task_Heartbeat);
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

            // A pause, a limit or a name: the server hears it at once.
            nodeHeartbeatLoop?.Signal();
        }

        private void OnBudgetNoticeClosed(object? sender, EventArgs e)
        {
            Remember(new NodeTrayData(true, nodeTrayData.ProblemReportAddress));
        }

        private void OnHeartbeatChanged(object? sender, EventArgs e)
        {
            Window?.Dispatcher.BeginInvoke(() =>
            {
                MainWindow? mainWindow = Window;

                // News of a loop that was stopped meanwhile is of an earlier pairing.
                if (mainWindow is null || sender is not NodeHeartbeatLoop nodeHeartbeatLoop_Sender || !ReferenceEquals(nodeHeartbeatLoop_Sender, nodeHeartbeatLoop))
                {
                    return;
                }

                NodeHeartbeatResult? nodeHeartbeatResult = nodeHeartbeatLoop_Sender.NodeHeartbeatResult;

                if (nodeHeartbeatLoop_Sender.NodeSpecification is NodeSpecification nodeSpecification)
                {
                    mainWindow.SetSpecification(nodeSpecification);
                }

                mainWindow.SetHeartbeat(nodeHeartbeatLoop_Sender.IsDelivered, nodeHeartbeatLoop_Sender.IsUpdateRequired, nodeHeartbeatLoop_Sender.MinimumVersion, nodeHeartbeatResult?.MinimumWindowsBuild, nodeHeartbeatLoop_Sender.NodeBusyReason);

                if (nodeHeartbeatResult is not null && nodeHeartbeatResult.ProblemReportAddress != nodeTrayData.ProblemReportAddress)
                {
                    Remember(new NodeTrayData(nodeTrayData.IsBudgetNoticeClosed, nodeHeartbeatResult.ProblemReportAddress));
                }

                UpdateTray();
            });
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            // Raised on a thread of Windows. The battery state can change at any of these; a resume also reads the machine again.
            if (e.Mode == PowerModes.Suspend)
            {
                return;
            }

            nodeHeartbeatLoop?.Signal(e.Mode == PowerModes.Resume);
        }

        // Read once at start in the background, for the Windows warning of a machine that is not paired too.
        private void ReadSpecification()
        {
            WindowsNodeMachine? windowsNodeMachine_Temp = windowsNodeMachine;
            if (windowsNodeMachine_Temp is null)
            {
                return;
            }

            _ = Task.Run(() =>
            {
                try
                {
                    NodeSpecification? nodeSpecification = windowsNodeMachine_Temp.Specification();
                    if (nodeSpecification is not null)
                    {
                        Window?.Dispatcher.BeginInvoke(() => Window?.SetSpecification(nodeSpecification));
                    }
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the machine could not be read", nameof(NodeTrayApplicationContext));
                }
            }, cancellationTokenSource.Token);
        }

        private void Remember(NodeTrayData nodeTrayData_New)
        {
            nodeTrayData = nodeTrayData_New;

            if (!nodeTrayData.Write(path_State))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the state file could not be written", nameof(NodeTrayApplicationContext));
            }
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

                string machineName = Environment.MachineName;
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
            // A session again: the heartbeat does not have to sit out its backoff.
            if (nodeSession?.State == NodeSessionState.Connected)
            {
                nodeHeartbeatLoop?.Signal();
            }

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
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodeSession is null || nodeWebAPIClient is null || windowsNodeMachine is null || task_Connection is not null || cancellationTokenSource.IsCancellationRequested || !IsPaired())
            {
                return;
            }

            cancellationTokenSource_Connection = CancellationTokenSource.CreateLinkedTokenSource(cancellationTokenSource.Token);
            CancellationToken cancellationToken = cancellationTokenSource_Connection.Token;
            NodeConnectionLoop nodeConnectionLoop = new(nodeSession);

            task_Connection = Task.Run(() => nodeConnectionLoop.RunAsync(cancellationToken), cancellationToken);

            NodeHeartbeatLoop nodeHeartbeatLoop_New = new(windowsNodeMachine, nodeSession, nodeWebAPIClient, () => mainWindow.NodeSettingOptions);
            nodeHeartbeatLoop_New.HeartbeatChanged += OnHeartbeatChanged;
            nodeHeartbeatLoop = nodeHeartbeatLoop_New;

            task_Heartbeat = Task.Run(() => nodeHeartbeatLoop_New.RunAsync(cancellationToken), cancellationToken);
        }

        private async Task StopConnectionAsync()
        {
            CancellationTokenSource? cancellationTokenSource_Temp = cancellationTokenSource_Connection;
            Task? task = task_Connection;
            if (cancellationTokenSource_Temp is null || task is null)
            {
                return;
            }

            Task? task_Temp = task_Heartbeat;
            nodeHeartbeatLoop = null;

            cancellationTokenSource_Temp.Cancel();
            try
            {
                await Task.WhenAll(task, task_Temp ?? Task.CompletedTask);
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Temp.IsCancellationRequested)
            {
            }

            cancellationTokenSource_Temp.Dispose();
            cancellationTokenSource_Connection = null;
            task_Connection = null;
            task_Heartbeat = null;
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

            // Drawn only when it changes: the heartbeat asks every few seconds and each drawing makes new icons.
            if (nodeTrayState != nodeTrayState_Indicator)
            {
                nodeTrayState_Indicator = nodeTrayState;

                Color? color = Query.IndicatorColor(nodeTrayState);
                SetIndicator(color, TimeSpan.Zero);
                SetIndicatorVisible(color is not null);
            }

            TooltipText = GetHoverText() ?? string.Empty;

            if (toolStripMenuItem_Pause is not null)
            {
                toolStripMenuItem_Pause.Text = mainWindow.NodeSettingOptions.Paused ? "Resume" : "Pause";
            }
        }
    }
}
