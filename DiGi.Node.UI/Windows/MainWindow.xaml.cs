using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// The window of DiGi Node: the state of this machine, its name, what keeps it from taking jobs and the settings that need no server. It owns the settings in use and saves every change at once.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The token source is disposed when the window closes.")]
    public partial class MainWindow : Window
    {
        private readonly CancellationTokenSource cancellationTokenSource = new();

        private DispatcherTimer? dispatcherTimer_Resumed;
        private bool isActivityRead;
        private bool isActivityStale;
        private bool isClosed;
        private bool isJobOfflineShown;
        private int loads;
        private List<NodeEvent>? nodeEvents;
        private Guid? nodeEventId;
        private string? version;
        private bool hasWorkerHost;
        private bool isBudgetNoticeClosed;
        private bool? isDelivered;
        private bool isPairing;
        private bool isMeasuring;
        private bool isMeasurementRequested;
        private bool isRunning;

        private bool isSending;
        private bool isUpdateRequired;
        private bool keyUnavailable;
        private int? minimumWindowsBuild;
        private string? minimumVersion;
        private string? minimumVersion_Heartbeat;
        private NodeBusyReason nodeBusyReason;
        private NodeSessionState nodeSessionState = NodeSessionState.NotPaired;
        private NodeSettingOptions nodeSettingOptions = new();
        private NodeSpecification? nodeSpecification;
        private string? path;
        private bool reported;
        private bool? sandboxOk;
        private bool isUpdateInstalling;
        private bool isUpdateWaiting;
        private string? version_Next;
        private DateTimeOffset? version_NextAt;
        private string? version_Update;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class with the default settings and no settings file.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Usable on a small screen: the content scrolls.
            MaxHeight = SystemParameters.WorkArea.Height;

            Closed += OnClosed;

            RefreshActivity();
            Refresh();
        }

        /// <summary>
        /// Occurs when the user closes the notice that says what the machine gives.
        /// </summary>
        public event EventHandler? BudgetNoticeClosed;

        /// <summary>
        /// Occurs when the user wants to connect this machine to a DiGi account.
        /// </summary>
        public event EventHandler? ConnectRequested;

        /// <summary>
        /// Occurs when the user asks to remove this machine from the account.
        /// </summary>
        public event EventHandler? RemoveRequested;

        /// <summary>
        /// Occurs when the user cancels a job in the window.
        /// </summary>
        public event EventHandler<Guid>? JobCancelRequested;

        /// <summary>
        /// Occurs when the user wants the speed of the computer measured.
        /// </summary>
        public event EventHandler? MeasureRequested;

        /// <summary>
        /// Occurs when the user wants a job handed back.
        /// </summary>
        public event EventHandler<Guid>? JobHandBackRequested;

        /// <summary>
        /// Occurs when changed settings were saved.
        /// </summary>
        public event EventHandler? NodeSettingOptionsChanged;

        /// <summary>
        /// Occurs when the user cancels the pairing that runs.
        /// </summary>
        public event EventHandler? PairingCancelRequested;

        /// <summary>
        /// Occurs when the user wants the pairing page opened again.
        /// </summary>
        public event EventHandler? PairingPageRequested;

        /// <summary>
        /// Occurs when the user wants the ready update installed.
        /// </summary>
        public event EventHandler? UpdateRequested;

        /// <summary>
        /// Occurs when the user no longer wants to wait for the jobs with the update.
        /// </summary>
        public event EventHandler? UpdateWaitEndRequested;

        /// <summary>
        /// Occurs when the user wants the diagnostics copied.
        /// </summary>
        public event EventHandler? CopyDiagnosticsRequested;

        /// <summary>
        /// Occurs when the user wants the folder of the logs opened.
        /// </summary>
        public event EventHandler? LogsFolderRequested;

        /// <summary>
        /// Occurs when the user wants to report a problem, or to see the diagnostics.
        /// </summary>
        public event EventHandler? ReportProblemRequested;

        /// <summary>
        /// Gets a copy of the settings in use.
        /// </summary>
        public NodeSettingOptions NodeSettingOptions => new(nodeSettingOptions);

        /// <summary>
        /// Gets the state of the connection the window shows, from the session and the heartbeats.
        /// </summary>
        public NodeSessionState NodeSessionState => Query.ConnectionState(nodeSessionState, isDelivered, isUpdateRequired);

        /// <summary>
        /// Gets the text of the state of this machine, as the window and the hover text show it.
        /// </summary>
        public string StateText
        {
            get
            {
                return TrayState switch
                {
                    NodeTrayState.Paused => Query.StateText(NodeTrayState.Paused),
                    NodeTrayState.WindowsTooOld => Query.StateText(NodeTrayState.WindowsTooOld),
                    NodeTrayState.Busy => Query.StateText(nodeBusyReason),
                    NodeTrayState.UpdateAvailable when NodeSessionState == NodeSessionState.Connected => "Update " + version_Update + " available",
                    NodeTrayState.Disconnected when NodeSessionState == NodeSessionState.Connected && IsSandboxFailed => "Sandbox check failed",
                    _ => Query.StateText(NodeSessionState)
                };
            }
        }

        /// <summary>
        /// Gets whether the check of the sandbox failed, so no job runs on this machine.
        /// </summary>
        public bool IsSandboxFailed => hasWorkerHost && sandboxOk == false;

        /// <summary>
        /// Gets the state of this machine as the tray icon shows it.
        /// </summary>
        public NodeTrayState TrayState
        {
            get
            {
                NodeTrayState result = Query.TrayState(NodeSessionState, nodeSettingOptions.Paused, IsWindowsTooOld, nodeBusyReason, isRunning, IsSandboxFailed);
                return result == NodeTrayState.Available && version_Update is not null ? NodeTrayState.UpdateAvailable : result;
            }
        }

        /// <summary>
        /// Takes the settings to show and where to save them.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings in use, or null for the default values.</param>
        /// <param name="path">The path of the settings file.</param>
        /// <param name="paired">Whether the machine is connected to a DiGi account.</param>
        public void SetData(NodeSettingOptions? nodeSettingOptions, string? path, bool paired)
        {
            this.nodeSettingOptions = new NodeSettingOptions(nodeSettingOptions);
            this.path = path;
            nodeSessionState = paired ? NodeSessionState.Offline : NodeSessionState.NotPaired;
            minimumVersion = null;
            keyUnavailable = false;
            reported = false;

            // What an earlier heartbeat said belongs to the earlier connection.
            isDelivered = null;
            isUpdateRequired = false;
            minimumVersion_Heartbeat = null;
            minimumWindowsBuild = null;
            nodeBusyReason = NodeBusyReason.Undefined;

            // The events belong to the earlier pairing too.
            isActivityRead = false;
            isActivityStale = false;
            nodeEvents = null;
            nodeEventId = null;
            RefreshActivity();

            Refresh();
        }

        /// <summary>
        /// Shows the state the connection reported.
        /// </summary>
        /// <param name="nodeSessionState">The state of the connection.</param>
        /// <param name="minimumVersion">The lowest version the server accepts, when an update is required.</param>
        /// <param name="keyUnavailable">Whether Windows could not open the key of this machine.</param>
        public void SetSessionState(NodeSessionState nodeSessionState, string? minimumVersion = null, bool keyUnavailable = false)
        {
            this.nodeSessionState = nodeSessionState;
            this.minimumVersion = minimumVersion;
            this.keyUnavailable = keyUnavailable;
            reported = true;

            RefreshState();
        }

        /// <summary>
        /// Shows what the heartbeat reported.
        /// </summary>
        /// <param name="isDelivered">Whether the last heartbeat got through, or null before the first one.</param>
        /// <param name="isUpdateRequired">Whether the server asks for a newer version.</param>
        /// <param name="minimumVersion">The lowest version the server gives jobs to, when an update is required.</param>
        /// <param name="minimumWindowsBuild">The lowest Windows build the server gives jobs to, or null before it said one.</param>
        /// <param name="nodeBusyReason">The reason the machine claims nothing, or Undefined.</param>
        public void SetHeartbeat(bool? isDelivered, bool isUpdateRequired, string? minimumVersion, int? minimumWindowsBuild, NodeBusyReason nodeBusyReason)
        {
            this.isDelivered = isDelivered;
            this.isUpdateRequired = isUpdateRequired;
            minimumVersion_Heartbeat = minimumVersion;
            this.minimumWindowsBuild = minimumWindowsBuild;
            this.nodeBusyReason = nodeBusyReason;

            RefreshState();
        }

        /// <summary>
        /// Says whether this version can run jobs at all, and whether this computer passed the sandbox check.
        /// </summary>
        /// <param name="hasWorkerHost">Whether this version has a part that runs packages.</param>
        /// <param name="sandboxOk">The result of the sandbox check, or null before one.</param>
        public void SetWorkerHost(bool hasWorkerHost, bool? sandboxOk)
        {
            this.hasWorkerHost = hasWorkerHost;
            this.sandboxOk = sandboxOk;

            RefreshState();
        }

        /// <summary>
        /// Shows an update that is ready, waits for the jobs or is being installed (09 §5).
        /// </summary>
        /// <param name="version">The version that is ready, or null.</param>
        /// <param name="isWaiting">Whether the update waits for the running jobs to end.</param>
        /// <param name="isInstalling">Whether the update is being installed.</param>
        public void SetUpdate(string? version, bool isWaiting, bool isInstalling)
        {
            version_Update = version;
            isUpdateWaiting = isWaiting;
            isUpdateInstalling = isInstalling;

            RefreshState();
        }

        /// <summary>
        /// Shows the day from which the server gives this version no more jobs (D91).
        /// </summary>
        /// <param name="version_Next">The next lowest version, or null.</param>
        /// <param name="nextAt">The moment from which it counts, or null.</param>
        public void SetNextMinimumVersion(string? version_Next, DateTimeOffset? nextAt)
        {
            this.version_Next = version_Next;
            version_NextAt = nextAt;

            RefreshState();
        }

        /// <summary>
        /// Says whether the speed of the computer is measured now, or waits to be.
        /// </summary>
        /// <param name="isMeasuring">Whether it is measured now.</param>
        /// <param name="isRequested">Whether the user asked for it and it did not end yet.</param>
        public void SetMeasuring(bool isMeasuring, bool isRequested)
        {
            this.isMeasuring = isMeasuring;
            isMeasurementRequested = isRequested;

            RefreshState();
        }

        /// <summary>
        /// Shows the held jobs. A job already shown is updated in place.
        /// </summary>
        /// <param name="nodeJobInfos">The jobs, or null for none.</param>
        /// <param name="isRunning">Whether a job runs now, which shows the machine as busy.</param>
        /// <param name="isSending">Whether outputs of finished jobs are on their way to the server.</param>
        public void SetJobs(IReadOnlyList<NodeJobInfo>? nodeJobInfos, bool isRunning, bool isSending = false)
        {
            this.isRunning = isRunning;
            this.isSending = isSending;
            isJobOfflineShown = nodeJobInfos?.Any(x => x.IsOffline) == true;

            Dictionary<Guid, JobControl> jobControls = [];
            foreach (JobControl jobControl in StackPanel_Jobs.Children)
            {
                jobControls[jobControl.JobId] = jobControl;
            }

            int index = 0;
            foreach (NodeJobInfo nodeJobInfo in nodeJobInfos ?? [])
            {
                if (!jobControls.Remove(nodeJobInfo.JobId, out JobControl? jobControl))
                {
                    jobControl = new JobControl();
                    jobControl.CancelRequested += (s, e) => JobCancelRequested?.Invoke(this, e);
                    jobControl.HandBackRequested += (s, e) => JobHandBackRequested?.Invoke(this, e);
                    StackPanel_Jobs.Children.Insert(index, jobControl);
                }

                jobControl.SetJob(nodeJobInfo);
                index++;
            }

            foreach (JobControl jobControl in jobControls.Values)
            {
                StackPanel_Jobs.Children.Remove(jobControl);
            }

            ScrollViewer_Jobs.Visibility = StackPanel_Jobs.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

            RefreshState();
        }

        /// <summary>
        /// Says for a few seconds that a job was taken up again.
        /// </summary>
        /// <param name="text">The sentence to show.</param>
        public void ShowResumed(string? text)
        {
            dispatcherTimer_Resumed?.Stop();
            Show(TextBlock_Resumed, text);

            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            dispatcherTimer_Resumed = new DispatcherTimer { Interval = Timing.ResumedMessage };
            dispatcherTimer_Resumed.Tick += (s, e) =>
            {
                dispatcherTimer_Resumed?.Stop();
                Show(TextBlock_Resumed, null);
            };
            dispatcherTimer_Resumed.Start();
        }

        /// <summary>
        /// Takes the description of this computer: the Windows build and update date it warns about, and what the budget notice counts from.
        /// </summary>
        /// <param name="nodeSpecification">The specification, or null when it is unknown.</param>
        public void SetSpecification(NodeSpecification? nodeSpecification)
        {
            this.nodeSpecification = nodeSpecification;

            RefreshState();
        }

        /// <summary>
        /// Takes the version of the tray to show.
        /// </summary>
        /// <param name="version">The version, or null when unknown.</param>
        public void SetVersion(string? version)
        {
            this.version = version;

            RefreshState();
        }

        /// <summary>
        /// Shows the events about this machine, newest first.
        /// </summary>
        /// <param name="nodeEvents">The events, or null when they are unknown, which is said and never shown as an empty list.</param>
        /// <param name="isStale">Whether the last read failed, so that newer events may be missing.</param>
        public void SetNodeEvents(IEnumerable<NodeEvent>? nodeEvents, bool isStale = false)
        {
            this.nodeEvents = nodeEvents is null ? null : [.. nodeEvents.OrderByDescending(x => x.CreatedAt)];
            isActivityRead = true;
            isActivityStale = isStale;

            RefreshActivity();
        }

        /// <summary>
        /// Reads the events in the background with a progress bar at the bottom left and shows them. A read that answers null or fails is shown as unknown; closing the window cancels the read.
        /// </summary>
        /// <param name="func">The read, or null for none.</param>
        /// <returns>A task that ends when the events are shown, or nothing is to be shown.</returns>
        public async Task LoadNodeEventsAsync(Func<CancellationToken, Task<List<NodeEvent>?>>? func)
        {
            if (func is null || isClosed)
            {
                return;
            }

            CancellationToken cancellationToken = cancellationTokenSource.Token;

            loads++;
            StackPanel_Loading.Visibility = Visibility.Visible;
            try
            {
                List<NodeEvent>? nodeEvents_Read = await func(cancellationToken);
                if (!cancellationToken.IsCancellationRequested)
                {
                    SetNodeEvents(nodeEvents_Read);
                }
            }
            catch (OperationCanceledException)
            {
                // Closed, or the connection the read belongs to ended: there is no news.
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the activity could not be read", nameof(MainWindow));
                SetNodeEvents(nodeEvents, true);
            }
            finally
            {
                if (--loads == 0)
                {
                    StackPanel_Loading.Visibility = Visibility.Collapsed;
                }
            }
        }

        /// <summary>
        /// Marks one event in the Activity list and scrolls to it. An event that is not there yet is marked when it arrives.
        /// </summary>
        /// <param name="id">The id of the event.</param>
        public void ShowNodeEvent(Guid id)
        {
            nodeEventId = id;

            SelectNodeEvent();
        }

        /// <summary>
        /// Creates the window of "More settings…", which saves through this window.
        /// </summary>
        /// <returns>The window, not yet shown.</returns>
        public SettingsWindow CreateSettingsWindow()
        {
            return new SettingsWindow(NodeSettingOptions, nodeSpecification?.HasBattery == true, values =>
            {
                // The texts are read first, so that a broken one changes nothing.
                NodeSettingOptions nodeSettingOptions_Read = new(nodeSettingOptions);
                if (!nodeSettingOptions_Read.TrySet(values, out List<string> errors))
                {
                    return errors;
                }

                TryApply(x => x.TrySet(values, out _), out errors);

                return errors;
            });
        }

        /// <summary>
        /// Shows a sentence about something done, or removes it.
        /// </summary>
        /// <param name="text">The sentence, or null to remove the one shown.</param>
        public void ShowNotice(string? text)
        {
            Show(TextBlock_Notice, text);
        }

        /// <summary>
        /// Says whether the user closed the notice that says what the machine gives.
        /// </summary>
        /// <param name="isBudgetNoticeClosed">Whether the notice stays away.</param>
        public void SetBudgetNoticeClosed(bool isBudgetNoticeClosed)
        {
            this.isBudgetNoticeClosed = isBudgetNoticeClosed;

            RefreshState();
        }

        /// <summary>
        /// Shows that a pairing is being started.
        /// </summary>
        public void ShowPairing()
        {
            isPairing = true;

            ShowError(null);
            TextBlock_Pairing.Text = "Asking DiGi for a code\u2026";
            TextBox_UserCode.Text = string.Empty;
            TextBox_PairingAddress.Text = string.Empty;
            StackPanel_PairingCode.Visibility = Visibility.Collapsed;
            Button_OpenPairingPage.IsEnabled = false;

            Refresh();
            UpdateLayout();
            Button_CancelPairing.Focus();
        }

        /// <summary>
        /// Shows the code of the running pairing and the address of the page that approves it.
        /// </summary>
        /// <param name="userCode">The code the user approves.</param>
        /// <param name="address">The address of the page, or null when there is none that can be opened.</param>
        public void ShowPairingCode(string? userCode, string? address)
        {
            if (!isPairing)
            {
                return;
            }

            TextBlock_Pairing.Text = "Approve this code on the DiGi page in your browser. The page must show the same code.";
            TextBox_UserCode.Text = userCode ?? string.Empty;
            TextBox_PairingAddress.Text = address ?? "DiGi sent no address that can be opened.";
            StackPanel_PairingCode.Visibility = Visibility.Visible;
            Button_OpenPairingPage.IsEnabled = address is not null;
        }

        /// <summary>
        /// Ends the view of the pairing.
        /// </summary>
        /// <param name="message">What to tell the user when the pairing did not succeed, or null.</param>
        public void EndPairing(string? message)
        {
            isPairing = false;

            Refresh();
            ShowError(message);
        }

        /// <summary>
        /// Makes a change to the settings and saves it at once. A refused change is shown in the window and is not saved.
        /// </summary>
        /// <param name="action">The change to make.</param>
        /// <returns>true when the changed settings were saved.</returns>
        public bool Apply(Action<NodeSettingOptions>? action)
        {
            return Apply(action, TextBlock_Error);
        }

        /// <summary>
        /// Makes a change to the settings and saves it at once, without showing anything about a refused one.
        /// </summary>
        /// <param name="action">The change to make.</param>
        /// <param name="errors">The English sentences that say why nothing was saved; empty on success.</param>
        /// <returns>true when the changed settings were saved.</returns>
        public bool TryApply(Action<NodeSettingOptions>? action, out List<string> errors)
        {
            bool result = Update(action, out errors);

            Refresh();

            if (result)
            {
                NodeSettingOptionsChanged?.Invoke(this, EventArgs.Empty);
            }

            return result;
        }

        /// <summary>
        /// Shows an error under the settings, or removes it.
        /// </summary>
        /// <param name="text">The text of the error, or null to remove the one shown.</param>
        public void ShowError(string? text)
        {
            Show(TextBlock_Error, text);
        }

        private static void Show(TextBlock textBlock, string? text)
        {
            textBlock.Text = text ?? string.Empty;
            textBlock.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
        }

        // A screen reader announces a live text when it is set, so an unchanged one is left alone.
        private static void ShowChanged(TextBlock textBlock, string? text)
        {
            if (textBlock.Text != (text ?? string.Empty))
            {
                Show(textBlock, text);
            }
        }

        private bool IsWindowsTooOld => Query.IsWindowsTooOld(nodeSpecification?.OsBuild, minimumWindowsBuild);

        private bool Apply(Action<NodeSettingOptions>? action, TextBlock textBlock)
        {
            bool result = Update(action, out List<string> errors);

            Show(textBlock, result ? null : string.Join(Environment.NewLine, errors) + Environment.NewLine + "The change was not saved.");
            Refresh();

            if (result)
            {
                NodeSettingOptionsChanged?.Invoke(this, EventArgs.Empty);
            }

            return result;
        }

        private bool Update(Action<NodeSettingOptions>? action, out List<string> errors)
        {
            bool result = Modify.TryUpdate(nodeSettingOptions, action, path, out NodeSettingOptions? nodeSettingOptions_Updated, out errors);
            if (result && nodeSettingOptions_Updated is not null)
            {
                nodeSettingOptions = nodeSettingOptions_Updated;
            }

            return result;
        }

        private void ShowDialogWindow(Window window)
        {
            if (IsVisible)
            {
                window.Owner = this;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }

            window.ShowDialog();
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            isClosed = true;
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
        }

        private void RefreshActivity()
        {
            ListBox_Activity.Items.Clear();

            string? status;
            if (nodeEvents is null || (nodeEvents.Count == 0 && isActivityStale))
            {
                status = isActivityRead ? "Unknown: the activity could not be read." : "Not read yet.";
            }
            else if (nodeEvents.Count == 0)
            {
                status = "No activity in the last 30 days.";
            }
            else
            {
                status = isActivityStale ? "Could not be refreshed: newer events may be missing." : null;

                DateTimeOffset now = DateTimeOffset.Now;
                foreach (NodeEvent nodeEvent in nodeEvents)
                {
                    string text = string.IsNullOrWhiteSpace(nodeEvent.Text) ? "Something happened on this machine." : nodeEvent.Text;
                    string time = Query.EventTimeText(nodeEvent.CreatedAt, now);

                    Ellipse ellipse = new() { Width = 8, Height = 8, Margin = new Thickness(0, 4, 8, 0), VerticalAlignment = VerticalAlignment.Top };
                    ellipse.Fill = nodeEvent.Severity switch
                    {
                        NodeEventSeverity.Security or NodeEventSeverity.Decision => System.Windows.Media.Brushes.Firebrick,
                        NodeEventSeverity.Warning => System.Windows.Media.Brushes.DarkOrange,
                        NodeEventSeverity.Notice => System.Windows.Media.Brushes.SteelBlue,
                        _ => System.Windows.Media.Brushes.Gray
                    };

                    StackPanel stackPanel = new();
                    stackPanel.Children.Add(new TextBlock() { Text = text, TextWrapping = TextWrapping.Wrap });
                    TextBlock textBlock_Time = new() { Text = time, FontSize = 11 };
                    textBlock_Time.SetResourceReference(TextBlock.ForegroundProperty, System.Windows.SystemColors.GrayTextBrushKey);
                    stackPanel.Children.Add(textBlock_Time);

                    DockPanel dockPanel = new();
                    DockPanel.SetDock(ellipse, Dock.Left);
                    dockPanel.Children.Add(ellipse);
                    dockPanel.Children.Add(stackPanel);

                    ListBoxItem listBoxItem = new() { Content = dockPanel, Tag = nodeEvent.Id };
                    AutomationProperties.SetName(listBoxItem, text + ", " + time);
                    ListBox_Activity.Items.Add(listBoxItem);
                }
            }

            ListBox_Activity.Visibility = ListBox_Activity.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            ShowChanged(TextBlock_ActivityStatus, status);

            SelectNodeEvent();
        }

        private void SelectNodeEvent()
        {
            if (nodeEventId is not Guid id)
            {
                return;
            }

            foreach (ListBoxItem listBoxItem in ListBox_Activity.Items)
            {
                if (listBoxItem.Tag is Guid guid && guid == id)
                {
                    ListBox_Activity.SelectedItem = listBoxItem;
                    UpdateLayout();
                    ListBox_Activity.ScrollIntoView(listBoxItem);
                    listBoxItem.BringIntoView();
                    nodeEventId = null;
                    return;
                }
            }
        }

        private void Button_AboutData_Click(object sender, RoutedEventArgs e)
        {
            ShowDialogWindow(new AboutDataWindow());
        }

        private void Button_BudgetChange_Click(object sender, RoutedEventArgs e)
        {
            ShowDialogWindow(CreateSettingsWindow());
        }

        private void Button_Diagnostics_Click(object sender, RoutedEventArgs e)
        {
            Button_Diagnostics.ContextMenu!.PlacementTarget = Button_Diagnostics;
            Button_Diagnostics.ContextMenu.IsOpen = true;
        }

        private void Button_MoreSettings_Click(object sender, RoutedEventArgs e)
        {
            ShowDialogWindow(CreateSettingsWindow());
        }

        private void Hyperlink_Diagnostics_Click(object sender, RoutedEventArgs e)
        {
            ReportProblemRequested?.Invoke(this, EventArgs.Empty);
        }

        private void MenuItem_CopyDiagnostics_Click(object sender, RoutedEventArgs e)
        {
            CopyDiagnosticsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void MenuItem_LogsFolder_Click(object sender, RoutedEventArgs e)
        {
            LogsFolderRequested?.Invoke(this, EventArgs.Empty);
        }

        private void MenuItem_ReportProblem_Click(object sender, RoutedEventArgs e)
        {
            ReportProblemRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_BudgetClose_Click(object sender, RoutedEventArgs e)
        {
            isBudgetNoticeClosed = true;
            RefreshState();
            Button_Pause.Focus();

            BudgetNoticeClosed?.Invoke(this, EventArgs.Empty);
        }

        private void Button_CancelPairing_Click(object sender, RoutedEventArgs e)
        {
            PairingCancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_Remove_Click(object sender, RoutedEventArgs e)
        {
            RemoveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_Connect_Click(object sender, RoutedEventArgs e)
        {
            ConnectRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_OpenPairingPage_Click(object sender, RoutedEventArgs e)
        {
            PairingPageRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_Pause_Click(object sender, RoutedEventArgs e)
        {
            Apply(x => x.Paused = !x.Paused);
        }

        private void Button_Rename_Click(object sender, RoutedEventArgs e)
        {
            ShowRename(true);

            TextBox_DisplayName.Text = Query.MachineName(nodeSettingOptions);
            TextBox_DisplayName.SelectAll();
            TextBox_DisplayName.Focus();
        }

        private void Button_RenameCancel_Click(object sender, RoutedEventArgs e)
        {
            CancelRename();
        }

        private void Button_RenameSave_Click(object sender, RoutedEventArgs e)
        {
            SaveRename();
        }

        private void CancelRename()
        {
            ShowError(null);
            ShowRename(false);
            Button_Rename.Focus();
        }

        private void CheckBox_OnlyWhenIdle_Click(object sender, RoutedEventArgs e)
        {
            bool onlyWhenIdle = CheckBox_OnlyWhenIdle.IsChecked == true;

            Apply(x => x.OnlyWhenIdle = onlyWhenIdle);
        }

        private void CheckBox_StartWithWindows_Click(object sender, RoutedEventArgs e)
        {
            bool startWithWindows = CheckBox_StartWithWindows.IsChecked == true;

            Apply(x => x.StartWithWindows = startWithWindows);
        }

        // The state and the settings. The settings controls are written only here, so that news from the server never
        // replaces what the user is typing.
        private void Refresh()
        {
            RefreshState();

            CheckBox_StartWithWindows.IsChecked = nodeSettingOptions.StartWithWindows;
            CheckBox_OnlyWhenIdle.IsChecked = nodeSettingOptions.OnlyWhenIdle;
            TextBox_MaxCpuPercent.Text = nodeSettingOptions.MaxCpuPercent.ToString(CultureInfo.CurrentCulture);
            Button_Pause.Content = nodeSettingOptions.Paused ? "Res_ume" : "_Pause";
        }

        private void RefreshState()
        {
            NodeTrayState nodeTrayState = TrayState;

            System.Drawing.Color? color = Query.IndicatorColor(nodeTrayState);
            Ellipse_State.Fill = color is System.Drawing.Color color_Temp ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(color_Temp.A, color_Temp.R, color_Temp.G, color_Temp.B)) : System.Windows.Media.Brushes.Transparent;
            Ellipse_State.Stroke = color is null ? System.Windows.SystemColors.GrayTextBrush : null;
            TextBlock_State.Text = StateText;

            string machineName = Query.MachineName(nodeSettingOptions);
            TextBlock_MachineName.Text = machineName;
            TextBlock_MachineName.ToolTip = machineName;

            NodeSessionState nodeSessionState_Shown = NodeSessionState;
            string? version_Minimum = nodeSessionState == NodeSessionState.UpdateRequired ? minimumVersion : minimumVersion_Heartbeat;

            string? text_Connection = nodeSessionState_Shown switch
            {
                NodeSessionState.Offline when reported || isDelivered == false => isRunning && !isJobOfflineShown ? "Offline \u2014 the job continues and reports when the connection is back." : "Cannot reach DiGi. DiGi Node keeps trying.",
                NodeSessionState.UpdateRequired => string.IsNullOrWhiteSpace(version_Minimum) ? "DiGi Node must be updated before it can take jobs." : string.Format(CultureInfo.CurrentCulture, "DiGi Node must be updated to version {0} or newer before it can take jobs.", version_Minimum),
                NodeSessionState.Refused => keyUnavailable ? "Windows can no longer open the key of this machine. Connect it again." : "This machine was removed from your account.",
                _ => null
            };
            ShowChanged(TextBlock_Connection, text_Connection);

            string? text_Update = Query.UpdateText(version_Update, isUpdateWaiting, isUpdateInstalling, nodeSessionState_Shown == NodeSessionState.UpdateRequired);
            string? text_UpdateAnnouncement = nodeSessionState_Shown is NodeSessionState.UpdateRequired or NodeSessionState.NotPaired || isUpdateInstalling ? null : Query.UpdateAnnouncementText(version, version_Next, version_NextAt, DateTimeOffset.Now);
            ShowChanged(TextBlock_Update, text_Update);
            ShowChanged(TextBlock_UpdateAnnouncement, text_UpdateAnnouncement);
            Button_Update.Visibility = version_Update is not null ? Visibility.Visible : Visibility.Collapsed;
            Button_UpdateStopWaiting.Visibility = isUpdateWaiting ? Visibility.Visible : Visibility.Collapsed;
            WrapPanel_Update.Visibility = !isUpdateInstalling && (version_Update is not null || isUpdateWaiting) ? Visibility.Visible : Visibility.Collapsed;
            Border_Update.Visibility = text_Update is null && text_UpdateAnnouncement is null ? Visibility.Collapsed : Visibility.Visible;

            bool paired = nodeSessionState_Shown is not (NodeSessionState.NotPaired or NodeSessionState.Refused);

            ShowChanged(TextBlock_Activity, paired || nodeSettingOptions.Paused ? Query.ActivityText(nodeSettingOptions, nodeBusyReason, isRunning, isSending) : null);
            // A failed check has its own red banner.
            Border_Sandbox.Visibility = IsSandboxFailed ? Visibility.Visible : Visibility.Collapsed;
            ShowChanged(TextBlock_Jobs, paired && !isPairing && !IsSandboxFailed ? Query.WorkerHostText(hasWorkerHost, sandboxOk) : null);

            TextBlock_Version.Text = Query.VersionText(version, hasWorkerHost, sandboxOk);
            Show(TextBlock_Specification, Query.SpecificationText(nodeSpecification));

            // Only a computer that may run jobs is measured, in their sandbox.
            Button_Measure.Visibility = paired && !isPairing && hasWorkerHost && sandboxOk == true ? Visibility.Visible : Visibility.Collapsed;
            Button_Measure.IsEnabled = !isMeasuring && !isMeasurementRequested;
            Button_Measure.Content = isMeasuring ? "Measuring the speed\u2026" : isMeasurementRequested ? "Waiting to measure the speed\u2026" : nodeSpecification?.Benchmark is null ? "Meas_ure the speed" : "Meas_ure again";
            GroupBox_Activity.Visibility = paired && !isPairing ? Visibility.Visible : Visibility.Collapsed;

            string? text_WindowsTooOld = paired && IsWindowsTooOld ? string.Format(CultureInfo.CurrentCulture, "This version of Windows is too old for DiGi Node jobs. Windows build {0} or newer is needed; install the updates in Windows Update.", minimumWindowsBuild) : null;
            ShowChanged(TextBlock_WindowsTooOld, text_WindowsTooOld);
            ShowChanged(TextBlock_WindowsUpdate, Query.IsWindowsUpdateOld(nodeSpecification?.OsUpdatedAt, DateTimeOffset.UtcNow) ? "Windows has not had a quality update for more than 60 days. Install the updates in Windows Update." : null);

            string? text_Budget = paired && !isPairing && !isBudgetNoticeClosed ? Query.BudgetText(Query.NodeBudget(nodeSettingOptions, nodeSpecification), nodeSpecification) : null;
            TextBlock_Budget.Text = text_Budget ?? string.Empty;
            Border_Budget.Visibility = text_Budget is null ? Visibility.Collapsed : Visibility.Visible;

            bool connectable = nodeSessionState_Shown is NodeSessionState.NotPaired or NodeSessionState.Refused;
            // Also for a machine the account no longer has: its keys are still on this computer (04 §2.3).
            Button_Remove.Visibility = nodeSessionState_Shown != NodeSessionState.NotPaired && !isPairing ? Visibility.Visible : Visibility.Collapsed;
            StackPanel_Connect.Visibility = connectable && !isPairing ? Visibility.Visible : Visibility.Collapsed;
            StackPanel_Pairing.Visibility = isPairing ? Visibility.Visible : Visibility.Collapsed;
            Button_Connect.Content = nodeSessionState_Shown == NodeSessionState.Refused ? "Connect _again" : "Conn_ect this machine to your DiGi account";
        }

        private void Button_Update_Click(object sender, RoutedEventArgs e)
        {
            UpdateRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_UpdateStopWaiting_Click(object sender, RoutedEventArgs e)
        {
            UpdateWaitEndRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_Measure_Click(object sender, RoutedEventArgs e)
        {
            MeasureRequested?.Invoke(this, EventArgs.Empty);
        }

        private void SaveMaxCpuPercent()
        {
            string text = TextBox_MaxCpuPercent.Text.Trim();
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out int maxCpuPercent))
            {
                Show(TextBlock_MaxCpuPercentError, string.Format(CultureInfo.CurrentCulture, "Max CPU '{0}' is not a whole number.{1}The change was not saved.", text, Environment.NewLine));
                Refresh();
                return;
            }

            // Nothing to save: this also keeps the message of a refused value when the box loses the focus afterwards.
            if (maxCpuPercent == nodeSettingOptions.MaxCpuPercent)
            {
                return;
            }

            Apply(x => x.MaxCpuPercent = maxCpuPercent, TextBlock_MaxCpuPercentError);
        }

        private void SaveRename()
        {
            string? displayName = Query.DisplayName(TextBox_DisplayName.Text);

            // A refused name stays in the box, so that the user can correct it.
            if (!Apply(x => x.DisplayName = displayName))
            {
                return;
            }

            ShowRename(false);
            Button_Rename.Focus();
        }

        private void ShowRename(bool visible)
        {
            StackPanel_Rename.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            DockPanel_MachineName.Visibility = visible ? Visibility.Collapsed : Visibility.Visible;

            // The box must be laid out before it can take the focus.
            UpdateLayout();
        }

        private void TextBox_DisplayName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SaveRename();
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
                CancelRename();
            }
        }

        private void TextBox_MaxCpuPercent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                SaveMaxCpuPercent();
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Show(TextBlock_MaxCpuPercentError, null);
                Refresh();
            }
        }

        private void TextBox_MaxCpuPercent_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            // The context menu of the box (Paste) takes the focus while the value is still being entered.
            if (e.NewFocus is ContextMenu)
            {
                return;
            }

            SaveMaxCpuPercent();
        }
    }
}
