namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets what the banner says about an update that is downloaded and checked (09 §5).
        /// </summary>
        /// <param name="version">The version that is ready, or null.</param>
        /// <param name="isWaiting">Whether it waits for the running jobs to end.</param>
        /// <param name="isInstalling">Whether it is being installed.</param>
        /// <param name="isRequired">Whether the server gives this version no more jobs.</param>
        /// <returns>The text, or null when there is nothing to say.</returns>
        public static string? UpdateText(string? version, bool isWaiting, bool isInstalling, bool isRequired)
        {
            if (isInstalling)
            {
                return "Updating to " + version + ". DiGi Node restarts by itself.";
            }

            if (isWaiting)
            {
                return "DiGi Node updates when the running jobs have ended. It starts no new job until then.";
            }

            if (version is null)
            {
                return null;
            }

            return isRequired ? "Update required: " + version + " is ready." : "Update " + version + " is available";
        }
    }
}
