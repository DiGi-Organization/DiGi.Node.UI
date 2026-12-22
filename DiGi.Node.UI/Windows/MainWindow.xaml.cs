using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// The window of DiGi Node: the state of this machine, its name, what keeps it from taking jobs and the settings that need no server. It owns the settings in use and saves every change at once.
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer? dispatcherTimer_Resumed;
        private bool hasWorkerHost;
        private bool isBudgetNoticeClosed;
        private bool? isDelivered;
        private bool isPairing;
        private bool isRunning;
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

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class with the default settings and no settings file.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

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
        /// Occurs when the user cancels a job in the window.
        /// </summary>
        public event EventHandler<Guid>? JobCancelRequested;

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
                    _ => Query.StateText(NodeSessionState)
                };
            }
        }

        /// <summary>
        /// Gets the state of this machine as the tray icon shows it.
        /// </summary>
        public NodeTrayState TrayState => Query.TrayState(NodeSessionState, nodeSettingOptions.Paused, IsWindowsTooOld, nodeBusyReason, isRunning);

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
        /// Shows the held jobs. A job already shown is updated in place.
        /// </summary>
        /// <param name="nodeJobInfos">The jobs, or null for none.</param>
        /// <param name="isRunning">Whether a job runs now, which shows the machine as busy.</param>
        public void SetJobs(IReadOnlyList<NodeJobInfo>? nodeJobInfos, bool isRunning)
        {
            this.isRunning = isRunning;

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
            bool result = Modify.TryUpdate(nodeSettingOptions, action, path, out NodeSettingOptions? nodeSettingOptions_Updated, out List<string> errors);
            if (result && nodeSettingOptions_Updated is not null)
            {
                nodeSettingOptions = nodeSettingOptions_Updated;
            }

            Show(textBlock, result ? null : string.Join(Environment.NewLine, errors) + Environment.NewLine + "The change was not saved.");
            Refresh();

            if (result)
            {
                NodeSettingOptionsChanged?.Invoke(this, EventArgs.Empty);
            }

            return result;
        }

        private void Button_BudgetChange_Click(object sender, RoutedEventArgs e)
        {
            // The limits are in the settings below.
            TextBox_MaxCpuPercent.BringIntoView();
            TextBox_MaxCpuPercent.Focus();
            TextBox_MaxCpuPercent.SelectAll();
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
            string? version = nodeSessionState == NodeSessionState.UpdateRequired ? minimumVersion : minimumVersion_Heartbeat;

            string? text_Connection = nodeSessionState_Shown switch
            {
                NodeSessionState.Offline => reported || isDelivered == false ? "Cannot reach DiGi. DiGi Node keeps trying." : null,
                NodeSessionState.UpdateRequired => string.IsNullOrWhiteSpace(version) ? "DiGi Node must be updated before it can take jobs." : string.Format(CultureInfo.CurrentCulture, "DiGi Node must be updated to version {0} or newer before it can take jobs.", version),
                NodeSessionState.Refused => keyUnavailable ? "Windows can no longer open the key of this machine. Connect it again." : "This machine was removed from your account.",
                _ => null
            };
            ShowChanged(TextBlock_Connection, text_Connection);

            bool paired = nodeSessionState_Shown is not (NodeSessionState.NotPaired or NodeSessionState.Refused);

            ShowChanged(TextBlock_Activity, paired || nodeSettingOptions.Paused ? Query.ActivityText(nodeSettingOptions, nodeBusyReason, isRunning) : null);
            ShowChanged(TextBlock_Jobs, paired && !isPairing ? Query.WorkerHostText(hasWorkerHost, sandboxOk) : null);

            string? text_WindowsTooOld = paired && IsWindowsTooOld ? string.Format(CultureInfo.CurrentCulture, "This version of Windows is too old for DiGi Node jobs. Windows build {0} or newer is needed; install the updates in Windows Update.", minimumWindowsBuild) : null;
            ShowChanged(TextBlock_WindowsTooOld, text_WindowsTooOld);
            ShowChanged(TextBlock_WindowsUpdate, Query.IsWindowsUpdateOld(nodeSpecification?.OsUpdatedAt, DateTimeOffset.UtcNow) ? "Windows has not had a quality update for more than 60 days. Install the updates in Windows Update." : null);

            string? text_Budget = paired && !isPairing && !isBudgetNoticeClosed ? Query.BudgetText(Query.NodeBudget(nodeSettingOptions, nodeSpecification), nodeSpecification) : null;
            TextBlock_Budget.Text = text_Budget ?? string.Empty;
            Border_Budget.Visibility = text_Budget is null ? Visibility.Collapsed : Visibility.Visible;

            bool connectable = nodeSessionState_Shown is NodeSessionState.NotPaired or NodeSessionState.Refused;
            StackPanel_Connect.Visibility = connectable && !isPairing ? Visibility.Visible : Visibility.Collapsed;
            StackPanel_Pairing.Visibility = isPairing ? Visibility.Visible : Visibility.Collapsed;
            Button_Connect.Content = nodeSessionState_Shown == NodeSessionState.Refused ? "Connect _again" : "Conn_ect this machine to your DiGi account";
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
