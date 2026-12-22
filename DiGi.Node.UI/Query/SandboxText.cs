using DiGi.Node.Enums;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the sentence that says in which sandbox a job runs. It is shown with the job and is the first line of its log.
        /// </summary>
        /// <param name="nodeSandboxMode">The sandbox.</param>
        /// <returns>The sentence, or null for a job that does not run in one yet.</returns>
        public static string? SandboxText(NodeSandboxMode nodeSandboxMode)
        {
            return nodeSandboxMode switch
            {
                NodeSandboxMode.Lpac => "Sandbox: LPAC",
                NodeSandboxMode.AppContainer => "Sandbox: AppContainer",
                _ => null
            };
        }
    }
}
