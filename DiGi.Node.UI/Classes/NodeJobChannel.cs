using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Sends the requests of the job routes with the session of the machine. A 401 drops the refused token and sends once more with a new one.
    /// </summary>
    public class NodeJobChannel
    {
        private readonly NodeSession nodeSession;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobChannel"/> class.
        /// </summary>
        /// <param name="nodeSession">The session of the machine.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        public NodeJobChannel(NodeSession nodeSession, NodeWebAPIClient nodeWebAPIClient)
        {
            this.nodeSession = nodeSession;
            this.nodeWebAPIClient = nodeWebAPIClient;
        }

        /// <summary>
        /// Gets the client itself, for the requests that carry a token of a job.
        /// </summary>
        public NodeWebAPIClient NodeWebAPIClient => nodeWebAPIClient;

        /// <summary>
        /// Sets whether this machine holds a job, so that its session retries quickly (<see cref="NodeSession.IsJobHeld"/>).
        /// </summary>
        public bool IsJobHeld
        {
            set => nodeSession.IsJobHeld = value;
        }

        /// <summary>
        /// Sends one request.
        /// </summary>
        /// <typeparam name="T">The answer of the route.</typeparam>
        /// <param name="func">Makes the call with the client and the token.</param>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>The answer; status 0 when there is no session.</returns>
        public async Task<NodeWebAPIResult<T>> SendAsync<T>(Func<NodeWebAPIClient, string, CancellationToken, Task<NodeWebAPIResult<T>>> func, CancellationToken cancellationToken = default)
            where T : class
        {
            for (int attempt = 0; ; attempt++)
            {
                string? token = await nodeSession.GetTokenAsync(cancellationToken).ConfigureAwait(false);
                if (token is null)
                {
                    return new NodeWebAPIResult<T>(0, null, null, "No session of the machine.", null);
                }

                NodeWebAPIResult<T> result = await func(nodeWebAPIClient, token, cancellationToken).ConfigureAwait(false);
                if (result.StatusCode != 401)
                {
                    return result;
                }

                nodeSession.Invalidate(token);

                if (attempt > 0)
                {
                    return result;
                }
            }
        }
    }
}
