using System;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the pause before the next try: the first pause doubled with every failure in a row, never longer than the longest.
        /// </summary>
        /// <param name="failures">The number of failures in a row; 1 or less gives the first pause.</param>
        /// <param name="first">The pause after the first failure.</param>
        /// <param name="longest">The longest pause.</param>
        /// <returns>The pause.</returns>
        public static TimeSpan RetryDelay(int failures, TimeSpan first, TimeSpan longest)
        {
            double factor = Math.Pow(2, Math.Clamp(failures, 1, 31) - 1);

            return TimeSpan.FromTicks((long)Math.Min(first.Ticks * factor, longest.Ticks));
        }
    }
}
