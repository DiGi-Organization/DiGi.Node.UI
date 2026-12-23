using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using DiGi.Node.UI.Windows;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Resources;
using System.Windows.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The tray application of DiGi Node: one per Windows user, with its icon, its menu and its window.
    /// <para>With a host of workers it runs jobs: it shows them, holds idle sleep off, and gives them up when the computer sleeps, the session ends or the user exits (16 §6.3). Without one it never claims a job.</para>
    /// </summary>
    public class NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<MainWindow>
    {
        private readonly CancellationTokenSource cancellationTokenSource = new();

        private readonly string? directory_Data;

        private readonly HttpClient? httpClient;

        private readonly NodePairingFlow? nodePairingFlow;

        private readonly NodeSession? nodeSession;

        private readonly NodeWebAPIClient? nodeWebAPIClient;

        private readonly NodePowerRequest? nodePowerRequest;

        private readonly WindowsNodeRunTurn? nodeRunTurn;

        private readonly INodeWorkerHost? nodeWorkerHost;

        private readonly INodeToaster? nodeToaster;

        private readonly NodeKeyListUpdater? nodeKeyListUpdater;

        private readonly NodeUpdater? nodeUpdater;

        private readonly DispatcherTimer? dispatcherTimer_Logs;

        private readonly DispatcherTimer? dispatcherTimer_Offline;

        private readonly DispatcherTimer? dispatcherTimer_Update;

        private readonly string? path_Identity;

        private readonly CngNodeKeyStore? nodeKeyStore;

        private readonly string? path_Settings;

        private readonly string? path_State;

        private readonly ToolStripMenuItem? toolStripMenuItem_Cancel;

        private readonly ToolStripItem? toolStripItem_Exit;

        private readonly ToolStripMenuItem? toolStripMenuItem_Pause;

        private readonly ToolStripMenuItem? toolStripMenuItem_Update;

        private readonly WindowsNodeMachine? windowsNodeMachine;

        private CancellationTokenSource? cancellationTokenSource_Connection;

        private CancellationTokenSource? cancellationTokenSource_Pairing;

        private bool isAnimated;

        private bool isExitAsked;

        private bool isPairing;

        private bool isSessionEnding;

        private bool isInstalling;

        // Since when the update the jobs make room for is not ready.
        private long? updateMissingAt;

        private bool isUpdatingEvents;

        // 1 while an update of the jobs waits for the dispatcher: a job reports more often than a window is drawn.
        private int jobsUpdate;

        // The heartbeat runs beside the connection loop, on the same token.
        private NodeHeartbeatLoop? nodeHeartbeatLoop;

        // The jobs of the connection, or null without a host of workers.
        private NodeJobManager? nodeJobManager;

        // The events about the machine of the connection, or null without one.
        private NodeEventFeed? nodeEventFeed;

        private NodeTrayData nodeTrayData = new(false, null);

        private NodeTrayState? nodeTrayState_Indicator;

        private bool? startWithWindows_Applied;

        private Task? task_Connection;

        private Task? task_Events;

        private Task? task_Heartbeat;

        private Task? task_Jobs;

        private Task? task_Pairing;

        private readonly Task? task_KeyList;

        private readonly Task? task_Updates;

        private Uri? uri_Pairing;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayApplicationContext"/> class: it reads the data folder, builds the tray, applies Start with Windows and, for a paired machine, starts the connection to the server and the heartbeat. A second start and a blocked start do none of this.
        /// </summary>
        /// <param name="dataDirectory">The data folder that holds the settings and the identity.</param>
        /// <param name="showWindowOnStartup">Whether the window is shown: true for a start by the user, false for a start by Windows.</param>
        /// <param name="func_NodeWorkerHost">Creates the part that runs packages, from the session and the current settings, or null when this version has none. It is called once, not for a second or blocked start, and the host ends with this context.</param>
        /// <param name="nodeToaster">Shows the toasts of the events, or null for none. The application disposes it through this context.</param>
        /// <param name="func_NodeUpdater">Creates what looks for updates, or null when nothing does. It is called once, not for a second or blocked start, and the updater ends with this context.</param>
        /// <param name="func_NodeKeyListUpdater">Creates what keeps the list of server keys, or null when nothing does. It is called once, not for a second or blocked start, and ends with this context.</param>
        public NodeTrayApplicationContext(string dataDirectory, bool showWindowOnStartup, Func<NodeSession, Func<NodeSettingOptions>, INodeWorkerHost?>? func_NodeWorkerHost = null, INodeToaster? nodeToaster = null, Func<NodeUpdater?>? func_NodeUpdater = null, Func<NodeKeyListUpdater?>? func_NodeKeyListUpdater = null)
            : base("DiGi Node", new DiGi.UI.Windows.Classes.TrayApplicationContextOptions() { SingleInstanceName = ProductName.Id + ".UI", ShowWindowOnStartup = showWindowOnStartup, HideOnMinimize = true, HideOnDeactivate = false })
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || NotifyIcon?.ContextMenuStrip is not ContextMenuStrip contextMenuStrip)
            {
                return;
            }

            this.nodeToaster = nodeToaster;
            nodeUpdater = func_NodeUpdater?.Invoke();
            nodeKeyListUpdater = func_NodeKeyListUpdater?.Invoke();
            directory_Data = dataDirectory;

            Icon? icon = SmallIcon();
            SetIcon(icon);
            SetAnimationIcons(Create.AnimationIcons(icon), Timing.AnimationFrame);

            // The base Exit ends at once: it is taken out, and ours asks about the running jobs before it uses it.
            toolStripItem_Exit = contextMenuStrip.Items[contextMenuStrip.Items.Count - 1];
            contextMenuStrip.Items.Remove(toolStripItem_Exit);
            contextMenuStrip.Items.Add("Exit", null, (object? s, EventArgs e) => ExitJobs(toolStripItem_Exit));

            // The base menu holds Open, a separator and Exit; these go between Open and the separator.
            toolStripMenuItem_Pause = new ToolStripMenuItem("Pause", null, (object? s, EventArgs e) => TogglePause());
            contextMenuStrip.Items.Insert(1, toolStripMenuItem_Pause);
            toolStripMenuItem_Cancel = new ToolStripMenuItem("Cancel current job", null, (object? s, EventArgs e) => CancelCurrentJob()) { Enabled = false };
            contextMenuStrip.Items.Insert(2, toolStripMenuItem_Cancel);
            toolStripMenuItem_Update = new ToolStripMenuItem("Update and restart", null, (object? s, EventArgs e) => InstallUpdate(false)) { Visible = false };
            contextMenuStrip.Items.Insert(3, toolStripMenuItem_Update);
            contextMenuStrip.Items.Insert(4, new ToolStripMenuItem("Open in browser", null, (object? s, EventArgs e) => Open(Address.Nodes)));

            path_Settings = Path.Combine(dataDirectory, FileName.Settings);
            path_Identity = Path.Combine(dataDirectory, FileName.Identity);
            path_State = Path.Combine(dataDirectory, FileName.State);

            // A redirect is not an answer of the node web API, and a token must not follow one. The client sets a limit for each request, and a part of an output may take longer than any fixed one.
            httpClient = new HttpClient(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false })
            {
                BaseAddress = new Uri(DiGi.Node.Constants.Default.NodeWebAPIUri),
                Timeout = System.Threading.Timeout.InfiniteTimeSpan
            };

            CngNodeKeyStore cngNodeKeyStore = new();
            nodeKeyStore = cngNodeKeyStore;
            nodeWebAPIClient = new NodeWebAPIClient(httpClient, typeof(NodeTrayApplicationContext).Assembly.GetName().Version?.ToString(3));
            windowsNodeMachine = new WindowsNodeMachine(dataDirectory);

            nodeSession = new NodeSession(cngNodeKeyStore, nodeWebAPIClient, path_Identity);
            nodeSession.StateChanged += OnSessionStateChanged;
            nodePairingFlow = new NodePairingFlow(cngNodeKeyStore, nodeWebAPIClient, path_Identity, nodeMachine: windowsNodeMachine);

            nodeTrayData = Create.NodeTrayData(path_State);

            // Its first look at the settings needs them read.
            mainWindow.SetData(Create.NodeSettingOptions(path_Settings), path_Settings, IsPaired());

            nodeWorkerHost = func_NodeWorkerHost?.Invoke(nodeSession, () => mainWindow.NodeSettingOptions);
            if (nodeWorkerHost is not null)
            {
                nodeRunTurn = new WindowsNodeRunTurn();
                nodePowerRequest = new NodePowerRequest(new WindowInteropHelper(mainWindow).EnsureHandle());
            }

            mainWindow.SetBudgetNoticeClosed(nodeTrayData.IsBudgetNoticeClosed);
            mainWindow.BudgetNoticeClosed += OnBudgetNoticeClosed;
            mainWindow.NodeSettingOptionsChanged += OnNodeSettingOptionsChanged;
            mainWindow.ConnectRequested += OnConnectRequested;
            mainWindow.RemoveRequested += OnRemoveRequested;
            mainWindow.PairingCancelRequested += OnPairingCancelRequested;
            mainWindow.PairingPageRequested += OnPairingPageRequested;
            mainWindow.JobCancelRequested += OnJobCancelRequested;
            mainWindow.JobHandBackRequested += OnJobHandBackRequested;
            mainWindow.MeasureRequested += OnMeasureRequested;
            mainWindow.SetWorkerHost(nodeWorkerHost is not null, nodeWorkerHost?.SandboxOk);
            mainWindow.SetVersion(nodeWebAPIClient.ApplicationVersion);
            mainWindow.LogsFolderRequested += OnLogsFolderRequested;
            mainWindow.CopyDiagnosticsRequested += OnCopyDiagnosticsRequested;
            mainWindow.ReportProblemRequested += OnReportProblemRequested;
            mainWindow.UpdateRequested += (s, e) => InstallUpdate(false);
            mainWindow.UpdateWaitEndRequested += (s, e) => WaitForJobs(null);

            if (nodeToaster is not null)
            {
                nodeToaster.Activated += OnToastActivated;
            }

            SweepLogs();
            dispatcherTimer_Logs = new DispatcherTimer { Interval = Timing.LogSweep };
            dispatcherTimer_Logs.Tick += (s, e) => SweepLogs();
            dispatcherTimer_Logs.Start();

            // Runs only while a job is offline: nothing else tells the window that a minute went by.
            dispatcherTimer_Offline = new DispatcherTimer { Interval = Timing.OfflineRefresh };
            dispatcherTimer_Offline.Tick += (s, e) => UpdateJobs();

            UpdateTray();
            ApplyStartWithWindows();
            StartConnection();
            ReadSpecification();

            if (nodeKeyListUpdater is not null)
            {
                CancellationToken cancellationToken_KeyList = cancellationTokenSource.Token;
                task_KeyList = Task.Run(() => nodeKeyListUpdater.RunAsync(cancellationToken_KeyList), cancellationToken_KeyList);
            }

            if (nodeUpdater is not null)
            {
                nodeUpdater.Changed += (s, e) => Window?.Dispatcher.BeginInvoke(() => LookAtUpdate());
                dispatcherTimer_Update = new DispatcherTimer { Interval = Timing.UpdateLook };
                dispatcherTimer_Update.Tick += (s, e) => LookAtUpdate();
                dispatcherTimer_Update.Start();
                LookAtUpdate();

                CancellationToken cancellationToken = cancellationTokenSource.Token;
                task_Updates = Task.Run(() => nodeUpdater.RunAsync(cancellationToken), cancellationToken);
            }

            // Static events: Stop takes the handlers away again.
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
        /// Says that the Windows session does end: the jobs are given up as for a shutdown and everything stops before this returns.
        /// </summary>
        public void SessionEnded()
        {
            isSessionEnding = true;
            Stop();
        }

        /// <summary>
        /// Gives the running jobs up, ends the connection, the heartbeat and a running pairing and waits a moment for them, so that a cancelled pairing cleans up before the process ends.
        /// </summary>
        public void Stop()
        {
            if (cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
            dispatcherTimer_Logs?.Stop();
            dispatcherTimer_Offline?.Stop();
            dispatcherTimer_Update?.Stop();
            nodeToaster?.Dispose();

            // Before anything is cancelled: the abandon needs the session and the connection.
            ShutdownJobs(isSessionEnding ? NodeJobReason.Shutdown : NodeJobReason.NodeExit);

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

            if (task_Jobs is not null)
            {
                tasks.Add(task_Jobs);
            }

            if (task_Pairing is not null)
            {
                tasks.Add(task_Pairing);
            }

            if (task_Events is not null)
            {
                tasks.Add(task_Events);
            }

            if (task_KeyList is not null)
            {
                tasks.Add(task_KeyList);
            }

            if (task_Updates is not null)
            {
                tasks.Add(task_Updates);
            }

            try
            {
                Task.WaitAll([.. tasks], TimeSpan.FromSeconds(5));
            }
            catch (AggregateException)
            {
                // The requested cancellation.
            }

            nodeJobManager?.Dispose();
            (nodeWorkerHost as IDisposable)?.Dispose();
            nodeEventFeed?.Dispose();
            nodeUpdater?.Dispose();
            nodeKeyListUpdater?.Dispose();
            nodeRunTurn?.Dispose();
            nodePowerRequest?.Dispose();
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

            string stateText = mainWindow.StateText;

            NodeJobManager? nodeJobManager_Temp = nodeJobManager;
            if (nodeJobManager_Temp?.IsRunning == true && Query.JobText(nodeJobManager_Temp.Jobs().FirstOrDefault()) is string text_Job)
            {
                stateText = (nodeJobManager_Temp.IsSlowed ? "Running slowly while you use this PC" : stateText) + " \u2014 " + text_Job;
            }

            return Query.HoverText(Query.MachineName(mainWindow.NodeSettingOptions), stateText);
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

            // A pause, a limit or a name: the server hears it at once, and the jobs follow it.
            nodeHeartbeatLoop?.Signal();
            nodeJobManager?.Wake();

            // Keep awake and the age of the logs count at once too; the quiet toasts are read when one is shown.
            QueueJobsUpdate();
            SweepLogs();
        }

        private void OnBudgetNoticeClosed(object? sender, EventArgs e)
        {
            Remember(new NodeTrayData(true, nodeTrayData.ProblemReportAddress, nodeTrayData.WaitingUpdateVersion, nodeTrayData.TriedUpdateVersion));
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
                mainWindow.SetNextMinimumVersion(nodeHeartbeatResult?.NextMinimumVersion, nodeHeartbeatResult?.NextMinimumVersionAt);
                nodeKeyListUpdater?.Request(nodeHeartbeatResult?.KeyListSerial ?? 0);
                nodeUpdater?.Request(nodeHeartbeatResult?.LatestVersion);
                nodeUpdater?.Request(nodeHeartbeatLoop_Sender.MinimumVersion);

                if (nodeHeartbeatResult is not null && nodeHeartbeatResult.ProblemReportAddress != nodeTrayData.ProblemReportAddress)
                {
                    Remember(new NodeTrayData(nodeTrayData.IsBudgetNoticeClosed, nodeHeartbeatResult.ProblemReportAddress, nodeTrayData.WaitingUpdateVersion, nodeTrayData.TriedUpdateVersion));
                }

                UpdateTray();

                if (nodeEventFeed is null || cancellationTokenSource_Connection is null)
                {
                    return;
                }

                // A heartbeat with a code, such as an update required, says nothing about the events.
                if (nodeHeartbeatLoop_Sender.IsDelivered == true && nodeHeartbeatResult is { Code: null } && (nodeEventFeed.IsRead != true || nodeEventFeed.IsBehind(nodeHeartbeatResult.EventSerial)))
                {
                    UpdateEvents(nodeEventFeed, nodeHeartbeatResult.EventSerial, cancellationTokenSource_Connection.Token);
                }
                else if (nodeHeartbeatLoop_Sender.IsDelivered == false && nodeEventFeed.NodeEvents() is null)
                {
                    mainWindow.SetNodeEvents(null);
                }
            });
        }

        // Reads what is new about this machine, toasts it and shows the list. One read at a time: the next heartbeat asks again.
        private async void UpdateEvents(NodeEventFeed nodeEventFeed_Update, long eventSerial, CancellationToken cancellationToken_Connection)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || isUpdatingEvents)
            {
                return;
            }

            isUpdatingEvents = true;
            try
            {
                await mainWindow.LoadNodeEventsAsync(async cancellationToken =>
                {
                    using CancellationTokenSource cancellationTokenSource_Linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, cancellationToken_Connection);
                    CancellationToken cancellationToken_Linked = cancellationTokenSource_Linked.Token;
                    bool quietWhileWorking = mainWindow.NodeSettingOptions.QuietWhileWorking;

                    Task<List<NodeEvent>> task = Task.Run(() => nodeEventFeed_Update.UpdateAsync(eventSerial, quietWhileWorking, cancellationToken_Linked), cancellationToken_Linked);
                    task_Events = task;

                    List<NodeEvent> nodeEvents_New = await task;

                    // The connection may have ended meanwhile: its events are not shown for the next one.
                    cancellationToken_Connection.ThrowIfCancellationRequested();

                    ShowToasts(nodeEvents_New);

                    return nodeEventFeed_Update.NodeEvents();
                });

                if (nodeEventFeed_Update.IsRead == false && ReferenceEquals(nodeEventFeed_Update, nodeEventFeed))
                {
                    mainWindow.SetNodeEvents(nodeEventFeed_Update.NodeEvents(), true);
                }
            }
            finally
            {
                isUpdatingEvents = false;
            }
        }

        private void ShowToasts(List<NodeEvent> nodeEvents)
        {
            foreach (string toastXml in Query.ToastXmls(nodeEvents))
            {
                nodeToaster?.Show(toastXml);
            }
        }

        private void OnToastActivated(object? sender, Guid e)
        {
            // Raised on a thread of Windows.
            Window?.Dispatcher.BeginInvoke(() =>
            {
                ShowMainWindow();
                Window?.ShowNodeEvent(e);
            });
        }

        private void ShowMainWindow()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return;
            }

            mainWindow.WindowState = System.Windows.WindowState.Normal;
            mainWindow.Show();
            mainWindow.Activate();
        }

        // Old days of the log get the name of the application and go after LogDays (08 §7).
        private void SweepLogs()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || directory_Data is null)
            {
                return;
            }

            string logDirectory = Path.Combine(directory_Data, DirectoryName.Logs);
            int logDays = mainWindow.NodeSettingOptions.LogDays;

            _ = Task.Run(() => Modify.SweepLogs(logDirectory, logDays, DateTime.Now));
        }

        private string DiagnosticsText()
        {
            MainWindow mainWindow = Window!;

            NodeDiagnostics nodeDiagnostics = new()
            {
                CreatedAt = DateTimeOffset.Now,
                ApplicationVersion = nodeWebAPIClient?.ApplicationVersion,
                WorkerVersion = nodeWorkerHost?.WorkerVersion,
                RuntimeApi = nodeWorkerHost?.RuntimeApi,
                OsVersion = Environment.OSVersion.Version.ToString(),
                HasWorkerHost = nodeWorkerHost is not null,
                SandboxOk = nodeWorkerHost?.SandboxOk,
                NodeSessionState = mainWindow.NodeSessionState,
                IsDelivered = nodeHeartbeatLoop?.IsDelivered,
                NodeBusyReason = nodeHeartbeatLoop?.NodeBusyReason ?? NodeBusyReason.Undefined,
                IsPaused = mainWindow.NodeSettingOptions.Paused,
                NodeJobInfos = nodeJobManager?.Jobs(),
                LogLines = directory_Data is null ? null : Query.LogLines(Path.Combine(directory_Data, DirectoryName.Logs), 200)
            };

            return Query.DiagnosticsText(nodeDiagnostics)!;
        }

        private void OnLogsFolderRequested(object? sender, EventArgs e)
        {
            if (directory_Data is null)
            {
                return;
            }

            string logDirectory = Path.Combine(directory_Data, DirectoryName.Logs);
            try
            {
                Directory.CreateDirectory(logDirectory);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the folder of the logs could not be created", nameof(NodeTrayApplicationContext));
                return;
            }

            Open(logDirectory);
        }

        private void OnCopyDiagnosticsRequested(object? sender, EventArgs e)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return;
            }

            mainWindow.ShowNotice(null);
            mainWindow.ShowError(null);
            try
            {
                System.Windows.Clipboard.SetText(DiagnosticsText());
                mainWindow.ShowNotice("The diagnostics are on the clipboard. They can show machine and script names, so never put them in a public issue.");
            }
            catch (ExternalException exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the clipboard could not be written", nameof(NodeTrayApplicationContext));
                mainWindow.ShowError("The diagnostics could not be copied. Try again, or use Report problem.");
            }
        }

        private void OnReportProblemRequested(object? sender, EventArgs e)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null)
            {
                return;
            }

            ProblemReportWindow problemReportWindow = new(DiagnosticsText(), nodeTrayData.ProblemReportAddress, "DiGi Node problem report (version " + (nodeWebAPIClient?.ApplicationVersion ?? "unknown") + ")");
            if (mainWindow.IsVisible)
            {
                problemReportWindow.Owner = mainWindow;
                problemReportWindow.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            }

            problemReportWindow.ShowDialog();
        }

        private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            // Raised on a thread of Windows. The battery state can change at any of these; a resume also reads the machine again.
            if (e.Mode == PowerModes.Suspend)
            {
                // Windows gives a moment before it sleeps: the jobs are given up in it, with the workers kept.
                NodeJobManager? nodeJobManager_Temp = nodeJobManager;
                if (nodeJobManager_Temp?.IsRunning == true)
                {
                    Wait(() => nodeJobManager_Temp.SuspendAsync());
                }

                return;
            }

            nodeHeartbeatLoop?.Signal(e.Mode == PowerModes.Resume);
            nodeJobManager?.Wake();
            QueueJobsUpdate();
        }

        private void OnJobActivityChanged(object? sender, EventArgs e)
        {
            // The server hears of a new or an ended job at once.
            nodeHeartbeatLoop?.Signal();
            QueueJobsUpdate();
        }

        private void OnJobsChanged(object? sender, EventArgs e)
        {
            QueueJobsUpdate();
        }

        private void OnJobResumed(object? sender, string e)
        {
            Window?.Dispatcher.BeginInvoke(() => Window?.ShowResumed(e));
        }

        private void OnJobCancelRequested(object? sender, Guid e)
        {
            nodeJobManager?.Cancel(e);
        }

        private void OnMeasureRequested(object? sender, EventArgs e)
        {
            nodeJobManager?.RequestBenchmark();
        }

        private void OnJobHandBackRequested(object? sender, Guid e)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodeJobManager?.Jobs().Find(x => x.JobId == e) is not NodeJobInfo nodeJobInfo)
            {
                return;
            }

            string text = string.Format(CultureInfo.CurrentCulture, "Hand '{0}' back? It stops here, and another computer takes it.", nodeJobInfo.Name);
            if (System.Windows.MessageBox.Show(mainWindow, text, "DiGi Node", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question, System.Windows.MessageBoxResult.No) == System.Windows.MessageBoxResult.Yes)
            {
                nodeJobManager?.HandBack(e);
            }
        }

        private void CancelCurrentJob()
        {
            if (nodeJobManager?.Jobs().FirstOrDefault() is NodeJobInfo nodeJobInfo)
            {
                nodeJobManager?.Cancel(nodeJobInfo.JobId);
            }
        }

        private async void ExitJobs(ToolStripItem toolStripItem_Exit)
        {
            if (isExitAsked)
            {
                return;
            }

            isExitAsked = true;
            try
            {
                NodeJobManager? nodeJobManager_Temp = nodeJobManager;
                if (nodeJobManager_Temp?.IsRunning == true)
                {
                    ExitWindow exitWindow = new(nodeJobManager_Temp.HasUnrestartableJob);
                    exitWindow.ShowDialog();

                    if (exitWindow.NodeExitChoice == NodeExitChoice.Undefined)
                    {
                        return;
                    }

                    if (exitWindow.NodeExitChoice == NodeExitChoice.HandBack)
                    {
                        await Task.Run(() => nodeJobManager_Temp.ShutdownAsync(NodeJobReason.NodeExit));
                    }
                    else
                    {
                        await Task.Run(() => nodeJobManager_Temp.CancelAllAsync());
                    }
                }
            }
            catch (Exception exception)
            {
                // The user asked to exit: the journal and the outbox keep what did not get through.
                Serilog.Modify.Log(exception, "{Type}: the jobs could not be ended before the exit", nameof(NodeTrayApplicationContext));
            }
            finally
            {
                isExitAsked = false;
            }

            toolStripItem_Exit.PerformClick();
        }

        private void ShutdownJobs(NodeJobReason nodeJobReason)
        {
            NodeJobManager? nodeJobManager_Temp = nodeJobManager;
            if (nodeJobManager_Temp is not null)
            {
                Wait(() => nodeJobManager_Temp.ShutdownAsync(nodeJobReason));
            }
        }

        // Waited on a thread of the pool, so that nothing waits for the thread that waits.
        private static void Wait(Func<Task> func)
        {
            try
            {
                Task.Run(func).Wait(Timing.ShutdownWait);
            }
            catch (AggregateException aggregateException)
            {
                Serilog.Modify.Log(aggregateException, "{Type}: the jobs could not be given up", nameof(NodeTrayApplicationContext));
            }
        }

        private void QueueJobsUpdate()
        {
            if (Interlocked.Exchange(ref jobsUpdate, 1) == 0)
            {
                Window?.Dispatcher.BeginInvoke(() => UpdateJobs());
            }
        }

        private void UpdateJobs()
        {
            Interlocked.Exchange(ref jobsUpdate, 0);

            MainWindow? mainWindow = Window;
            if (mainWindow is null || cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            NodeJobManager? nodeJobManager_Temp = nodeJobManager;
            List<NodeJobInfo> nodeJobInfos = nodeJobManager_Temp?.Jobs() ?? [];
            bool isRunning = nodeJobManager_Temp?.IsRunning == true;

            mainWindow.SetWorkerHost(nodeWorkerHost is not null, nodeWorkerHost?.SandboxOk);
            mainWindow.SetMeasuring(nodeJobManager_Temp?.IsMeasuring == true, nodeJobManager_Temp?.IsBenchmarkRequested == true);
            mainWindow.SetJobs(nodeJobInfos, isRunning, nodeJobManager_Temp?.IsSending == true);

            if (dispatcherTimer_Offline is not null)
            {
                dispatcherTimer_Offline.IsEnabled = nodeJobInfos.Exists(x => x.IsOffline);
            }

            nodePowerRequest?.KeepAwake(nodeJobManager_Temp?.IsKeepAwakeWanted == true);
            nodePowerRequest?.BlockShutdown(isRunning ? Query.ShutdownBlockText(nodeJobInfos) : null);

            if (isRunning != isAnimated)
            {
                isAnimated = isRunning;
                SetAnimated(isRunning);
            }

            if (toolStripMenuItem_Cancel is not null)
            {
                toolStripMenuItem_Cancel.Enabled = nodeJobInfos.Count > 0 && !nodeJobInfos[0].IsStopping;
            }

            UpdateTray();

            if (!isRunning && nodeTrayData.WaitingUpdateVersion is not null)
            {
                LookAtUpdate();
            }
        }

        // Shows the ready update, and installs it when it is due without a click (09 §5).
        private void LookAtUpdate()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodeUpdater is null || isInstalling || cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            // Installed meanwhile, or taken back by the server: nothing is left to wait for.
            if (nodeTrayData.WaitingUpdateVersion is string version_Waiting && (!DiGi.Node.Query.IsVersionNewer(version_Waiting, nodeUpdater.InstalledVersion) || nodeUpdater.IsUpToDate))
            {
                WaitForJobs(null);
                return;
            }

            string? version = nodeUpdater.ReadyVersion;
            bool isWaiting = nodeTrayData.WaitingUpdateVersion is not null;

            // An update that cannot be loaded must not keep the machine without jobs.
            updateMissingAt = isWaiting && version is null ? updateMissingAt ?? Stopwatch.GetTimestamp() : null;
            if (updateMissingAt is long timestamp && Stopwatch.GetElapsedTime(timestamp) >= Timing.UpdateWait)
            {
                WaitForJobs(null);
                return;
            }

            mainWindow.SetUpdate(version, isWaiting, false);
            if (toolStripMenuItem_Update is not null)
            {
                toolStripMenuItem_Update.Visible = version is not null;
            }

            UpdateTray();

            NodeJobManager? nodeJobManager_Temp = nodeJobManager;
            bool isOccupied = isExitAsked || isPairing || nodeJobManager_Temp?.IsRunning == true || nodeJobManager_Temp?.IsMeasuring == true;
            bool isWindowOpen = System.Windows.Application.Current?.Windows.OfType<System.Windows.Window>().Any(x => x.IsVisible) == true;
            if (Query.IsUpdateDue(version, isWaiting, isOccupied, mainWindow.NodeSettingOptions.UpdateWhenIdle, nodeTrayData.TriedUpdateVersion, isWindowOpen, version is not null && nodeJobManager_Temp?.IsResultWaiting == true))
            {
                InstallUpdate(true);
            }
        }

        // The version to install when the jobs end, or null to take jobs again. It is kept over a restart of the tray.
        private void WaitForJobs(string? version)
        {
            Remember(new NodeTrayData(nodeTrayData.IsBudgetNoticeClosed, nodeTrayData.ProblemReportAddress, version, nodeTrayData.TriedUpdateVersion));
            if (nodeJobManager is not null)
            {
                nodeJobManager.IsDraining = version is not null;
            }

            nodeHeartbeatLoop?.Signal();
            LookAtUpdate();
        }

        // Checks the update, ends the jobs, tells the server, starts the installation and exits. Whatever fails before the last step leaves the tray running.
        private async void InstallUpdate(bool isAutomatic)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodeUpdater?.ReadyVersion is not string version || isInstalling || isExitAsked || cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            bool isCancelChosen = false;
            if (nodeJobManager?.IsRunning == true)
            {
                if (isAutomatic)
                {
                    return;
                }

                NodeUpdateChoice nodeUpdateChoice;
                isExitAsked = true;
                try
                {
                    UpdateWindow updateWindow = new(version);
                    updateWindow.ShowDialog();
                    nodeUpdateChoice = updateWindow.NodeUpdateChoice;
                }
                finally
                {
                    isExitAsked = false;
                }

                if (nodeUpdateChoice == NodeUpdateChoice.WhenFinished)
                {
                    WaitForJobs(version);
                }

                if (nodeUpdateChoice != NodeUpdateChoice.Cancel || cancellationTokenSource.IsCancellationRequested)
                {
                    return;
                }

                isCancelChosen = true;
            }

            isInstalling = true;
            if (nodeJobManager is not null)
            {
                // From here on no job starts; one that started just before is seen below.
                nodeJobManager.IsDraining = true;
            }

            mainWindow.ShowError(null);
            mainWindow.SetUpdate(version, false, true);
            bool isStopped = false;
            bool isStarted = false;
            bool isPostponed = false;
            CancellationToken cancellationToken = cancellationTokenSource.Token;
            try
            {
                // Before any job is stopped for it.
                if (await Task.Run(() => nodeUpdater.VerifyAsync(cancellationToken), cancellationToken))
                {
                    isPostponed = isAutomatic && nodeJobManager?.IsRunning == true;

                    // Written first: an installation that fails starts this version again, which must not try the same by itself without end.
                    bool isRemembered = !isPostponed && Remember(new NodeTrayData(nodeTrayData.IsBudgetNoticeClosed, nodeTrayData.ProblemReportAddress, null, version));
                    if (isRemembered || !isAutomatic)
                    {
                        if (nodeJobManager is NodeJobManager nodeJobManager_Temp)
                        {
                            isStopped = true;

                            // Only what the user agreed to is canceled; a job that started meanwhile is kept and goes on after the update.
                            await Task.Run(() => isCancelChosen ? nodeJobManager_Temp.CancelAllAsync(cancellationToken) : nodeJobManager_Temp.ShutdownAsync(NodeJobReason.NodeExit, cancellationToken), cancellationToken);
                        }

                        if (nodeHeartbeatLoop is NodeHeartbeatLoop nodeHeartbeatLoop_Temp)
                        {
                            isStopped = true;
                            await nodeHeartbeatLoop_Temp.TellUpdatingAsync(Timing.UpdateTell, cancellationToken);
                        }

                        // A window that was hidden stays hidden after the restart.
                        string[] arguments = mainWindow.IsVisible ? [] : [Argument.Autostart];
                        isStarted = await Task.Run(() => nodeUpdater.InstallAsync(isAutomatic, arguments, cancellationToken), cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the update could not be installed", nameof(NodeTrayApplicationContext));
            }

            if (isStarted)
            {
                toolStripItem_Exit?.PerformClick();
                return;
            }

            isInstalling = false;
            if (!isPostponed)
            {
                // Neither waited for nor started by itself again: a click still does it.
                Remember(new NodeTrayData(nodeTrayData.IsBudgetNoticeClosed, nodeTrayData.ProblemReportAddress, null, version));
            }

            if (isStopped)
            {
                // The jobs and the heartbeat were ended for the update: both start anew.
                await StopConnectionAsync();
                StartConnection();
            }

            if (nodeJobManager is not null)
            {
                nodeJobManager.IsDraining = nodeTrayData.WaitingUpdateVersion is not null;
            }

            if (!isAutomatic)
            {
                mainWindow.ShowError("The update could not be installed. DiGi Node loads it again; try once more in a few minutes.");
            }

            LookAtUpdate();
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
                        // The heartbeat may have shown the one with the measured speed already.
                        Window?.Dispatcher.BeginInvoke(() => Window?.SetSpecification(nodeHeartbeatLoop?.NodeSpecification ?? nodeSpecification));
                    }
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: the machine could not be read", nameof(NodeTrayApplicationContext));
                }
            }, cancellationTokenSource.Token);
        }

        private bool Remember(NodeTrayData nodeTrayData_New)
        {
            nodeTrayData = nodeTrayData_New;

            if (nodeTrayData.Write(path_State))
            {
                return true;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the state file could not be written", nameof(NodeTrayApplicationContext));
            return false;
        }

        private static void Open(string address)
        {
            try
            {
                using Process? process = Process.Start(new ProcessStartInfo(address) { UseShellExecute = true });
            }
            catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
            {
                Serilog.Modify.Log(exception, "{Type}: the address or folder could not be opened", nameof(NodeTrayApplicationContext));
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

        private async void OnRemoveRequested(object? sender, EventArgs e)
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || nodeKeyStore is null || nodeWebAPIClient is null || path_Identity is null || isPairing || cancellationTokenSource.IsCancellationRequested)
            {
                return;
            }

            const string question = "Remove this machine from your DiGi account? It gets no more jobs, and connecting it again needs a new pairing.";
            if (System.Windows.MessageBox.Show(mainWindow, question, "DiGi Node", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning, System.Windows.MessageBoxResult.No) != System.Windows.MessageBoxResult.Yes)
            {
                return;
            }

            // Checked before any job is stopped: a file that cannot be read means nothing is removed.
            if (Query.FileText(path_Identity) is null)
            {
                System.Windows.MessageBox.Show(mainWindow, "This machine was not removed: DiGi Node could not read its own files. Try again.", "DiGi Node", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            // Nothing else may connect or pair while the identity is being removed.
            isPairing = true;
            try
            {
                nodeJobManager?.Drop();
                await StopConnectionAsync();

                NodeRemovalFlow nodeRemovalFlow = new(nodeKeyStore, nodeWebAPIClient, path_Identity);
                CancellationToken cancellationToken = cancellationTokenSource.Token;
                bool? told = await Task.Run(() => nodeRemovalFlow.RemoveAsync(cancellationToken), cancellationToken);

                nodeSession?.Invalidate();

                if (told is null)
                {
                    System.Windows.MessageBox.Show(mainWindow, "This machine was not fully removed: DiGi Node could not delete its identity file. Choose Remove this machine again.", "DiGi Node", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                }
                else
                {
                    mainWindow.SetData(mainWindow.NodeSettingOptions, path_Settings, false);
                    if (told == false)
                    {
                        System.Windows.MessageBox.Show(mainWindow, "Removed from this computer. DiGi could not be told: if the machine is still listed on the web page, delete it there.", "DiGi Node", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the machine could not be removed", nameof(NodeTrayApplicationContext));
            }
            finally
            {
                isPairing = false;
            }

            if (!cancellationTokenSource.IsCancellationRequested)
            {
                UpdateTray();
                StartConnection();
            }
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

            // A removed machine holds no job anymore.
            if (nodeSession?.State == NodeSessionState.Refused && !nodeSession.IsKeyUnavailable)
            {
                nodeJobManager?.Drop();
            }

            Window?.Dispatcher.BeginInvoke(() =>
            {
                MainWindow? mainWindow = Window;
                if (mainWindow is null || nodeSession is null)
                {
                    return;
                }

                mainWindow.SetSessionState(nodeSession.State, nodeSession.MinimumVersion, nodeSession.IsKeyUnavailable);
                nodeUpdater?.Request(nodeSession.MinimumVersion);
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

            NodeJobManager? nodeJobManager_New = null;
            if (nodeWorkerHost is not null && nodeRunTurn is not null && directory_Data is not null)
            {
                nodeJobManager_New = new NodeJobManager(nodeWorkerHost, nodeRunTurn, windowsNodeMachine, nodeSession, nodeWebAPIClient, directory_Data, () => mainWindow.NodeSettingOptions) { IsDraining = nodeUpdater is not null && nodeTrayData.WaitingUpdateVersion is not null };
                nodeJobManager_New.ActivityChanged += OnJobActivityChanged;
                nodeJobManager_New.Changed += OnJobsChanged;
                nodeJobManager_New.Resumed += OnJobResumed;
            }

            nodeJobManager = nodeJobManager_New;

            nodeEventFeed?.Dispose();
            nodeEventFeed = null;
            if (directory_Data is not null && Create.NodeIdentity(path_Identity)?.NodeId is Guid nodeId)
            {
                nodeEventFeed = new NodeEventFeed(nodeSession, nodeWebAPIClient, directory_Data, nodeId);

                // What was read before is shown at once; the first heartbeat brings the rest.
                if (nodeEventFeed.NodeEvents() is List<NodeEvent> nodeEvents)
                {
                    mainWindow.SetNodeEvents(nodeEvents);
                }
            }

            NodeHeartbeatLoop nodeHeartbeatLoop_New = new(windowsNodeMachine, nodeSession, nodeWebAPIClient, () => mainWindow.NodeSettingOptions, nodeJobManager: nodeJobManager_New);
            nodeHeartbeatLoop_New.HeartbeatChanged += OnHeartbeatChanged;
            nodeHeartbeatLoop = nodeHeartbeatLoop_New;

            task_Heartbeat = Task.Run(() => nodeHeartbeatLoop_New.RunAsync(cancellationToken), cancellationToken);
            task_Jobs = nodeJobManager_New is null ? null : Task.Run(() => nodeJobManager_New.RunAsync(cancellationToken), cancellationToken);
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
            Task? task_Temp_Jobs = task_Jobs;
            // A failed read is already said in the window: here it is only waited for.
            Task? task_Temp_Events = task_Events?.ContinueWith(x => { _ = x.Exception; }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            NodeJobManager? nodeJobManager_Temp = nodeJobManager;
            NodeEventFeed? nodeEventFeed_Temp = nodeEventFeed;
            nodeHeartbeatLoop = null;
            nodeJobManager = null;
            nodeEventFeed = null;

            cancellationTokenSource_Temp.Cancel();
            try
            {
                await Task.WhenAll(task, task_Temp ?? Task.CompletedTask, task_Temp_Jobs ?? Task.CompletedTask, task_Temp_Events ?? Task.CompletedTask);
            }
            catch (OperationCanceledException) when (cancellationTokenSource_Temp.IsCancellationRequested)
            {
            }

            cancellationTokenSource_Temp.Dispose();
            cancellationTokenSource_Connection = null;
            task_Connection = null;
            task_Heartbeat = null;
            task_Jobs = null;
            task_Events = null;
            nodeJobManager_Temp?.Dispose();
            nodeEventFeed_Temp?.Dispose();
            // Nothing runs without a connection, so another Windows user may have the turn.
            nodeRunTurn?.Release();
            QueueJobsUpdate();
        }

        private void TogglePause()
        {
            MainWindow? mainWindow = Window;
            if (mainWindow is null || mainWindow.Apply(x => x.Paused = !x.Paused))
            {
                return;
            }

            // The reason is written in the window, which may be hidden.
            ShowMainWindow();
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
