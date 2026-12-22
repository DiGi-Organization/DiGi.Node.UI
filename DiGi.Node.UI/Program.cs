using System;
using Velopack;

namespace DiGi.Node.UI
{
    /// <summary>
    /// The entry point of DiGi Node.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Lets the installer do its part, then runs the tray. The installer starts the program with arguments of its own at an install, an update and an uninstall, and expects it to end without a window; the call below does not return then.
        /// </summary>
        [STAThread]
        public static void Main()
        {
            // An update is applied only after the tray checked it and the user agreed. By default Velopack installs any newer package that lies in its folder, unchecked, at the next start (09 §5).
            VelopackApp.Build()
                .SetAutoApplyOnStartup(false)
                .SetAppUserModelId(Constants.RegistryName.ApplicationUserModelId)
                .OnBeforeUninstallFastCallback(_ => Modify.Uninstall())
                .Run();

            App app = new();
            app.InitializeComponent();
            app.Run();
        }
    }
}
