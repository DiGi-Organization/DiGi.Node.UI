using DiGi.Node.UI.Classes;
using Velopack.Locators;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates what looks for updates.
        /// </summary>
        /// <returns>The updater, or null when this program was not installed, for example when it was started from a build folder. The caller disposes it.</returns>
        internal static NodeUpdater? NodeUpdater()
        {
            if (!VelopackLocator.IsCurrentSet || VelopackLocator.Current is not { CurrentlyInstalledVersion: not null, PackagesDir: not null } velopackLocator)
            {
                return null;
            }

            return new NodeUpdater(ReleaseHttpClient(), Query.ReleasePackageKeys(), velopackLocator);
        }
    }
}
