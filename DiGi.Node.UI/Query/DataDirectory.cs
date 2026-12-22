using DiGi.Node.UI.Constants;
using System.IO;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the data folder of the tray application, under the local application data of the current Windows user. The folder is not created.
        /// </summary>
        /// <returns>The full path of the data folder.</returns>
        public static string DataDirectory()
        {
            return Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), DirectoryName.Data);
        }
    }
}
