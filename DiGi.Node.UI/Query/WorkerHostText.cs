namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the sentence that says why no job can run on this computer, whatever it is doing.
        /// </summary>
        /// <param name="hasWorkerHost">Whether this version has a part that runs packages.</param>
        /// <param name="sandboxOk">The result of the sandbox check, or null before one.</param>
        /// <returns>The sentence, or null when jobs can run.</returns>
        public static string? WorkerHostText(bool hasWorkerHost, bool? sandboxOk)
        {
            if (!hasWorkerHost)
            {
                return "Jobs do not run on this machine yet: this version of DiGi Node has no sandbox check.";
            }

            return sandboxOk == true ? null : "Jobs do not run on this machine: the sandbox check has not passed.";
        }
    }
}
