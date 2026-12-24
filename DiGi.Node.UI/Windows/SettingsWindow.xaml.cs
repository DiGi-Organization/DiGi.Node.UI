using DiGi.Node.Classes;
using DiGi.Node.UI.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// The window behind "More settings…": every setting of this machine with its range, its default and "Reset to default". Nothing is written until Save, and Save writes only what the user changed.
    /// <para>The rows are built in code from <see cref="DiGi.Node.Create.NodeSettingDefinitions()"/>. A row of the setting X has the names <c>Panel_X</c>, <c>TextBox_X</c> or <c>CheckBox_X</c>, and <c>Button_Reset_X</c>.</para>
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private readonly Func<IReadOnlyDictionary<string, string?>, List<string>>? func_Save;

        // The text or the switch of every setting as the window opened.
        private readonly Dictionary<string, string> initials = [];

        private readonly Dictionary<string, string> labels = [];

        private readonly Dictionary<string, Control> controls = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsWindow"/> class.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings in use, or null for the default values.</param>
        /// <param name="hasBattery">Whether this machine has a battery, which shows the two settings about it.</param>
        /// <param name="func_Save">Saves the changed values, by property name, and answers the English sentences that say why nothing was saved; empty on success.</param>
        public SettingsWindow(NodeSettingOptions? nodeSettingOptions, bool hasBattery, Func<IReadOnlyDictionary<string, string?>, List<string>>? func_Save)
        {
            InitializeComponent();
            this.ApplyHighContrast();

            this.func_Save = func_Save;
            MaxHeight = SystemParameters.WorkArea.Height;

            NodeSettingOptions nodeSettingOptions_Current = new(nodeSettingOptions);
            NodeSettingOptions nodeSettingOptions_Default = new();
            Dictionary<string, NodeSettingDefinition> nodeSettingDefinitions = DiGi.Node.Create.NodeSettingDefinitions().Where(x => x.Key is not null).ToDictionary(x => x.Key!);

            const string noEffect = "Has no effect yet.";

            (string Title, (string Key, string Label, string? Note)[] Rows)[] sections =
            [
                ("This machine",
                [
                    (nameof(NodeSettingOptions.DisplayName), "Machine name", "Empty means " + Environment.MachineName + "."),
                    (nameof(NodeSettingOptions.StartWithWindows), "Start with Windows", null),
                    (nameof(NodeSettingOptions.Paused), "Paused (no new jobs)", null)
                ]),
                ("Processor, memory and jobs",
                [
                    (nameof(NodeSettingOptions.MaxCpuPercent), "Processor share for all jobs", null),
                    (nameof(NodeSettingOptions.MaxMemoryPercent), "Memory share for all jobs", null),
                    (nameof(NodeSettingOptions.MinFreeMemoryGiB), "Below this free memory no new job", null),
                    (nameof(NodeSettingOptions.MaxConcurrentJobs), "Jobs at once (0 = as many as fit)", null)
                ]),
                ("Disk",
                [
                    (nameof(NodeSettingOptions.MaxDataDiskGiB), "Disk space for caches and job folders", null),
                    (nameof(NodeSettingOptions.MinFreeDiskGiB), "Disk space always left free", "Can only be raised."),
                    (nameof(NodeSettingOptions.PackageCacheGiB), "Cache for scripts and tools", "A part of the disk space for caches."),
                    (nameof(NodeSettingOptions.ArtifactCacheGiB), "Cache for input files", "A part of the disk space for caches.")
                ]),
                ("When jobs run",
                [
                    (nameof(NodeSettingOptions.OnlyWhenIdle), "Only when idle", null),
                    (nameof(NodeSettingOptions.IdleMinutes), "The PC counts as unused after", null),
                    (nameof(NodeSettingOptions.InUseCpuPercent), "Processor share while somebody uses the PC", "Not above the share for all jobs."),
                    (nameof(NodeSettingOptions.RunOnBattery), "Run jobs on battery", null),
                    (nameof(NodeSettingOptions.StopOnBatteryPercent), "Interrupt a running job at this battery level", "Used while jobs do not run on battery."),
                    (nameof(NodeSettingOptions.KeepAwakeWhileRunning), "Keep the computer awake while a job runs on mains power", null),
                    (nameof(NodeSettingOptions.OwnerJobsFirst), "Own jobs before jobs of members", null)
                ]),
                ("Sharing and updates",
                [
                    (nameof(NodeSettingOptions.AcceptSharedJobs), "Allow shared jobs", noEffect),
                    (nameof(NodeSettingOptions.AutoApproveOwnScripts), "Run my own scripts without asking", noEffect),
                    (nameof(NodeSettingOptions.UpdateWhenIdle), "Install updates when no job runs", "Only while this window and the main window are closed.")
                ]),
                ("Notifications and logs",
                [
                    (nameof(NodeSettingOptions.QuietWhileWorking), "Quiet while I work", "No toasts, except security events and decisions."),
                    (nameof(NodeSettingOptions.LogDays), "Keep the log files for", null)
                ])
            ];

            foreach ((string title, (string Key, string Label, string? Note)[] rows) in sections)
            {
                StackPanel stackPanel_Section = new();

                foreach ((string key, string label, string? note) in rows)
                {
                    if (!hasBattery && key is nameof(NodeSettingOptions.RunOnBattery) or nameof(NodeSettingOptions.StopOnBatteryPercent))
                    {
                        continue;
                    }

                    labels[key] = label;
                    AddRow(stackPanel_Section, key, label, note, nodeSettingDefinitions.GetValueOrDefault(key), nodeSettingOptions_Current, nodeSettingOptions_Default);
                }

                StackPanel_Settings.Children.Add(new GroupBox() { Header = title, Content = stackPanel_Section });
            }

            if (controls[nameof(NodeSettingOptions.OnlyWhenIdle)] is CheckBox checkBox_OnlyWhenIdle)
            {
                checkBox_OnlyWhenIdle.Checked += (s, e) => ShowIdleRows(true);
                checkBox_OnlyWhenIdle.Unchecked += (s, e) => ShowIdleRows(false);
                ShowIdleRows(checkBox_OnlyWhenIdle.IsChecked == true);
            }
        }

        /// <summary>
        /// Saves what was changed. A refused change is shown in the window in words, nothing is written and the window stays.
        /// </summary>
        /// <returns>true when the changes were saved, or there were none.</returns>
        public bool Save()
        {
            Dictionary<string, string?> values = [];
            foreach (KeyValuePair<string, Control> keyValuePair in controls)
            {
                string value = Value(keyValuePair.Value);
                if (value != initials[keyValuePair.Key])
                {
                    values[keyValuePair.Key] = value;
                }
            }

            List<string> errors = values.Count == 0 ? [] : func_Save?.Invoke(values) ?? [];

            TextBlock_Error.Text = errors.Count == 0 ? string.Empty : string.Join(Environment.NewLine, errors.Select(Readable)) + Environment.NewLine + "Nothing was saved.";
            TextBlock_Error.Visibility = errors.Count == 0 ? Visibility.Collapsed : Visibility.Visible;

            return errors.Count == 0;
        }

        private static string Value(Control control)
        {
            return control switch
            {
                CheckBox checkBox => (checkBox.IsChecked == true).ToString(),
                TextBox textBox => textBox.Text.Trim(),
                _ => string.Empty
            };
        }

        private static void Apply(Control control, string value)
        {
            if (control is CheckBox checkBox)
            {
                checkBox.IsChecked = string.Equals(value, bool.TrueString, StringComparison.OrdinalIgnoreCase);
            }
            else if (control is TextBox textBox)
            {
                textBox.Text = value;
            }
        }

        private void AddRow(StackPanel stackPanel_Section, string key, string label, string? note, NodeSettingDefinition? nodeSettingDefinition, NodeSettingOptions nodeSettingOptions_Current, NodeSettingOptions nodeSettingOptions_Default)
        {
            bool isNumber = nodeSettingDefinition is not null && nodeSettingDefinition.Unit != "switch";
            bool isSwitch = !isNumber && key != nameof(NodeSettingOptions.DisplayName);

            string value = Query.NodeSettingValue(nodeSettingOptions_Current, key) ?? string.Empty;
            string value_Default = isNumber ? nodeSettingDefinition!.DefaultValue.ToString(CultureInfo.CurrentCulture) : Query.NodeSettingValue(nodeSettingOptions_Default, key) ?? string.Empty;

            string description;
            if (isNumber)
            {
                description = string.Format(CultureInfo.CurrentCulture, "{0} to {1}, default {2}", nodeSettingDefinition!.Minimum, nodeSettingDefinition.Maximum, value_Default);
            }
            else if (isSwitch)
            {
                description = "Default: " + (string.Equals(value_Default, bool.TrueString, StringComparison.Ordinal) ? "on" : "off");
            }
            else
            {
                description = "1 to 100 characters; default: the Windows name";
            }

            // The line above a row belongs to it, so that a hidden row takes its line along.
            StackPanel stackPanel = new();
            if (stackPanel_Section.Children.Count > 0)
            {
                Border border_Line = new() { Margin = new Thickness(0, 8, 0, 6) };
                border_Line.SetResourceReference(StyleProperty, "Style_Border_Line");
                stackPanel.Children.Add(border_Line);
            }

            DockPanel dockPanel = new();

            // Segoe Fluent Icons: Undo. It can be clicked only while the value is not the default.
            Button button = new() { Tag = "\uE7A7", ToolTip = "Reset to default", Margin = new Thickness(4, 0, -6, 0), VerticalAlignment = VerticalAlignment.Center };
            button.SetResourceReference(StyleProperty, "Style_Button_Icon");
            AutomationProperties.SetName(button, "Reset " + label + " to default");
            DockPanel.SetDock(button, Dock.Right);
            dockPanel.Children.Add(button);

            Control control;
            if (isSwitch)
            {
                control = new CheckBox() { Content = new TextBlock() { Text = label, TextWrapping = TextWrapping.Wrap }, VerticalAlignment = VerticalAlignment.Center };
                dockPanel.Children.Add(control);
            }
            else
            {
                TextBox textBox = new() { Width = isNumber ? 72 : 240, MaxLength = isNumber ? 6 : 100, VerticalAlignment = VerticalAlignment.Center };
                if (isNumber)
                {
                    // One width for every unit, so that the boxes stand in one column.
                    TextBlock textBlock_Unit = new() { Text = nodeSettingDefinition!.Unit, Width = 52, Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                    textBlock_Unit.SetResourceReference(TextBlock.ForegroundProperty, "SolidColorBrush_Muted");
                    DockPanel.SetDock(textBlock_Unit, Dock.Right);
                    dockPanel.Children.Add(textBlock_Unit);
                }

                DockPanel.SetDock(textBox, Dock.Right);
                dockPanel.Children.Add(textBox);
                dockPanel.Children.Add(new Label() { Content = new TextBlock() { Text = label, TextWrapping = TextWrapping.Wrap }, Target = textBox, Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center });

                control = textBox;
            }

            AutomationProperties.SetName(control, label);
            stackPanel.Children.Add(dockPanel);

            // Under the words of a switch, not under its box.
            TextBlock textBlock_Description = new() { Text = note is null ? description : description + ". " + note, Margin = new Thickness(isSwitch ? 26 : 0, 0, 0, 0) };
            textBlock_Description.SetResourceReference(StyleProperty, "Style_TextBlock_Muted");
            stackPanel.Children.Add(textBlock_Description);

            stackPanel_Section.Children.Add(stackPanel);

            Apply(control, value);
            initials[key] = Value(control);
            controls[key] = control;

            button.Click += (s, e) =>
            {
                Apply(control, value_Default);

                // The button is of no use now and gives up the focus.
                control.Focus();
            };

            RefreshReset();
            if (control is CheckBox checkBox)
            {
                checkBox.Checked += (s, e) => RefreshReset();
                checkBox.Unchecked += (s, e) => RefreshReset();
            }
            else if (control is TextBox textBox)
            {
                textBox.TextChanged += (s, e) => RefreshReset();
            }

            void RefreshReset()
            {
                button.IsEnabled = !string.Equals(Value(control), value_Default, StringComparison.OrdinalIgnoreCase);
            }

            RegisterName("Panel_" + key, stackPanel);
            RegisterName((isSwitch ? "CheckBox_" : "TextBox_") + key, control);
            RegisterName("Button_Reset_" + key, button);
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            if (Save())
            {
                Close();
            }
        }

        // The rules name the settings as the file does; the user knows them by their labels.
        private string Readable(string error)
        {
            string result = error;
            foreach (KeyValuePair<string, string> keyValuePair in labels.OrderByDescending(x => x.Key.Length))
            {
                result = result.Replace(keyValuePair.Key, "\u201c" + keyValuePair.Value + "\u201d", StringComparison.Ordinal);
            }

            if (error.Contains(nameof(NodeSettingOptions.InUseCpuPercent), StringComparison.Ordinal) && controls[nameof(NodeSettingOptions.OnlyWhenIdle)] is CheckBox { IsChecked: not true })
            {
                result += " Tick \u201cOnly when idle\u201d to see the share while somebody uses the PC.";
            }

            return result;
        }

        private void ShowIdleRows(bool visible)
        {
            foreach (string key in new[] { nameof(NodeSettingOptions.IdleMinutes), nameof(NodeSettingOptions.InUseCpuPercent) })
            {
                ((FrameworkElement)FindName("Panel_" + key)).Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
