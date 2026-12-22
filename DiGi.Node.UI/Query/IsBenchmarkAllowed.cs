namespace DiGi.Node.UI
{
    public static partial class Query
    {
        // Above this share other programs would falsify the score (04 §3.2).
        private const int BenchmarkOtherCpuPercent = 20;

        /// <summary>
        /// Gets whether a due benchmark may start now (D60). It waits for a quiet computer; a job always goes first.
        /// </summary>
        /// <param name="hasJob">Whether a job is held or can be claimed.</param>
        /// <param name="canClaim">Whether the settings and the state of the computer let jobs run now.</param>
        /// <param name="hasTurn">Whether this Windows profile has the turn (D55).</param>
        /// <param name="onBattery">Whether the computer runs on battery, or null when unknown.</param>
        /// <param name="otherCpuPercent">The processor share of other programs, or null when unknown, which waits.</param>
        /// <param name="isRequested">Whether the user asked with Measure again, which skips only the check of other programs.</param>
        /// <returns>True when the benchmark may start.</returns>
        public static bool IsBenchmarkAllowed(bool hasJob, bool canClaim, bool hasTurn, bool? onBattery, int? otherCpuPercent, bool isRequested)
        {
            return !hasJob && canClaim && hasTurn && onBattery != true && (isRequested || otherCpuPercent <= BenchmarkOtherCpuPercent);
        }
    }
}
