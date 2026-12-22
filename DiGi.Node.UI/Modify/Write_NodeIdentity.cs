using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes the identity file atomically. It holds the node id and the key names only, no secret.
        /// </summary>
        /// <param name="nodeIdentity">The identity to write.</param>
        /// <param name="path">The path of the identity file.</param>
        /// <returns>true when the file was written.</returns>
        public static bool Write(this NodeIdentity? nodeIdentity, string? path)
        {
            return WriteAllTextAtomically(path, nodeIdentity?.ToJsonObject()?.ToJsonString());
        }
    }
}
