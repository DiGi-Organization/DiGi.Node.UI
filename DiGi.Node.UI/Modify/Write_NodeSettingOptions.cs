using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes the settings file atomically. Settings that break a rule of <see cref="Query.NodeSettingErrors(NodeSettingOptions)"/> are not written.
        /// </summary>
        /// <param name="nodeSettingOptions">The settings to write.</param>
        /// <param name="path">The path of the settings file.</param>
        /// <returns>true when the file was written.</returns>
        public static bool Write(this NodeSettingOptions? nodeSettingOptions, string? path)
        {
            if (Query.NodeSettingErrors(nodeSettingOptions) is not { Count: 0 })
            {
                return false;
            }

            return WriteAllTextAtomically(path, nodeSettingOptions?.ToJsonObject()?.ToJsonString());
        }
    }
}
