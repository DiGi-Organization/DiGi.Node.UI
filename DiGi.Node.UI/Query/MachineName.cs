using DiGi.Node.UI.Classes;
using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the name this machine is shown under: the display name of the settings, or else the Windows computer name.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings, or null for the Windows computer name.</param>
        /// <returns>The name of the machine.</returns>
        public static string MachineName(NodeSettingOptions? nodeSettingOptions)
        {
            return string.IsNullOrWhiteSpace(nodeSettingOptions?.DisplayName) ? Environment.MachineName : nodeSettingOptions.DisplayName;
        }
    }
}
