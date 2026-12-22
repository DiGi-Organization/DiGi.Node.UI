using System.Collections.Generic;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The result of the sandbox self-check.
    /// </summary>
    internal sealed class NodeCanaryResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCanaryResult"/> class.
        /// </summary>
        /// <param name="failures">What the sandbox did not do as expected.</param>
        /// <param name="unproven">What could not be judged now, for example the network block without a network.</param>
        public NodeCanaryResult(IEnumerable<string> failures, IEnumerable<string> unproven)
        {
            Failures = [.. failures];
            Unproven = [.. unproven];
        }

        /// <summary>
        /// Gets what the sandbox did not do as expected.
        /// </summary>
        public IReadOnlyList<string> Failures { get; }

        /// <summary>
        /// Gets the answer: true only when everything was tried and came out right, null when nothing failed and something could not be judged.
        /// </summary>
        public bool? IsOk => Failures.Count > 0 ? false : Unproven.Count > 0 ? null : true;

        /// <summary>
        /// Gets what could not be judged now.
        /// </summary>
        public IReadOnlyList<string> Unproven { get; }
    }
}
