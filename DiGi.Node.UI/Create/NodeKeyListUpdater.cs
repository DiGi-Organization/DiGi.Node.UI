using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Constants;
using System.IO;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates what keeps the list of server keys (07 §5).
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <returns>The updater. The caller disposes it.</returns>
        internal static NodeKeyListUpdater NodeKeyListUpdater(string dataDirectory)
        {
            return new NodeKeyListUpdater(ReleaseHttpClient(), Query.ReleasePackageKeys(), Path.Combine(dataDirectory, FileName.KeyList));
        }
    }
}
