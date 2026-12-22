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
        private NodeSettingOptions nodeSettingOptions = new();
        private string? path;
        private bool paired;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class with the default settings and no settings file.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            Refresh();
        }

        /// <summary>
        /// Occurs when changed settings were saved.
        /// </summary>
        public event EventHandler? NodeSettingOptionsChanged;

        /// <summary>
        /// Gets a copy of the settings in use.
        /// </summary>
        public NodeSettingOptions NodeSettingOptions => new(nodeSettingOptions);

        /// <summary>
        /// Gets the state of this machine as the window shows it.
        /// </summary>
        public NodeTrayState TrayState => Query.TrayState(paired, nodeSettingOptions.Paused);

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
            this.paired = paired;

            Refresh();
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
            TextBlock_State.Text = Query.StateText(nodeTrayState);

            string machineName = Query.MachineName(nodeSettingOptions);
            TextBlock_MachineName.Text = machineName;
            TextBlock_MachineName.ToolTip = machineName;

            StackPanel_Connect.Visibility = paired ? Visibility.Collapsed : Visibility.Visible;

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
