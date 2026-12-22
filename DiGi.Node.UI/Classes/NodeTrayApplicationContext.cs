using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Windows;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Resources;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The tray application of DiGi Node: one per Windows user, with its icon, its menu and its window.
    /// </summary>
    public class NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<MainWindow>
    {
        private readonly ToolStripMenuItem? toolStripMenuItem_Pause;

        private bool? startWithWindows_Applied;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTrayApplicationContext"/> class: it reads the data folder, builds the tray and applies Start with Windows. A second start and a blocked start do none of this.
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
            contextMenuStrip.Items.Insert(3, new ToolStripMenuItem("Open in browser", null, (object? s, EventArgs e) => OpenInBrowser()));

            string path_Settings = Path.Combine(dataDirectory, FileName.Settings);
            NodeIdentity? nodeIdentity = Create.NodeIdentity(Path.Combine(dataDirectory, FileName.Identity));

            mainWindow.SetData(Create.NodeSettingOptions(path_Settings), path_Settings, nodeIdentity?.NodeId is not null);
            mainWindow.NodeSettingOptionsChanged += OnNodeSettingOptionsChanged;

            UpdateTray();
            ApplyStartWithWindows();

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

            return Query.HoverText(Query.MachineName(mainWindow.NodeSettingOptions), mainWindow.TrayState);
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

        private static void OpenInBrowser()
        {
            try
            {
                using Process? process = Process.Start(new ProcessStartInfo(Address.Nodes) { UseShellExecute = true });
            }
            catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
            {
                Serilog.Modify.Log(exception, "{Type}: the browser could not be opened", nameof(NodeTrayApplicationContext));
            }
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
