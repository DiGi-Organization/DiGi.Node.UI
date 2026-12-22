using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes state.json atomically.
        /// </summary>
        /// <param name="nodeTrayData">What the tray remembers.</param>
        /// <param name="path">The path of the file.</param>
        /// <returns>true when the file was written.</returns>
        public static bool Write(this NodeTrayData? nodeTrayData, string? path)
        {
            return WriteAllTextAtomically(path, nodeTrayData?.ToJsonObject()?.ToJsonString());
        }
    }
}
