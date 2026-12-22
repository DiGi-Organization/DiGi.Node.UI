using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes events.json atomically.
        /// </summary>
        /// <param name="nodeEventData">The events and how far they were read.</param>
        /// <param name="path">The path of the file.</param>
        /// <returns>true when the file was written.</returns>
        public static bool Write(this NodeEventData? nodeEventData, string? path)
        {
            return WriteAllTextAtomically(path, nodeEventData?.ToJsonObject()?.ToJsonString());
        }
    }
}
