using DiGi.Core.Interfaces;
using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The calls of the tray to the node web API (04 §2). A network error or a timeout is an answer of status 0, never an exception; only a requested cancellation is thrown.
    /// </summary>
    public class NodeWebAPIClient
    {
        // The answers of most routes are a few hundred bytes; anything larger is not an answer of the server.
        private const int AnswerBytes = 64 * 1024;

        // A claim and a resume carry the input (256 KiB) and the checkpoint (256 KiB), which JSON escaping can make several times longer.
        private const int JobAnswerBytes = 4 * 1024 * 1024;

        private readonly HttpClient httpClient;

        private readonly TimeSpan? timeout;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWebAPIClient"/> class.
        /// </summary>
        /// <param name="httpClient">The client to send with; its base address is the address of the server.</param>
        /// <param name="applicationVersion">The version of the tray, sent with every request.</param>
        /// <param name="timeout">The longest time one request may take, or null for <see cref="Timing.Request"/>, and for <see cref="Timing.JobRequest"/> on the job routes.</param>
        public NodeWebAPIClient(HttpClient httpClient, string? applicationVersion, TimeSpan? timeout = null)
        {
            this.httpClient = httpClient;
            this.timeout = timeout;
            ApplicationVersion = applicationVersion;
        }

        /// <summary>
        /// Gets the version of the tray, sent with every request.
        /// </summary>
        public string? ApplicationVersion { get; }

        /// <summary>
        /// Gives a job back (<c>node/jobs/{id}/abandon</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobAbandonRequest">The claim, the reason and whether the worker lives.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobStateResult>> AbandonJobAsync(Guid jobId, NodeJobAbandonRequest? nodeJobAbandonRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobAbandon, jobId, Body(nodeJobAbandonRequest), sessionToken, x => new NodeJobStateResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Acknowledges a cancellation or reports one made at the machine (<c>node/jobs/{id}/canceled</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobCanceledRequest">The claim and the reason.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobStateResult>> CanceledJobAsync(Guid jobId, NodeJobCanceledRequest? nodeJobCanceledRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobCanceled, jobId, Body(nodeJobCanceledRequest), sessionToken, x => new NodeJobStateResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Claims the next job this machine may run (<c>node/jobs/claim</c>). Status 204 means there is none.
        /// </summary>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobClaimResult>> ClaimJobAsync(string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.JobClaim, "{}", sessionToken, x => new NodeJobClaimResult(x), timeout ?? Timing.JobRequest, JobAnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Delivers the result of a job (<c>node/jobs/{id}/complete</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobCompleteRequest">The claim and the result.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobStateResult>> CompleteJobAsync(Guid jobId, NodeJobCompleteRequest? nodeJobCompleteRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobComplete, jobId, Body(nodeJobCompleteRequest), sessionToken, x => new NodeJobStateResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Confirms the pending node key (<c>node/key/rotate/confirm</c>), with a session opened by that key.
        /// </summary>
        /// <param name="sessionToken">The token of the session of the pending key.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeIdResult>> ConfirmKeyRotationAsync(string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.KeyRotationConfirm, "{}", sessionToken, x => new NodeIdResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Lists the events about this machine after a serial, oldest first (<c>GET node/events?after=&amp;take=</c>).
        /// </summary>
        /// <param name="after">The serial after which events are listed, or null for all.</param>
        /// <param name="take">How many events at most; the server never answers more than <see cref="DiGi.Node.Constants.Limit.MaxTake"/>.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeEventsResult>> EventsAsync(long? after, int take, string? sessionToken, CancellationToken cancellationToken = default)
        {
            string route = after is long serial
                ? string.Format(CultureInfo.InvariantCulture, "{0}?after={1}&take={2}", RouteName.Events, serial, take)
                : string.Format(CultureInfo.InvariantCulture, "{0}?take={1}", RouteName.Events, take);

            // A full page of events is much longer than any other short answer.
            return SendAsync(route, null, sessionToken, x => new NodeEventsResult(x), timeout ?? Timing.Request, JobAnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Reports that a job failed (<c>node/jobs/{id}/fail</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobFailRequest">The claim and the error.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobStateResult>> FailJobAsync(Guid jobId, NodeJobFailRequest? nodeJobFailRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobFail, jobId, Body(nodeJobFailRequest), sessionToken, x => new NodeJobStateResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Reports the state of the machine (<c>node/heartbeat?wait=</c>). The server may hold the answer up to the asked seconds, so the time limit of the request is that much longer.
        /// </summary>
        /// <param name="nodeHeartbeatRequest">What the machine reports.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="waitSeconds">The longest time the server may hold the answer, in seconds; 0 asks for an answer at once.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeHeartbeatResult>> HeartbeatAsync(NodeHeartbeatRequest? nodeHeartbeatRequest, string? sessionToken, int waitSeconds = 0, CancellationToken cancellationToken = default)
        {
            int wait = Math.Max(0, waitSeconds);
            string route = string.Format(CultureInfo.InvariantCulture, "{0}?wait={1}", RouteName.Heartbeat, wait);

            return SendAsync(route, Body(nodeHeartbeatRequest), sessionToken, x => new NodeHeartbeatResult(x), (timeout ?? Timing.Request) + TimeSpan.FromSeconds(wait), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Polls for the result of a pairing (<c>node/pairings/token</c>).
        /// </summary>
        /// <param name="nodePairingTokenRequest">The device code and its signature.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeIdResult>> PairingTokenAsync(NodePairingTokenRequest? nodePairingTokenRequest, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.PairingToken, Body(nodePairingTokenRequest), null, x => new NodeIdResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Reports the progress of a job and renews its lease (<c>node/jobs/{id}/progress</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobProgressRequest">What the job says.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobProgressResult>> ProgressJobAsync(Guid jobId, NodeJobProgressRequest? nodeJobProgressRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobProgress, jobId, Body(nodeJobProgressRequest), sessionToken, x => new NodeJobProgressResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Takes an interrupted job back (<c>node/jobs/{id}/resume</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobResumeRequest">The claim and whether the worker lives.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobResumeResult>> ResumeJobAsync(Guid jobId, NodeJobResumeRequest? nodeJobResumeRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobResume, jobId, Body(nodeJobResumeRequest), sessionToken, x => new NodeJobResumeResult(x), JobAnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Registers a new node key as pending (<c>node/key/rotate</c>), with a session of the current key.
        /// </summary>
        /// <param name="nodeKeyRotateRequest">The new key and the signatures of both keys.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeIdResult>> RotateKeyAsync(NodeKeyRotateRequest? nodeKeyRotateRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.KeyRotation, Body(nodeKeyRotateRequest), sessionToken, x => new NodeIdResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Removes this machine from the account; it needs no session, only a challenge signed by the node key (04 §2.6).
        /// </summary>
        /// <param name="nodeSelfRemoveRequest">The machine, the challenge and its signature.</param>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>The answer of the server.</returns>
        public Task<NodeWebAPIResult<NodeIdResult>> SelfRemoveAsync(NodeSelfRemoveRequest? nodeSelfRemoveRequest, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.SelfRemove, Body(nodeSelfRemoveRequest), null, x => new NodeIdResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Opens a session with a signed challenge (<c>node/session</c>).
        /// </summary>
        /// <param name="nodeSessionRequest">The machine, the challenge and the signature.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeSessionResult>> SessionAsync(NodeSessionRequest? nodeSessionRequest, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.Session, Body(nodeSessionRequest), null, x => new NodeSessionResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Asks for a challenge to sign (<c>node/session/challenge</c>).
        /// </summary>
        /// <param name="nodeSessionChallengeRequest">The machine that asks.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeSessionChallengeResult>> SessionChallengeAsync(NodeSessionChallengeRequest? nodeSessionChallengeRequest, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.SessionChallenge, Body(nodeSessionChallengeRequest), null, x => new NodeSessionChallengeResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Says that the worker of a job starts (<c>node/jobs/{id}/start</c>).
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobRequest">The claim.</param>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodeJobStateResult>> StartJobAsync(Guid jobId, NodeJobRequest? nodeJobRequest, string? sessionToken, CancellationToken cancellationToken = default)
        {
            return SendJobAsync(RouteName.JobStart, jobId, Body(nodeJobRequest), sessionToken, x => new NodeJobStateResult(x), AnswerBytes, cancellationToken);
        }

        /// <summary>
        /// Starts a pairing (<c>node/pairings</c>).
        /// </summary>
        /// <param name="nodePairingRequest">The machine and its public key.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The answer.</returns>
        public Task<NodeWebAPIResult<NodePairingResult>> StartPairingAsync(NodePairingRequest? nodePairingRequest, CancellationToken cancellationToken = default)
        {
            return SendAsync(RouteName.Pairing, Body(nodePairingRequest), null, x => new NodePairingResult(x), timeout ?? Timing.Request, AnswerBytes, cancellationToken);
        }

        private static string Body(ISerializableObject? serializableObject)
        {
            return Core.Convert.ToSystem_String(serializableObject) ?? "{}";
        }

        private static async Task<string?> ReadAsync(HttpContent httpContent, int answerBytes, CancellationToken cancellationToken)
        {
            using Stream stream = await httpContent.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

            using MemoryStream memoryStream = new();

            byte[] bytes = new byte[16 * 1024];
            while (true)
            {
                int count = await stream.ReadAsync(bytes, cancellationToken).ConfigureAwait(false);
                if (count == 0)
                {
                    return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
                }

                await memoryStream.WriteAsync(bytes.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                if (memoryStream.Length > answerBytes)
                {
                    return null;
                }
            }
        }

        private static TimeSpan? RetryAfter(HttpResponseMessage httpResponseMessage)
        {
            RetryConditionHeaderValue? retryConditionHeaderValue = httpResponseMessage.Headers.RetryAfter;

            TimeSpan? result = retryConditionHeaderValue?.Delta;
            if (result is null && retryConditionHeaderValue?.Date is DateTimeOffset date)
            {
                result = date - (httpResponseMessage.Headers.Date ?? DateTimeOffset.UtcNow);
            }

            return result < TimeSpan.Zero ? TimeSpan.Zero : result;
        }

        private static NodeWebAPIResult<T> Result<T>(int statusCode, string? text, TimeSpan? retryAfter, Func<JsonObject, T> func)
            where T : class
        {
            T? value = null;
            string? code = null;
            string? message = null;
            string? minimumVersion = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(text) && JsonNode.Parse(text) is JsonObject jsonObject)
                {
                    if (statusCode is >= 200 and <= 299)
                    {
                        value = func(jsonObject);
                    }
                    else if (statusCode == 426)
                    {
                        NodeUpdateRequiredResult nodeUpdateRequiredResult = new(jsonObject);
                        code = nodeUpdateRequiredResult.Code;
                        message = nodeUpdateRequiredResult.Message;
                        minimumVersion = nodeUpdateRequiredResult.MinimumVersion;
                    }
                    else
                    {
                        NodeErrorResult nodeErrorResult = new(jsonObject);
                        code = nodeErrorResult.Code;
                        message = nodeErrorResult.Message;
                    }
                }
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException or NotSupportedException or InvalidCastException)
            {
                // An answer that is not the server's, for example the page of a captive portal: no value.
                value = null;
            }

            return new NodeWebAPIResult<T>(statusCode, value, code, message, retryAfter, minimumVersion);
        }

        private Task<NodeWebAPIResult<T>> SendJobAsync<T>(string route, Guid jobId, string body, string? sessionToken, Func<JsonObject, T> func, int answerBytes, CancellationToken cancellationToken)
            where T : class
        {
            return SendAsync(string.Format(CultureInfo.InvariantCulture, route, jobId), body, sessionToken, func, timeout ?? Timing.JobRequest, answerBytes, cancellationToken);
        }

        // A request without a body is a GET.
        private async Task<NodeWebAPIResult<T>> SendAsync<T>(string route, string? body, string? sessionToken, Func<JsonObject, T> func, TimeSpan timeLimit, int answerBytes, CancellationToken cancellationToken)
            where T : class
        {
            cancellationToken.ThrowIfCancellationRequested();

            // The timeout of the client ends with the headers; this one covers the body too.
            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(timeLimit);

            try
            {
                using HttpRequestMessage httpRequestMessage = new(body is null ? HttpMethod.Get : HttpMethod.Post, new Uri(route, UriKind.Relative))
                {
                    Content = body is null ? null : new StringContent(body, Encoding.UTF8, "application/json")
                };

                if (!string.IsNullOrWhiteSpace(ApplicationVersion))
                {
                    httpRequestMessage.Headers.TryAddWithoutValidation(DiGi.Node.Constants.HeaderName.Version, ApplicationVersion);
                }

                if (!string.IsNullOrWhiteSpace(sessionToken))
                {
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", sessionToken);
                }

                using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationTokenSource.Token).ConfigureAwait(false);

                string? text = await ReadAsync(httpResponseMessage.Content, answerBytes, cancellationTokenSource.Token).ConfigureAwait(false);

                return Result((int)httpResponseMessage.StatusCode, text, RetryAfter(httpResponseMessage), func);
            }
            catch (Exception exception)
            {
                cancellationToken.ThrowIfCancellationRequested();

                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Debug, "{Type}: {Route} got no answer ({Error})", nameof(NodeWebAPIClient), route, exception.GetType().Name);

                return new NodeWebAPIResult<T>(0, null, null, string.Format(CultureInfo.InvariantCulture, "No answer ({0}).", exception.GetType().Name), null);
            }
        }
    }
}
