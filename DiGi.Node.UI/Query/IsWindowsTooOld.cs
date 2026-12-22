namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the Windows of this machine is too old for jobs: below the build the server needs, or of a build that cannot be read.
        /// </summary>
        /// <param name="osBuild">The build of this machine, or null when it cannot be read.</param>
        /// <param name="minimumWindowsBuild">The build the server needs, or null before the server said one.</param>
        /// <returns>true when the server needs a build this machine does not show.</returns>
        public static bool IsWindowsTooOld(int? osBuild, int? minimumWindowsBuild)
        {
            return minimumWindowsBuild is int minimum && (osBuild is not int build || build < minimum);
        }
    }
}
