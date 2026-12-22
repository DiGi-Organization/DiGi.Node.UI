using DiGi.Node.Classes;
using DiGi.Node.UI.Interfaces;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// "Remove this machine" (08 §5): tells the server, then deletes the node keys, the identity and what is held for jobs. The server is told on a best effort, as at uninstall (09 §7).
    /// </summary>
    public class NodeRemovalFlow
    {
        private readonly string identityPath;

        private readonly INodeKeyStore nodeKeyStore;

        private readonly NodeWebAPIClient nodeWebAPIClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRemovalFlow"/> class.
        /// </summary>
        /// <param name="nodeKeyStore">Where the node keys are kept.</param>
        /// <param name="nodeWebAPIClient">The client of the server.</param>
        /// <param name="identityPath">The path of identity.json; the job data lies next to it.</param>
        public NodeRemovalFlow(INodeKeyStore nodeKeyStore, NodeWebAPIClient nodeWebAPIClient, string identityPath)
        {
            this.nodeKeyStore = nodeKeyStore;
            this.nodeWebAPIClient = nodeWebAPIClient;
            this.identityPath = identityPath;
        }

        /// <summary>
        /// Gets the longest time the server is tried in all, or null when each request has only its own limit.
        /// </summary>
        public TimeSpan? TellLimit { get; init; }

        /// <summary>
        /// Removes this machine. Nothing else may use the identity while it runs.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request; only a requested cancellation is thrown.</param>
        /// <returns>True when the server knows that the machine is gone, false when it could not be told, null when nothing was removed because the identity file could not be read or deleted.</returns>
        public async Task<bool?> RemoveAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            NodeIdentity? nodeIdentity = Create.NodeIdentity(identityPath);
            if (nodeIdentity is null && File.Exists(identityPath) && Query.FileText(identityPath) is null)
            {
                return null;
            }

            bool told = false;
            using (CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                if (TellLimit is TimeSpan timeSpan)
                {
                    cancellationTokenSource.CancelAfter(timeSpan);
                }

                try
                {
                    told = await TellAsync(nodeIdentity, cancellationTokenSource.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server did not answer in time", nameof(NodeRemovalFlow));
                }
            }

            // The identity first: with it gone, a key left behind is only unused.
            try
            {
                File.Delete(identityPath);
            }
            catch (DirectoryNotFoundException)
            {
                // The tray never ran here: there is no data folder, and so nothing to delete.
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the identity file could not be deleted", nameof(NodeRemovalFlow));
                return null;
            }

            foreach (string? keyName in new[] { nodeIdentity?.KeyName, nodeIdentity?.PendingKeyName, nodeIdentity?.PairingKeyName })
            {
                if (!string.IsNullOrWhiteSpace(keyName))
                {
                    nodeKeyStore.Delete(keyName);
                }
            }

            Modify.DiscardJobData(Path.GetDirectoryName(identityPath));

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: the machine was removed from this computer (server told: {Told})", nameof(NodeRemovalFlow), told);

            return told;
        }

        private async Task<bool> TellAsync(NodeIdentity? nodeIdentity, CancellationToken cancellationToken)
        {
            if (nodeIdentity?.NodeId is not Guid nodeId)
            {
                return false;
            }

            // A rotation that was not confirmed leaves two keys, and the server may know either.
            foreach (string? keyName in new[] { nodeIdentity.KeyName, nodeIdentity.PendingKeyName })
            {
                if (string.IsNullOrWhiteSpace(keyName))
                {
                    continue;
                }

                using INodeKey? nodeKey = nodeKeyStore.Open(keyName);
                if (nodeKey is null)
                {
                    continue;
                }

                NodeWebAPIResult<NodeSessionChallengeResult> nodeWebAPIResult_Challenge = await nodeWebAPIClient.SessionChallengeAsync(new NodeSessionChallengeRequest(nodeId), cancellationToken).ConfigureAwait(false);
                if (!nodeWebAPIResult_Challenge.IsSuccess || nodeWebAPIResult_Challenge.Value?.Challenge is not string challenge)
                {
                    return false;
                }

                byte[]? signature = nodeKey.Sign(DiGi.Node.Query.RemovalSignatureBytes(nodeId, challenge));
                if (signature is null)
                {
                    continue;
                }

                NodeWebAPIResult<NodeIdResult> nodeWebAPIResult = await nodeWebAPIClient.SelfRemoveAsync(new NodeSelfRemoveRequest(nodeId, challenge, System.Convert.ToBase64String(signature)), cancellationToken).ConfigureAwait(false);

                // 404: the server has no such machine anymore.
                if (nodeWebAPIResult.IsSuccess || nodeWebAPIResult.StatusCode == 404)
                {
                    return true;
                }

                if (nodeWebAPIResult.StatusCode != 401)
                {
                    return false;
                }
            }

            return false;
        }
    }
}
