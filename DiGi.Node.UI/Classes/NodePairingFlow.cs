using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The pairing of this machine with a DiGi account (04 §2): it creates the node key, names it in identity.json, asks for a code and polls until the user approved it. A pairing that fails or is cancelled deletes the key it created and restores the earlier identity.
    /// </summary>
    public class NodePairingFlow
    {
        private readonly Func<TimeSpan, CancellationToken, Task>? delayAsync;

        private readonly string identityPath;

        private readonly INodeKeyStore nodeKeyStore;

        private readonly INodeMachine? nodeMachine;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        private readonly TimeProvider? timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingFlow"/> class.
        /// </summary>
        /// <param name="nodeKeyStore">The place of the node keys.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        /// <param name="identityPath">The path of identity.json.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">How to wait between two polls, or null to wait on the clock.</param>
        /// <param name="nodeMachine">The computer, whose specification is sent as its hardware, or null to send none.</param>
        public NodePairingFlow(INodeKeyStore nodeKeyStore, NodeWebAPIClient nodeWebAPIClient, string identityPath, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null, INodeMachine? nodeMachine = null)
        {
            this.nodeKeyStore = nodeKeyStore;
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.identityPath = identityPath;
            this.timeProvider = timeProvider;
            this.delayAsync = delayAsync;
            this.nodeMachine = nodeMachine;
        }

        /// <summary>
        /// Pairs this machine. On success identity.json names the machine and its key, and the keys of an earlier pairing are deleted.
        /// </summary>
        /// <param name="machineName">The name the machine is shown under.</param>
        /// <param name="started">Called once with the codes to show to the user.</param>
        /// <param name="cancellationToken">The token that cancels the pairing; a requested cancellation is thrown after the clean-up.</param>
        /// <returns>How the pairing ended.</returns>
        public async Task<NodePairingFlowResult> PairAsync(string? machineName, Action<NodePairingResult>? started = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // The file as it is, so that even a damaged one comes back unchanged.
            string? text_Previous;
            try
            {
                text_Previous = File.Exists(identityPath) ? File.ReadAllText(identityPath) : null;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return Failed("The identity file of this machine could not be read.");
            }

            NodeIdentity? nodeIdentity_Previous = Create.NodeIdentity(identityPath);

            // The key of a pairing that never finished is of no use anymore.
            if (nodeIdentity_Previous?.PairingKeyName is string keyName_Unfinished)
            {
                nodeKeyStore.Delete(keyName_Unfinished);
            }

            string keyName = string.Format(CultureInfo.InvariantCulture, "{0}{1:D}-1", KeyName.Prefix, Guid.NewGuid());

            INodeKey? nodeKey = nodeKeyStore.Create(keyName);
            if (nodeKey is null)
            {
                return Failed("Windows could not create a key for this machine.");
            }

            bool paired = false;
            try
            {
                DateTimeOffset keyCreatedAt = Now();

                // Named on disk before the server learns the key (04 §2, 08 §5). A machine that was paired keeps its identity
                // until the approval: a refusal can prove wrong (D134), and a power cut must not lose the key.
                NodeIdentity nodeIdentity_Pairing = nodeIdentity_Previous is { NodeId: not null, KeyName.Length: > 0 }
                    ? new(nodeIdentity_Previous.NodeId, nodeIdentity_Previous.KeyName, nodeIdentity_Previous.KeyKind, nodeIdentity_Previous.PendingKeyName, nodeIdentity_Previous.KeyCreatedAt, keyName)
                    : new(null, keyName, nodeKey.KeyKind, null, keyCreatedAt);

                if (!nodeIdentity_Pairing.Write(identityPath))
                {
                    return Failed("The identity file of this machine could not be written.");
                }

                NodePairingRequest nodePairingRequest = new(machineName, RuntimeInformation.OSDescription, nodeWebAPIClient.ApplicationVersion, nodeMachine?.Specification(), nodeKey.PublicKey, nodeKey.KeyKind);

                NodeWebAPIResult<NodePairingResult> nodeWebAPIResult = await nodeWebAPIClient.StartPairingAsync(nodePairingRequest, cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult.IsSuccess || nodeWebAPIResult.Value is not NodePairingResult nodePairingResult || string.IsNullOrWhiteSpace(nodePairingResult.DeviceCode) || string.IsNullOrWhiteSpace(nodePairingResult.UserCode))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the pairing did not start (status {Status}, code {Code})", nameof(NodePairingFlow), nodeWebAPIResult.StatusCode, nodeWebAPIResult.Code ?? string.Empty);
                    return Failed(Message(nodeWebAPIResult.StatusCode, nodeWebAPIResult.Message));
                }

                started?.Invoke(nodePairingResult);

                TimeSpan interval = nodePairingResult.Interval > 0 ? TimeSpan.FromSeconds(nodePairingResult.Interval) : DiGi.Node.Constants.Duration.PairingPoll;
                TimeSpan wait = interval;
                DateTimeOffset expiresAt = Now() + (nodePairingResult.ExpiresIn > 0 ? TimeSpan.FromSeconds(nodePairingResult.ExpiresIn) : DiGi.Node.Constants.Duration.PairingCode);

                // The server never expires an approved pairing with the code (04 §2.1 rule 4): an answer lost around the end of the code is asked for again.
                DateTimeOffset giveUpAt = expiresAt + DiGi.Node.Constants.Duration.PairingRepeat;

                bool isExtended = false;

                while (true)
                {
                    DateTimeOffset now = Now();
                    TimeSpan remaining = (now < expiresAt ? expiresAt : giveUpAt) - now;
                    if (remaining <= TimeSpan.Zero)
                    {
                        return Expired();
                    }

                    // One poll falls on the end of the code, so that an approval just before it is still collected.
                    await DelayAsync(wait < remaining ? wait : remaining, cancellationToken).ConfigureAwait(false);
                    cancellationToken.ThrowIfCancellationRequested();

                    byte[]? signature = nodeKey.Sign(DiGi.Node.Query.PairingSignatureBytes(nodePairingResult.DeviceCode));
                    if (signature is null)
                    {
                        return Failed("Windows did not sign with the key of this machine.");
                    }

                    NodeWebAPIResult<NodeIdResult> nodeWebAPIResult_Token = await nodeWebAPIClient.PairingTokenAsync(new NodePairingTokenRequest(nodePairingResult.DeviceCode, System.Convert.ToBase64String(signature)), cancellationToken).ConfigureAwait(false);

                    if (nodeWebAPIResult_Token.IsSuccess && nodeWebAPIResult_Token.Value is NodeIdResult nodeIdResult && nodeIdResult.NodeId != Guid.Empty)
                    {
                        if (!new NodeIdentity(nodeIdResult.NodeId, keyName, nodeKey.KeyKind, null, keyCreatedAt).Write(identityPath))
                        {
                            return Failed("The identity file of this machine could not be written.");
                        }

                        paired = true;
                        DeleteKeys(nodeIdentity_Previous, keyName);

                        if (nodeIdentity_Previous?.NodeId != nodeIdResult.NodeId)
                        {
                            Modify.DiscardJobData(Path.GetDirectoryName(identityPath));
                        }

                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: the machine was paired as {NodeId}", nameof(NodePairingFlow), nodeIdResult.NodeId);

                        return new NodePairingFlowResult(NodePairingStatus.Paired, nodeIdResult.NodeId, null);
                    }

                    if (nodeWebAPIResult_Token.Code == DiGi.Node.Constants.NodeErrorCode.AuthorizationPending)
                    {
                        if (Now() >= expiresAt)
                        {
                            return Expired();
                        }

                        wait = interval;
                    }
                    else if (nodeWebAPIResult_Token.Code == DiGi.Node.Constants.NodeErrorCode.SlowDown)
                    {
                        // RFC 8628 §3.5: five seconds more for this and every later poll.
                        interval += TimeSpan.FromSeconds(5);
                        wait = interval;
                    }
                    else if (nodeWebAPIResult_Token.Code == DiGi.Node.Constants.NodeErrorCode.ExpiredToken)
                    {
                        return Expired();
                    }
                    else if (nodeWebAPIResult_Token.IsNetworkFailure || nodeWebAPIResult_Token.StatusCode == 429 || nodeWebAPIResult_Token.StatusCode >= 500 || nodeWebAPIResult_Token.StatusCode is >= 200 and <= 299)
                    {
                        // Woken from sleep after the end, with the network not up yet: an approval given meanwhile is still collected.
                        if (!isExtended && Now() >= expiresAt)
                        {
                            DateTimeOffset retryUntil = Now() + DiGi.Node.Constants.Duration.PairingRepeat;
                            giveUpAt = retryUntil > giveUpAt ? retryUntil : giveUpAt;
                            isExtended = true;
                        }

                        wait = wait + wait < Timing.LongestPairingRetry ? wait + wait : Timing.LongestPairingRetry;
                        wait = wait < interval ? interval : wait;

                        if (nodeWebAPIResult_Token.RetryAfter is TimeSpan retryAfter && retryAfter > wait)
                        {
                            wait = retryAfter;
                        }
                    }
                    else
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the pairing was refused (status {Status}, code {Code})", nameof(NodePairingFlow), nodeWebAPIResult_Token.StatusCode, nodeWebAPIResult_Token.Code ?? string.Empty);
                        return Failed(Message(nodeWebAPIResult_Token.StatusCode, nodeWebAPIResult_Token.Message));
                    }
                }
            }
            finally
            {
                nodeKey.Dispose();

                if (!paired)
                {
                    Restore(text_Previous);
                    nodeKeyStore.Delete(keyName);
                }
            }
        }

        private static NodePairingFlowResult Expired()
        {
            return new NodePairingFlowResult(NodePairingStatus.Expired, null, "The code was not approved in time. Start again to get a new one.");
        }

        private static NodePairingFlowResult Failed(string message)
        {
            return new NodePairingFlowResult(NodePairingStatus.Failed, null, message);
        }

        private static string Message(int statusCode, string? message)
        {
            return statusCode switch
            {
                0 => "Cannot reach DiGi. Check the network and try again.",
                426 => "DiGi Node must be updated before it can connect.",
                _ => string.IsNullOrWhiteSpace(message) ? string.Format(CultureInfo.InvariantCulture, "DiGi did not accept the request (status {0}). Try again later.", statusCode) : message
            };
        }

        private Task DelayAsync(TimeSpan delay, CancellationToken cancellationToken)
        {
            return delayAsync is not null ? delayAsync(delay, cancellationToken) : Task.Delay(delay, timeProvider ?? TimeProvider.System, cancellationToken);
        }

        private void DeleteKeys(NodeIdentity? nodeIdentity, string keyName)
        {
            foreach (string? keyName_Previous in new[] { nodeIdentity?.KeyName, nodeIdentity?.PendingKeyName })
            {
                if (!string.IsNullOrWhiteSpace(keyName_Previous) && keyName_Previous != keyName)
                {
                    nodeKeyStore.Delete(keyName_Previous);
                }
            }
        }

        private DateTimeOffset Now()
        {
            return (timeProvider ?? TimeProvider.System).GetUtcNow();
        }

        private void Restore(string? text)
        {
            bool restored = false;
            if (text is not null)
            {
                restored = Modify.WriteAllTextAtomically(identityPath, text);
            }
            else
            {
                try
                {
                    File.Delete(identityPath);
                    restored = true;
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                }
            }

            if (!restored)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the earlier identity file could not be restored", nameof(NodePairingFlow));
            }
        }
    }
}
