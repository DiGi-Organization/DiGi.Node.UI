using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using System.Globalization;
using System.Text;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Writes the diagnostics as text: versions, the sandbox check, the connection, the ids and states of the jobs and the log lines. The whole text goes through <see cref="RedactedText(string)"/>.
        /// </summary>
        /// <param name="nodeDiagnostics">The diagnostics, or null.</param>
        /// <returns>The text, or null when <paramref name="nodeDiagnostics"/> is null.</returns>
        public static string? DiagnosticsText(NodeDiagnostics? nodeDiagnostics)
        {
            if (nodeDiagnostics is null)
            {
                return null;
            }

            StringBuilder stringBuilder = new();
            stringBuilder.AppendLine("DiGi Node diagnostics");

            if (nodeDiagnostics.CreatedAt is System.DateTimeOffset createdAt)
            {
                stringBuilder.AppendLine("Collected: " + createdAt.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture));
            }

            string runtimeApi = nodeDiagnostics.RuntimeApi?.ToString(CultureInfo.InvariantCulture) ?? "unknown";
            stringBuilder.AppendLine("Version: " + (nodeDiagnostics.ApplicationVersion ?? "unknown"));
            stringBuilder.AppendLine("Worker: " + (nodeDiagnostics.WorkerVersion ?? "none") + ", runtime API: " + runtimeApi);
            stringBuilder.AppendLine("Windows: " + (nodeDiagnostics.OsVersion ?? "unknown"));

            string sandbox = !nodeDiagnostics.HasWorkerHost ? "no sandbox check in this version" : nodeDiagnostics.SandboxOk switch
            {
                true => "passed",
                false => "failed",
                null => "not checked yet"
            };
            stringBuilder.AppendLine("Sandbox check: " + sandbox);

            string delivered = nodeDiagnostics.IsDelivered switch
            {
                true => "delivered",
                false => "not delivered",
                null => "none yet"
            };
            stringBuilder.AppendLine("Connection: " + StateText(nodeDiagnostics.NodeSessionState));
            stringBuilder.AppendLine("Last heartbeat: " + delivered);
            stringBuilder.AppendLine("Busy reason: " + (nodeDiagnostics.NodeBusyReason == NodeBusyReason.Undefined ? "none" : nodeDiagnostics.NodeBusyReason.ToString()) + (nodeDiagnostics.IsPaused ? ", paused" : string.Empty));

            stringBuilder.AppendLine(nodeDiagnostics.NodeJobInfos is { Count: > 0 } ? "Jobs:" : "Jobs: none");
            foreach (NodeJobInfo nodeJobInfo in nodeDiagnostics.NodeJobInfos ?? [])
            {
                string state = nodeJobInfo.IsStopping ? "stopping" : nodeJobInfo.IsInterrupted ? "interrupted" : nodeJobInfo.IsOffline ? "running, offline" : "running";
                stringBuilder.AppendLine("  " + nodeJobInfo.JobId.ToString("D", CultureInfo.InvariantCulture) + ": " + state);
            }

            if (nodeDiagnostics.LogLines is null)
            {
                stringBuilder.AppendLine("Log: could not be read");
            }
            else
            {
                stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Log (last {0} lines):", nodeDiagnostics.LogLines.Count));
                foreach (string logLine in nodeDiagnostics.LogLines)
                {
                    stringBuilder.AppendLine(logLine);
                }
            }

            return RedactedText(stringBuilder.ToString());
        }
    }
}
