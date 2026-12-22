using DiGi.Node.UI.Classes;
using System.Net;
using System.Net.Http;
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

            // Apart from the control requests, so that a download never holds up a lease (16 §8.1). A redirect could lead anywhere, and a size counts the bytes as they were sent.
            HttpClient httpClient = new(new HttpClientHandler() { AllowAutoRedirect = false, UseCookies = false, AutomaticDecompression = DecompressionMethods.None }) { BaseAddress = Query.ReleaseFeedUri() };
            return new NodeUpdater(httpClient, Query.ReleasePackageKeys(), velopackLocator);
        }
    }
}
