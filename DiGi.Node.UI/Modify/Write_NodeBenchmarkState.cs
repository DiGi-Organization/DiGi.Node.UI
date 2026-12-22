using DiGi.Node.UI.Classes;

namespace DiGi.Node.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes benchmark.json atomically.
        /// </summary>
        /// <param name="nodeBenchmarkState">The last benchmark.</param>
        /// <param name="path">The path of the file.</param>
        /// <returns>true when the file was written.</returns>
        public static bool Write(this NodeBenchmarkState? nodeBenchmarkState, string? path)
        {
            return WriteAllTextAtomically(path, nodeBenchmarkState?.ToJsonObject()?.ToJsonString());
        }
    }
}
