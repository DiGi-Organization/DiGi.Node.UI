using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The session of a paired machine (04 §2.5) and the two-phase rotation of its key (04 §2.1 rule 6). The token is held in memory only; identity.json names the keys.
    /// <para>Thread-safe: one request sequence runs at a time, and callers that wait for it get its outcome. A key is deleted only once the server has accepted the one that stays, so a lost answer or a power cut at any point leaves a key the server accepts.</para>
    /// </summary>
    public sealed class NodeSession : IDisposable
    {
        private readonly string identityPath;

        private readonly Lock @lock = new();

        private readonly INodeKeyStore nodeKeyStore;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);

        private readonly TimeProvider? timeProvider;

        private bool answered;

        private DateTimeOffset confirmedAt;

        private string? confirmedKeyName;

        private int failures;

        private bool isKeyUnavailable;

        private string? minimumVersion;

        private DateTimeOffset? nextAttemptAt;

        private Guid? nodeId;

        private int refusals;

        private NodeSessionState state = NodeSessionState.Offline;

        private string? token;

        private DateTimeOffset tokenExpiresAt;

        private DateTimeOffset tokenIssuedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSession"/> class.
        /// </summary>
        /// <param name="nodeKeyStore">The place of the node keys.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        /// <param name="identityPath">The path of identity.json.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeSession(INodeKeyStore nodeKeyStore, NodeWebAPIClient nodeWebAPIClient, string identityPath, TimeProvider? timeProvider = null)
        {
            this.nodeKeyStore = nodeKeyStore;
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.identityPath = identityPath;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Occurs when <see cref="State"/> changes, after the first answer and after the first one of another machine. It is raised on the thread that did the request.
        /// </summary>
        public event EventHandler? StateChanged;

        /// <summary>
        /// Gets a value indicating whether the last refusal came from Windows: it could not open the key of this machine.
        /// </summary>
        public bool IsKeyUnavailable
        {
            get
            {
                lock (@lock)
                {
                    return isKeyUnavailable;
                }
            }
        }

        /// <summary>
        /// Gets or sets whether this machine holds a job. While it does, a failed request is tried again within a minute, so the job does not wait out the long idle backoff, and a removal is confirmed within about 3 seconds.
        /// </summary>
        public bool IsJobHeld { get; set; }

        /// <summary>
        /// Gets a value indicating whether the key of this machine is due for rotation: a rotation is not finished, the key is 29 days old or its age is unknown.
        /// </summary>
        public bool IsKeyRotationDue => Create.NodeIdentity(identityPath) is NodeIdentity nodeIdentity && IsPaired(nodeIdentity) && IsDue(nodeIdentity);

        /// <summary>
        /// Gets the lowest version of the tray the server accepts, when <see cref="State"/> is <see cref="NodeSessionState.UpdateRequired"/>.
        /// </summary>
        public string? MinimumVersion
        {
            get
            {
                lock (@lock)
                {
                    return minimumVersion;
                }
            }
        }

        /// <summary>
        /// Gets the time before which no new session is asked for after a failure, or null when the next call may ask at once.
        /// </summary>
        public DateTimeOffset? NextAttemptAt
        {
            get
            {
                lock (@lock)
                {
                    return nextAttemptAt;
                }
            }
        }

        /// <summary>
        /// Gets the state of the connection. Before the first answer it is <see cref="NodeSessionState.Offline"/>.
        /// </summary>
        public NodeSessionState State
        {
            get
            {
                lock (@lock)
                {
                    return state;
                }
            }
        }

        /// <summary>
        /// Releases the lock of the requests.
        /// </summary>
        public void Dispose()
        {
            semaphoreSlim.Dispose();
        }

        /// <summary>
        /// Gets the session token of this machine. A new session is opened 12 minutes after the last one, or at once after <see cref="Invalidate()"/>; while the server cannot be reached, the old token is answered as long as it is valid.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>The token, or null when the machine has no usable session.</returns>
        public async Task<string?> GetTokenAsync(CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);

            (NodeSessionState State, bool Answered, Guid? NodeId) before = (State, answered, nodeId);
            try
            {
                NodeIdentity? nodeIdentity = Identity();
                if (nodeIdentity is null)
                {
                    return null;
                }

                lock (@lock)
                {
                    if (token is not null && IsFresh(Timing.SessionRenewal))
                    {
                        return token;
                    }

                    if (IsWaiting())
                    {
                        return ValidToken();
                    }
                }

                await RenewAsync(nodeIdentity, cancellationToken).ConfigureAwait(false);

                lock (@lock)
                {
                    return ValidToken();
                }
            }
            finally
            {
                semaphoreSlim.Release();
                Notify(before);
            }
        }

        /// <summary>
        /// Drops the token, because a request with it was answered 401. The next call of <see cref="GetTokenAsync"/> opens a new session at once, unless the machine is refused.
        /// </summary>
        public void Invalidate()
        {
            lock (@lock)
            {
                token = null;
                if (state != NodeSessionState.Refused)
                {
                    nextAttemptAt = null;
                }
            }
        }

        /// <summary>
        /// Drops the token only when it is the one that was refused, so that a newer token survives the late 401 of an older request.
        /// </summary>
        /// <param name="sessionToken">The token the refused request carried.</param>
        public void Invalidate(string? sessionToken)
        {
            lock (@lock)
            {
                if (sessionToken is not null && string.Equals(token, sessionToken, StringComparison.Ordinal))
                {
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Rotates the node key when it is due (04 §2.1 rule 6): the new key is named in identity.json, registered as pending with the signatures of both keys, confirmed with a session of its own, and only then is the old key deleted. An unfinished rotation is repeated with the same pending key.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>true when this call ended a rotation; false when none was due or it could not be finished now.</returns>
        public async Task<bool> RotateKeyAsync(CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);

            (NodeSessionState State, bool Answered, Guid? NodeId) before = (State, answered, nodeId);
            try
            {
                NodeIdentity? nodeIdentity = Identity();
                if (nodeIdentity is null || !IsDue(nodeIdentity))
                {
                    return false;
                }

                lock (@lock)
                {
                    if (state == NodeSessionState.Refused && IsWaiting())
                    {
                        return false;
                    }
                }

                return await RotateAsync(nodeIdentity, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                semaphoreSlim.Release();
                Notify(before);
            }
        }

        private static bool IsPaired(NodeIdentity nodeIdentity)
        {
            return nodeIdentity.NodeId is Guid guid && guid != Guid.Empty && !string.IsNullOrWhiteSpace(nodeIdentity.KeyName);
        }

        private static bool IsRefusal<T>(NodeWebAPIResult<T> nodeWebAPIResult)
            where T : class
        {
            return nodeWebAPIResult.StatusCode == 401 || nodeWebAPIResult.Code == DiGi.Node.Constants.NodeErrorCode.NodeOwnerDeleted;
        }

        private static NodeWebAPIResult<NodeSessionResult> Unusable<T>(NodeWebAPIResult<T> nodeWebAPIResult)
            where T : class
        {
            // A 2xx answer without the expected values is no answer of the server.
            int statusCode = nodeWebAPIResult.StatusCode is >= 200 and <= 299 ? 0 : nodeWebAPIResult.StatusCode;

            return new NodeWebAPIResult<NodeSessionResult>(statusCode, null, nodeWebAPIResult.Code, nodeWebAPIResult.Message, nodeWebAPIResult.RetryAfter, nodeWebAPIResult.MinimumVersion);
        }

        private void Accept(NodeWebAPIResult<NodeSessionResult> nodeWebAPIResult)
        {
            lock (@lock)
            {
                int expiresIn = nodeWebAPIResult.Value!.ExpiresIn;

                token = nodeWebAPIResult.Value.SessionToken;
                tokenIssuedAt = Now();
                tokenExpiresAt = tokenIssuedAt + (expiresIn > 0 ? TimeSpan.FromSeconds(expiresIn) : DiGi.Node.Constants.Duration.Session);
                refusals = 0;
                failures = 0;
                nextAttemptAt = null;
                isKeyUnavailable = false;
                minimumVersion = null;
                state = NodeSessionState.Connected;
                answered = true;
            }
        }

        private void Fail<T>(NodeWebAPIResult<T> nodeWebAPIResult)
            where T : class
        {
            lock (@lock)
            {
                answered = true;

                if (nodeWebAPIResult.StatusCode == 426)
                {
                    minimumVersion = nodeWebAPIResult.MinimumVersion;
                    state = NodeSessionState.UpdateRequired;
                    nextAttemptAt = Now() + Timing.LongestRetry;
                    return;
                }

                failures++;

                // Shortened by up to a fifth, so that machines that lost the server together do not come back together.
                TimeSpan delay = Query.RetryDelay(failures, IsJobHeld ? Timing.FirstHeldRetry : Timing.FirstRetry, IsJobHeld ? Timing.LongestHeldRetry : Timing.LongestRetry) * (1 - (0.2 * Random.Shared.NextDouble()));
                if (nodeWebAPIResult.RetryAfter is TimeSpan retryAfter && retryAfter > delay)
                {
                    delay = retryAfter < Timing.LongestRetryAfter ? retryAfter : Timing.LongestRetryAfter;
                }

                // A removed machine stays removed until the server accepts it again.
                if (state == NodeSessionState.Refused)
                {
                    delay = Timing.RefusedRetry;
                }
                else
                {
                    if (state != NodeSessionState.Offline)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server does not serve a session (status {Status}, code {Code})", nameof(NodeSession), nodeWebAPIResult.StatusCode, nodeWebAPIResult.Code ?? string.Empty);
                    }

                    state = NodeSessionState.Offline;
                }

                nextAttemptAt = Now() + delay;
            }
        }

        // The identity of a paired machine; anything else resets the session, and so does another machine.
        private NodeIdentity? Identity()
        {
            NodeIdentity? nodeIdentity = Create.NodeIdentity(identityPath);
            if (nodeIdentity is not null && !IsPaired(nodeIdentity))
            {
                nodeIdentity = null;
            }

            lock (@lock)
            {
                if (nodeIdentity?.NodeId != nodeId || nodeIdentity is null)
                {
                    nodeId = nodeIdentity?.NodeId;
                    token = null;
                    refusals = 0;
                    failures = 0;
                    nextAttemptAt = null;
                    isKeyUnavailable = false;
                    minimumVersion = null;
                    state = nodeIdentity is null ? NodeSessionState.NotPaired : NodeSessionState.Offline;
                }
            }

            return nodeIdentity;
        }

        private bool IsDue(NodeIdentity nodeIdentity)
        {
            if (nodeIdentity.PendingKeyName is not null || nodeIdentity.KeyCreatedAt is not DateTimeOffset keyCreatedAt)
            {
                return true;
            }

            // A creation time in the future came from a wrong clock and says nothing about the age.
            TimeSpan age = Now() - keyCreatedAt;

            return age >= Timing.KeyRotationDue || age < TimeSpan.FromDays(-1);
        }

        // Young enough, by the wall clock. A clock set back makes the age negative, which says nothing: the token is not fresh.
        private bool IsFresh(TimeSpan lifetime)
        {
            TimeSpan age = Now() - tokenIssuedAt;

            return age >= TimeSpan.Zero && age < lifetime;
        }

        // A wait longer than any this class sets comes from a clock that was set back, and is over.
        private bool IsWaiting()
        {
            return nextAttemptAt is DateTimeOffset dateTimeOffset && dateTimeOffset - Now() is TimeSpan remaining && remaining > Timing.TimerTolerance && remaining <= Timing.LongestRetryAfter;
        }

        private void Notify((NodeSessionState State, bool Answered, Guid? NodeId) before)
        {
            // Another machine counts as a change too: the window starts over with it.
            if (before != (State, answered, nodeId))
            {
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private DateTimeOffset Now()
        {
            return (timeProvider ?? TimeProvider.System).GetUtcNow();
        }

        // A new challenge and a session signed by the key over it.
        private async Task<NodeWebAPIResult<NodeSessionResult>> OpenAsync(Guid guid, INodeKey nodeKey, CancellationToken cancellationToken)
        {
            NodeWebAPIResult<NodeSessionChallengeResult> nodeWebAPIResult_Challenge = await nodeWebAPIClient.SessionChallengeAsync(new NodeSessionChallengeRequest(guid), cancellationToken).ConfigureAwait(false);
            if (!nodeWebAPIResult_Challenge.IsSuccess || string.IsNullOrWhiteSpace(nodeWebAPIResult_Challenge.Value!.Challenge))
            {
                return Unusable(nodeWebAPIResult_Challenge);
            }

            string challenge = nodeWebAPIResult_Challenge.Value.Challenge;

            byte[]? signature = nodeKey.Sign(DiGi.Node.Query.SessionSignatureBytes(guid, challenge));
            if (signature is null)
            {
                return new NodeWebAPIResult<NodeSessionResult>(0, null, null, "The key did not sign.", null);
            }

            NodeWebAPIResult<NodeSessionResult> result = await nodeWebAPIClient.SessionAsync(new NodeSessionRequest(guid, challenge, System.Convert.ToBase64String(signature)), cancellationToken).ConfigureAwait(false);

            return result.IsSuccess && !string.IsNullOrWhiteSpace(result.Value!.SessionToken) ? result : Unusable(result);
        }

        // The pending key has taken the place of the old one at the server: name it as the key, then delete the old one.
        private bool Promote(NodeIdentity nodeIdentity, INodeKey nodeKey, DateTimeOffset? keyCreatedAt)
        {
            if (!Write(nodeIdentity, new NodeIdentity(nodeIdentity.NodeId, nodeKey.Name, nodeKey.KeyKind, null, keyCreatedAt)))
            {
                return false;
            }

            if (nodeIdentity.KeyName != nodeKey.Name)
            {
                nodeKeyStore.Delete(nodeIdentity.KeyName);
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: the key of the machine was rotated", nameof(NodeSession));

            return true;
        }

        // Called when the current key is refused and a rotation is unfinished: the answer of its confirmation may be lost.
        // KeyName names the key that opened the session held now; Refused says that the pending key is refused too.
        private async Task<(string? KeyName, bool Refused)> RecoverAsync(NodeIdentity nodeIdentity, CancellationToken cancellationToken)
        {
            Guid guid = nodeIdentity.NodeId!.Value;

            using INodeKey? nodeKey_Pending = nodeKeyStore.Open(nodeIdentity.PendingKeyName);
            if (nodeKey_Pending is null)
            {
                return (null, true);
            }

            NodeWebAPIResult<NodeSessionResult> nodeWebAPIResult_Pending = await OpenAsync(guid, nodeKey_Pending, cancellationToken).ConfigureAwait(false);
            if (!nodeWebAPIResult_Pending.IsSuccess)
            {
                if (IsRefusal(nodeWebAPIResult_Pending))
                {
                    return (null, true);
                }

                Fail(nodeWebAPIResult_Pending);
                return (null, false);
            }

            // A session alone does not say whether the key is still pending; its confirmation does.
            NodeWebAPIResult<NodeIdResult> nodeWebAPIResult_Confirm = await nodeWebAPIClient.ConfirmKeyRotationAsync(nodeWebAPIResult_Pending.Value!.SessionToken, cancellationToken).ConfigureAwait(false);
            if (nodeWebAPIResult_Confirm.IsSuccess && nodeWebAPIResult_Confirm.Value!.NodeId == guid)
            {
                Promote(nodeIdentity, nodeKey_Pending, Now());
                Accept(nodeWebAPIResult_Pending);
                return (nodeKey_Pending.Name, false);
            }

            if (nodeWebAPIResult_Confirm.StatusCode != 401)
            {
                Fail(nodeWebAPIResult_Confirm);
                return (null, false);
            }

            // Not pending at the server: the key took over already. The current key is asked once more before it is deleted.
            using INodeKey? nodeKey = nodeKeyStore.Open(nodeIdentity.KeyName);
            if (nodeKey is not null)
            {
                NodeWebAPIResult<NodeSessionResult> nodeWebAPIResult = await OpenAsync(guid, nodeKey, cancellationToken).ConfigureAwait(false);
                if (nodeWebAPIResult.IsSuccess)
                {
                    Accept(nodeWebAPIResult);
                    return (nodeKey.Name, false);
                }

                if (!IsRefusal(nodeWebAPIResult))
                {
                    Fail(nodeWebAPIResult);
                    return (null, false);
                }
            }

            // Without the time of a confirmation sent by this process the age of the key is unknown, so it is rotated again.
            Promote(nodeIdentity, nodeKey_Pending, confirmedKeyName == nodeKey_Pending.Name ? confirmedAt : null);
            Accept(nodeWebAPIResult_Pending);
            return (nodeKey_Pending.Name, false);
        }

        private void Refuse(bool keyUnavailable)
        {
            lock (@lock)
            {
                answered = true;
                isKeyUnavailable = keyUnavailable;
                refusals = Math.Min(refusals + 1, Timing.RefusalsBeforeRefused);

                if (refusals < Timing.RefusalsBeforeRefused)
                {
                    // A challenge can expire and the server can restart: one refusal says little. The worker of a removed
                    // machine has to end within 5 seconds, so the next attempts follow quickly while a job is held.
                    bool isQuick = IsJobHeld && !keyUnavailable;
                    nextAttemptAt = Now() + Query.RetryDelay(refusals, isQuick ? Timing.FirstHeldRetry : Timing.FirstRetry, isQuick ? Timing.LongestHeldRetry : Timing.LongestRetry);
                    return;
                }

                if (state != NodeSessionState.Refused)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server refused this machine {Count} times in a row", nameof(NodeSession), refusals);
                }

                state = NodeSessionState.Refused;
                token = null;
                nextAttemptAt = Now() + Timing.RefusedRetry;
            }
        }

        // Asks for a new session with the current key, and with the pending one when the current key is refused.
        // Answers the name of the key that opened the session, or null when there is none.
        private async Task<string?> RenewAsync(NodeIdentity nodeIdentity, CancellationToken cancellationToken)
        {
            bool keyUnavailable;
            using (INodeKey? nodeKey = nodeKeyStore.Open(nodeIdentity.KeyName))
            {
                keyUnavailable = nodeKey is null;
                if (nodeKey is not null)
                {
                    NodeWebAPIResult<NodeSessionResult> nodeWebAPIResult = await OpenAsync(nodeIdentity.NodeId!.Value, nodeKey, cancellationToken).ConfigureAwait(false);
                    if (nodeWebAPIResult.IsSuccess)
                    {
                        Accept(nodeWebAPIResult);
                        return nodeKey.Name;
                    }

                    if (!IsRefusal(nodeWebAPIResult))
                    {
                        Fail(nodeWebAPIResult);
                        return null;
                    }
                }
            }

            if (nodeIdentity.PendingKeyName is not null)
            {
                (string? keyName, bool refused) = await RecoverAsync(nodeIdentity, cancellationToken).ConfigureAwait(false);
                if (!refused)
                {
                    return keyName;
                }
            }

            Refuse(keyUnavailable);
            return null;
        }

        private async Task<bool> RotateAsync(NodeIdentity nodeIdentity, CancellationToken cancellationToken)
        {
            Guid guid = nodeIdentity.NodeId!.Value;

            // A session opened now, not a remembered one, proves that the server accepts the key in hand.
            string? keyName_Accepted = await RenewAsync(nodeIdentity, cancellationToken).ConfigureAwait(false);
            if (keyName_Accepted is null)
            {
                return false;
            }

            if (keyName_Accepted != nodeIdentity.KeyName)
            {
                // The session was recovered with the pending key, which ends the rotation once identity.json names it.
                return Identity()?.KeyName == keyName_Accepted;
            }

            using INodeKey? nodeKey = nodeKeyStore.Open(nodeIdentity.KeyName);
            if (nodeKey is null)
            {
                return false;
            }

            INodeKey? nodeKey_Pending = nodeIdentity.PendingKeyName is null ? null : nodeKeyStore.Open(nodeIdentity.PendingKeyName);
            try
            {
                if (nodeKey_Pending is null)
                {
                    if (nodeIdentity.PendingKeyName is string keyName_Lost)
                    {
                        // Windows can no longer open it, and the server has just accepted the current key: it is dropped.
                        NodeIdentity nodeIdentity_Dropped = new(guid, nodeIdentity.KeyName, nodeIdentity.KeyKind, null, nodeIdentity.KeyCreatedAt);
                        if (!Write(nodeIdentity, nodeIdentity_Dropped))
                        {
                            return false;
                        }

                        nodeKeyStore.Delete(keyName_Lost);
                        nodeIdentity = nodeIdentity_Dropped;
                    }

                    string keyName = Query.NextNodeKeyName(nodeIdentity.KeyName, guid);

                    // A power cut can leave a key of this name that identity.json never named.
                    nodeKeyStore.Delete(keyName);

                    nodeKey_Pending = nodeKeyStore.Create(keyName);
                    if (nodeKey_Pending is null)
                    {
                        return false;
                    }

                    // Named on disk before the server learns the key.
                    NodeIdentity nodeIdentity_Pending = new(guid, nodeIdentity.KeyName, nodeIdentity.KeyKind, keyName, nodeIdentity.KeyCreatedAt);
                    if (!Write(nodeIdentity, nodeIdentity_Pending))
                    {
                        nodeKeyStore.Delete(keyName);
                        return false;
                    }

                    nodeIdentity = nodeIdentity_Pending;
                }

                NodeWebAPIResult<NodeSessionChallengeResult> nodeWebAPIResult_Challenge = await nodeWebAPIClient.SessionChallengeAsync(new NodeSessionChallengeRequest(guid), cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult_Challenge.IsSuccess || string.IsNullOrWhiteSpace(nodeWebAPIResult_Challenge.Value!.Challenge))
                {
                    return false;
                }

                string challenge = nodeWebAPIResult_Challenge.Value.Challenge;
                byte[]? bytes = DiGi.Node.Query.KeyRotationSignatureBytes(guid, challenge, nodeKey_Pending.PublicKey);
                byte[]? signature_Old = nodeKey.Sign(bytes);
                byte[]? signature_New = nodeKey_Pending.Sign(bytes);
                if (signature_Old is null || signature_New is null)
                {
                    return false;
                }

                string? token_Current;
                lock (@lock)
                {
                    token_Current = token;
                }

                NodeKeyRotateRequest nodeKeyRotateRequest = new(nodeKey_Pending.PublicKey, nodeKey_Pending.KeyKind, challenge, System.Convert.ToBase64String(signature_Old), System.Convert.ToBase64String(signature_New));

                NodeWebAPIResult<NodeIdResult> nodeWebAPIResult_Rotate = await nodeWebAPIClient.RotateKeyAsync(nodeKeyRotateRequest, token_Current, cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult_Rotate.IsSuccess || nodeWebAPIResult_Rotate.Value!.NodeId != guid)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the new key was not registered (status {Status}, code {Code})", nameof(NodeSession), nodeWebAPIResult_Rotate.StatusCode, nodeWebAPIResult_Rotate.Code ?? string.Empty);

                    if (nodeWebAPIResult_Rotate.StatusCode == 401)
                    {
                        Invalidate();
                    }

                    return false;
                }

                NodeWebAPIResult<NodeSessionResult> nodeWebAPIResult_Session = await OpenAsync(guid, nodeKey_Pending, cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult_Session.IsSuccess)
                {
                    return false;
                }

                confirmedKeyName = nodeKey_Pending.Name;
                confirmedAt = Now();

                // From here the server may have ended the old key and its sessions, whether or not the answer arrives.
                Invalidate();

                NodeWebAPIResult<NodeIdResult> nodeWebAPIResult_Confirm = await nodeWebAPIClient.ConfirmKeyRotationAsync(nodeWebAPIResult_Session.Value!.SessionToken, cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult_Confirm.IsSuccess || nodeWebAPIResult_Confirm.Value!.NodeId != guid)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the new key was not confirmed (status {Status}, code {Code})", nameof(NodeSession), nodeWebAPIResult_Confirm.StatusCode, nodeWebAPIResult_Confirm.Code ?? string.Empty);
                    return false;
                }

                bool result = Promote(nodeIdentity, nodeKey_Pending, confirmedAt);
                Accept(nodeWebAPIResult_Session);
                return result;
            }
            finally
            {
                nodeKey_Pending?.Dispose();
            }
        }

        private string? ValidToken()
        {
            return token is not null && IsFresh(tokenExpiresAt - tokenIssuedAt) ? token : null;
        }

        // Writes the identity only while the file still says what the change was made from, so that a new pairing is never overwritten.
        private bool Write(NodeIdentity nodeIdentity_Old, NodeIdentity nodeIdentity)
        {
            NodeIdentity? nodeIdentity_File = Create.NodeIdentity(identityPath);
            if (nodeIdentity_File?.NodeId != nodeIdentity_Old.NodeId || nodeIdentity_File?.KeyName != nodeIdentity_Old.KeyName)
            {
                return false;
            }

            bool result = nodeIdentity.Write(identityPath);
            if (!result)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the identity file could not be written", nameof(NodeSession));
            }

            return result;
        }
    }
}
