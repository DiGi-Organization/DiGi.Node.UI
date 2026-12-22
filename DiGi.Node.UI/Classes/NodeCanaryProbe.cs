using System.Collections.Generic;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// One thing the self-check tries in a sandbox, and what has to come out.
    /// </summary>
    internal sealed class NodeCanaryProbe
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeCanaryProbe"/> class.
        /// </summary>
        /// <param name="name">The name in the log.</param>
        /// <param name="isAllowed">Whether it has to work; otherwise the sandbox has to stop it.</param>
        /// <param name="kind">The kind, one of the constants of the probe class.</param>
        /// <param name="arguments">What to try it with.</param>
        public NodeCanaryProbe(string name, bool isAllowed, string kind, params string[] arguments)
        {
            Name = name;
            IsAllowed = isAllowed;
            Kind = kind;
            Arguments = arguments;
        }

        /// <summary>
        /// Gets what to try it with.
        /// </summary>
        public IReadOnlyList<string> Arguments { get; }

        /// <summary>
        /// Gets a value indicating whether it has to work; otherwise the sandbox has to stop it.
        /// </summary>
        public bool IsAllowed { get; }

        /// <summary>
        /// Gets the kind.
        /// </summary>
        public string Kind { get; }

        /// <summary>
        /// Gets the name in the log.
        /// </summary>
        public string Name { get; }
    }
}
