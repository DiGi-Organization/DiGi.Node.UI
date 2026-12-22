using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// The window of DiGi Node: the state of this machine, its name and the settings that need no server. It owns the settings in use and saves every change at once.
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool isPairing;
        private bool keyUnavailable;
        private string? minimumVersion;
        private NodeSessionState nodeSessionState = NodeSessionState.NotPaired;
        private NodeSettingOptions nodeSettingOptions = new();
        private string? path;
        private bool reported;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class with the default settings and no settings file.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            Refresh();
        }

        /// <summary>
        /// Occurs when the user wants to connect this machine to a DiGi account.
        /// </summary>
        public event EventHandler? ConnectRequested;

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
        /// Gets the state of the connection the window shows.
        /// </summary>
        public NodeSessionState NodeSessionState => nodeSessionState;

        /// <summary>
        /// Gets the text of the state of this machine, as the window and the hover text show it.
        /// </summary>
        public string StateText => nodeSettingOptions.Paused ? Query.StateText(NodeTrayState.Paused) : Query.StateText(nodeSessionState);

        /// <summary>
        /// Gets the state of this machine as the tray icon shows it.
        /// </summary>
        public NodeTrayState TrayState => Query.TrayState(nodeSessionState, nodeSettingOptions.Paused);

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

            Refresh();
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

        private void Refresh()
        {
            NodeTrayState nodeTrayState = TrayState;

            System.Drawing.Color? color = Query.IndicatorColor(nodeTrayState);
            Ellipse_State.Fill = color is System.Drawing.Color color_Temp ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(color_Temp.A, color_Temp.R, color_Temp.G, color_Temp.B)) : System.Windows.Media.Brushes.Transparent;
            Ellipse_State.Stroke = color is null ? System.Windows.SystemColors.GrayTextBrush : null;
            TextBlock_State.Text = StateText;

            string machineName = Query.MachineName(nodeSettingOptions);
            TextBlock_MachineName.Text = machineName;
            TextBlock_MachineName.ToolTip = machineName;

            string? text_Connection = nodeSessionState switch
            {
                NodeSessionState.Connected => "The web page shows this machine as offline until a later version of DiGi Node.",
                NodeSessionState.Offline => reported ? "Cannot reach DiGi. DiGi Node keeps trying." : null,
                NodeSessionState.UpdateRequired => string.IsNullOrWhiteSpace(minimumVersion) ? "DiGi Node must be updated before it can connect." : string.Format(CultureInfo.CurrentCulture, "DiGi Node must be updated to version {0} or newer before it can connect.", minimumVersion),
                NodeSessionState.Refused => keyUnavailable ? "Windows can no longer open the key of this machine. Connect it again." : "This machine was removed from your account.",
                _ => null
            };
            if (TextBlock_Connection.Text != (text_Connection ?? string.Empty))
            {
                Show(TextBlock_Connection, text_Connection);
            }

            bool connectable = nodeSessionState is NodeSessionState.NotPaired or NodeSessionState.Refused;
            StackPanel_Connect.Visibility = connectable && !isPairing ? Visibility.Visible : Visibility.Collapsed;
            StackPanel_Pairing.Visibility = isPairing ? Visibility.Visible : Visibility.Collapsed;
            Button_Connect.Content = nodeSessionState == NodeSessionState.Refused ? "Connect _again" : "Conn_ect this machine to your DiGi account";

            CheckBox_StartWithWindows.IsChecked = nodeSettingOptions.StartWithWindows;
            CheckBox_OnlyWhenIdle.IsChecked = nodeSettingOptions.OnlyWhenIdle;
            TextBox_MaxCpuPercent.Text = nodeSettingOptions.MaxCpuPercent.ToString(CultureInfo.CurrentCulture);
            Button_Pause.Content = nodeSettingOptions.Paused ? "Res_ume" : "_Pause";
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
