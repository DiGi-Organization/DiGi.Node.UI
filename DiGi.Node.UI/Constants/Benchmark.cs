namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// What the benchmark package and the tray agree on (04 §3.2). The package compiles this file too.
    /// </summary>
    internal static class Benchmark
    {
        /// <summary>
        /// The version of the scale. Any change of the kernel, its geometry or how the score is made raises it, because old scores no longer compare.
        /// </summary>
        internal const int Version = 1;

        /// <summary>
        /// The input that asks for a measurement: the number of threads.
        /// </summary>
        internal const string Threads = "benchmarkThreads";

        /// <summary>
        /// The input with the length of one of the six runs in milliseconds. Only facts shorten it.
        /// </summary>
        internal const string RunMilliseconds = "benchmarkMilliseconds";

        /// <summary>
        /// The result: the scores on one thread and on all threads, and the number of threads.
        /// </summary>
        internal const string Result = "benchmark";
    }
}
