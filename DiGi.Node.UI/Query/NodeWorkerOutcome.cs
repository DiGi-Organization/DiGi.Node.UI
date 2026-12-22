using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using DiGi.Node.UI.Enums;
using System.Globalization;

namespace DiGi.Node.UI
{
    public static partial class Query
    {
        // E_OUTOFMEMORY, STATUS_NO_MEMORY and STATUS_COMMITMENT_LIMIT.
        private static readonly uint[] outOfMemoryExitCodes = [0x8007000E, 0xC0000017, 0xC000012D];

        /// <summary>
        /// Gets how a job ended from what the tray saw. The first matching rule wins: a finished result counts even when a stop was asked for or the memory was short on the way; then the stop, the time limit, the memory limit, a broken protocol, the error of the job, and last a crash.
        /// <para>The peak memory decides nothing: .NET gives up at three quarters of the limit (18 §12.1). A stack overflow for lack of memory that Windows did not report stays a crash.</para>
        /// </summary>
        /// <param name="nodeWorkerExit">What the tray saw, or null when nothing is known.</param>
        /// <returns>How the job ended.</returns>
        public static Classes.NodeWorkerOutcome NodeWorkerOutcome(NodeWorkerExit? nodeWorkerExit)
        {
            NodeWorkerMessage? nodeWorkerMessage = nodeWorkerExit?.NodeWorkerMessage;
            if (nodeWorkerExit is null)
            {
                return failed(NodeJobReason.Crash, "WorkerLost", "The worker ended and nothing is known about it.");
            }

            if (nodeWorkerMessage?.NodeWorkerMessageType == NodeWorkerMessageType.Result && nodeWorkerExit.ExitCode == 0 && !nodeWorkerExit.IsProtocolBroken)
            {
                return new Classes.NodeWorkerOutcome(NodeOutboxKind.Complete, NodeJobReason.Undefined, nodeWorkerMessage.Json, null, null, nodeWorkerExit.NodeJobMeasures);
            }

            if (nodeWorkerExit.IsStopRequested)
            {
                return new Classes.NodeWorkerOutcome(NodeOutboxKind.Canceled, NodeJobReason.Undefined, null, null, null, nodeWorkerExit.NodeJobMeasures);
            }

            if (nodeWorkerExit.IsTimedOut)
            {
                return failed(NodeJobReason.Timeout, "Timeout", "The job reached its time limit.");
            }

            bool isError = nodeWorkerMessage?.NodeWorkerMessageType == NodeWorkerMessageType.Error;
            bool isOutOfMemory = nodeWorkerExit.ExitCode is uint exitCode && System.Array.IndexOf(outOfMemoryExitCodes, exitCode) >= 0;
            if (nodeWorkerExit.IsMemoryLimitHit || isOutOfMemory || (isError && nodeWorkerMessage!.IsOutOfMemory))
            {
                return failed(NodeJobReason.MemoryLimit, "MemoryLimit", "The job needed more memory than it may use.");
            }

            if (nodeWorkerExit.IsProtocolBroken)
            {
                return failed(NodeJobReason.Crash, "Protocol", "The worker sent something that cannot be read.");
            }

            if (isError)
            {
                return failed(NodeJobReason.Undefined, nodeWorkerMessage!.ErrorType, nodeWorkerMessage.Message);
            }

            string code = nodeWorkerExit.ExitCode is uint exitCode_Crash ? string.Concat("0x", exitCode_Crash.ToString("X8", CultureInfo.InvariantCulture)) : "unknown";
            return failed(NodeJobReason.Crash, "Crash", string.Concat("The worker ended without a result (exit code ", code, ")."));

            Classes.NodeWorkerOutcome failed(NodeJobReason nodeJobReason, string? errorType, string? message)
            {
                return new Classes.NodeWorkerOutcome(NodeOutboxKind.Fail, nodeJobReason, null, errorType, message, nodeWorkerExit?.NodeJobMeasures);
            }
        }
    }
}
