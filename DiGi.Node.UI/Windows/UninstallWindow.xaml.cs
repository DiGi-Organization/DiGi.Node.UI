using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;

namespace DiGi.Node.UI.Windows
{
    /// <summary>
    /// Asks at an uninstall whether the downloaded scripts and tools stay for a later install (09 §7). It answers itself with "Remove", because the installer does not wait for long.
    /// </summary>
    public partial class UninstallWindow : Window
    {
        private readonly DispatcherTimer dispatcherTimer;

        private readonly TimeSpan timeout;

        private readonly long timestamp = Stopwatch.GetTimestamp();

        /// <summary>
        /// Initializes a new instance of the <see cref="UninstallWindow"/> class. The time to answer starts now.
        /// </summary>
        /// <param name="size">The size of the downloads in bytes.</param>
        /// <param name="timeout">The time after which the window closes with "Remove".</param>
        public UninstallWindow(long size, TimeSpan timeout)
        {
            this.timeout = timeout;

            InitializeComponent();
            this.ApplyHighContrast();

            TextBlock_Question.Text = "Keep the downloaded scripts and tools (" + Query.SizeText(size) + ") for a later install?";
            UpdateCountdown();

            dispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher) { Interval = TimeSpan.FromMilliseconds(200) };
            dispatcherTimer.Tick += DispatcherTimer_Tick;
            dispatcherTimer.Start();
            Closed += UninstallWindow_Closed;
        }

        /// <summary>
        /// Gets whether the user chose to keep the downloads.
        /// </summary>
        public bool IsKept { get; private set; }

        private void Button_Keep_Click(object sender, RoutedEventArgs e)
        {
            IsKept = true;
            Close();
        }

        private void Button_Remove_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void DispatcherTimer_Tick(object? sender, EventArgs e)
        {
            if (Stopwatch.GetElapsedTime(timestamp) >= timeout)
            {
                Close();
                return;
            }

            UpdateCountdown();
        }

        private void UninstallWindow_Closed(object? sender, EventArgs e)
        {
            dispatcherTimer.Stop();
        }

        private void UpdateCountdown()
        {
            int seconds = Math.Max(1, (int)Math.Ceiling((timeout - Stopwatch.GetElapsedTime(timestamp)).TotalSeconds));
            TextBlock_Countdown.Text = string.Format(CultureInfo.InvariantCulture, "Without an answer they are removed in {0} s.", seconds);
        }
    }
}
