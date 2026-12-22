using System;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the counted progress of a job as text, for example <c>4,210 / 12,000  (35 %)</c>.
        /// </summary>
        /// <param name="current">How many items are done, or null.</param>
        /// <param name="total">How many items there are, or null.</param>
        /// <returns>The text, empty when nothing is counted.</returns>
        public static string ProgressText(long? current, long? total)
        {
            if (current is not long current_Value)
            {
                return string.Empty;
            }

            if (total is not long total_Value || total_Value <= 0)
            {
                return current_Value.ToString("N0", CultureInfo.CurrentCulture);
            }

            int percent = (int)Math.Clamp(current_Value * 100.0 / total_Value, 0, 100);

            return string.Format(CultureInfo.CurrentCulture, "{0:N0} / {1:N0} ({2} %)", current_Value, total_Value, percent);
        }
    }
}
