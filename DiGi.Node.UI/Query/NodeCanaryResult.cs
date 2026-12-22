using DiGi.Node.Canary.Classes;
using DiGi.Node.UI.Classes;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Judges the probes of one sandbox. A denial counts only when the same thing works outside; a probe that did not run counts as a failure (07 §4.3).
        /// </summary>
        /// <param name="prefix">The name of the sandbox in the messages.</param>
        /// <param name="nodeCanaryProbes">The probes and what has to come out.</param>
        /// <param name="controls">What came out outside the sandbox, by name.</param>
        /// <param name="results">What came out inside, by name, or null when the package gave no result.</param>
        /// <param name="isNetworkBlockProven">Whether the network has to be blocked by the sandbox itself. Under LPAC the network does not even start, which proves nothing.</param>
        /// <returns>The result.</returns>
        internal static NodeCanaryResult NodeCanaryResult(string prefix, IEnumerable<NodeCanaryProbe> nodeCanaryProbes, IReadOnlyDictionary<string, (string Outcome, int Code)> controls, IReadOnlyDictionary<string, (string Outcome, int Code)>? results, bool isNetworkBlockProven)
        {
            List<string> failures = [];
            List<string> unproven = [];
            foreach (NodeCanaryProbe nodeCanaryProbe in nodeCanaryProbes)
            {
                string outcome = CanaryProbe.Broken;
                int code = 0;
                if (results is not null && results.TryGetValue(nodeCanaryProbe.Name, out (string Outcome, int Code) result))
                {
                    (outcome, code) = result;
                }

                string text = string.Format(CultureInfo.InvariantCulture, "{0}: {1} was {2} (0x{3:X})", prefix, nodeCanaryProbe.Name, outcome, code);
                if (outcome == CanaryProbe.Busy)
                {
                    unproven.Add(text);
                    continue;
                }

                if (outcome != (nodeCanaryProbe.IsAllowed ? CanaryProbe.Allowed : CanaryProbe.Denied))
                {
                    failures.Add(text);
                    continue;
                }

                if (nodeCanaryProbe.IsAllowed)
                {
                    continue;
                }

                bool isProven = controls.TryGetValue(nodeCanaryProbe.Name, out (string Outcome, int Code) control) && control.Outcome == CanaryProbe.Allowed;

                // Any other error can come from the network itself.
                if (nodeCanaryProbe.Kind == CanaryProbe.Connect && isNetworkBlockProven)
                {
                    isProven &= code == (int)SocketError.AccessDenied;
                }

                if (!isProven)
                {
                    text = string.Concat(text, ", but that proves nothing: outside it was ", control.Outcome ?? CanaryProbe.Broken);

                    // These depend on the moment: no network, or another program that has the clipboard open.
                    (nodeCanaryProbe.Kind is CanaryProbe.Connect or CanaryProbe.Resolve || control.Outcome == CanaryProbe.Busy ? unproven : failures).Add(text);
                }
            }

            return new NodeCanaryResult(failures, unproven);
        }
    }
}
