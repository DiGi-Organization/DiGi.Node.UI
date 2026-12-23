using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The newest token of one job. Every renewal of the lease replaces the token on the server, so a download that is refused with an older one waits here for the next. Thread-safe.
    /// </summary>
    public class NodeJobToken
    {
        private readonly Lock @lock = new();

        private TaskCompletionSource taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        private string? token;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobToken"/> class.
        /// </summary>
        /// <param name="token">The token of the claim, or null when there is none yet.</param>
        public NodeJobToken(string? token)
        {
            this.token = string.IsNullOrEmpty(token) ? null : token;
        }

        /// <summary>
        /// Gets the newest token without waiting.
        /// </summary>
        /// <param name="token_Refused">The token the server did not take, or null.</param>
        /// <returns>The token, or null when there is none or only the refused one.</returns>
        public string? Get(string? token_Refused)
        {
            lock (@lock)
            {
                return token == token_Refused ? null : token;
            }
        }

        /// <summary>
        /// Gets the newest token that is not the refused one, and waits for it when there is none. Whether it still comes is decided by the lease of the job, which ends the wait with the cancellation.
        /// </summary>
        /// <param name="token_Refused">The token the server did not take, or null.</param>
        /// <param name="cancellationToken">The token that cancels the wait.</param>
        /// <returns>The token.</returns>
        public async Task<string> GetAsync(string? token_Refused, CancellationToken cancellationToken = default)
        {
            while (true)
            {
                Task task;
                lock (@lock)
                {
                    if (token is not null && token != token_Refused)
                    {
                        return token;
                    }

                    task = taskCompletionSource.Task;
                }

                await task.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Keeps the token of a renewal or a resume. An answer without one changes nothing.
        /// </summary>
        /// <param name="token">The new token, or null.</param>
        public void Set(string? token)
        {
            TaskCompletionSource taskCompletionSource_Temp;
            lock (@lock)
            {
                if (string.IsNullOrEmpty(token) || token == this.token)
                {
                    return;
                }

                this.token = token;
                taskCompletionSource_Temp = taskCompletionSource;
                taskCompletionSource = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            }

            taskCompletionSource_Temp.SetResult();
        }
    }
}
