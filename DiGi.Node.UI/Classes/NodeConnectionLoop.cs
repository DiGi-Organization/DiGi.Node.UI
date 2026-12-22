using DiGi.Node.UI.Constants;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The background loop of a paired machine (08 §6): about once a minute it keeps the session and rotates the key when due.
    /// </summary>
    public class NodeConnectionLoop
    {
        private readonly Func<TimeSpan, CancellationToken, Task>? delayAsync;

        private readonly NodeSession nodeSession;

        private readonly TimeProvider? timeProvider;

        private int rotationFailures;

        private DateTimeOffset? rotationNotBefore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConnectionLoop"/> class.
        /// </summary>
        /// <param name="nodeSession">The session to keep.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">How to wait between two rounds, or null to wait on the clock.</param>
        public NodeConnectionLoop(NodeSession nodeSession, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.nodeSession = nodeSession;
            this.timeProvider = timeProvider;
            this.delayAsync = delayAsync;
        }

        /// <summary>
        /// Runs until cancelled. A failure of one round is logged and the next round follows.
        /// </summary>
        /// <param name="cancellationToken">The token that ends the loop.</param>
        /// <returns>A task that ends only with the cancellation.</returns>
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await RoundAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(exception, "{Type}: a round of the connection failed", nameof(NodeConnectionLoop));
                }

                TimeSpan delay = Timing.Loop;
                if (nodeSession.NextAttemptAt is DateTimeOffset dateTimeOffset && dateTimeOffset - Now() is TimeSpan remaining && remaining < delay)
                {
                    delay = remaining > TimeSpan.FromSeconds(1) ? remaining : TimeSpan.FromSeconds(1);
                }

                await (delayAsync is not null ? delayAsync(delay, cancellationToken) : Task.Delay(delay, timeProvider ?? TimeProvider.System, cancellationToken)).ConfigureAwait(false);
            }
        }

        private DateTimeOffset Now()
        {
            return (timeProvider ?? TimeProvider.System).GetUtcNow();
        }

        private async Task RoundAsync(CancellationToken cancellationToken)
        {
            if (await nodeSession.GetTokenAsync(cancellationToken).ConfigureAwait(false) is null)
            {
                return;
            }

            // A wait longer than the longest one set here comes from a clock that was set back.
            if ((rotationNotBefore - Now() is TimeSpan remaining && remaining > TimeSpan.Zero && remaining <= Timing.LongestRotationRetry) || !nodeSession.IsKeyRotationDue)
            {
                return;
            }

            if (await nodeSession.RotateKeyAsync(cancellationToken).ConfigureAwait(false))
            {
                rotationFailures = 0;
                rotationNotBefore = null;
                return;
            }

            // Every try opens sessions, which the server limits.
            rotationFailures++;
            rotationNotBefore = Now() + Query.RetryDelay(rotationFailures, Timing.FirstRotationRetry, Timing.LongestRotationRetry);
        }
    }
}
