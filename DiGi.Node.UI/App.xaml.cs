using DiGi.Node.UI.Classes;
using System.Windows;
using System.Windows.Threading;

namespace DiGi.Node.UI
{
    /// <summary>
    /// The WPF application of DiGi Node; the tray context owns its lifetime.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The tray context lives as long as the process, and its Exit disposes the icon.")]
    public partial class App : System.Windows.Application
    {
        private NodeTrayApplicationContext? nodeTrayApplicationContext;

        /// <summary>
        /// Starts the tray: points the log at the data folder, creates the tray context and shuts down when this start is not the first one of this Windows user.
        /// </summary>
        /// <param name="e">The arguments of the start.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string dataDirectory = Query.DataDirectory();
            Serilog.Settings.LoggerManager.Directory = dataDirectory;

            DispatcherUnhandledException += OnDispatcherUnhandledException;

            nodeTrayApplicationContext = new NodeTrayApplicationContext(dataDirectory, !Query.IsAutostart(e.Args));
            if (nodeTrayApplicationContext.IsSecondaryInstance || nodeTrayApplicationContext.IsBlockedByAnotherAccount)
            {
                Shutdown();
            }
        }

        /// <summary>
        /// Ends the work of the tray before the process ends.
        /// </summary>
        /// <param name="e">The arguments of the exit.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            nodeTrayApplicationContext?.Stop();

            base.OnExit(e);
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Serilog.Modify.Log(e.Exception, "{Type}: an unhandled exception reached the dispatcher", nameof(App));

            // A running tray keeps running, with the error in the log. A start that failed must end the process instead of
            // leaving one without an icon that still holds the single-instance guard.
            e.Handled = nodeTrayApplicationContext is not null;
        }
    }
}
