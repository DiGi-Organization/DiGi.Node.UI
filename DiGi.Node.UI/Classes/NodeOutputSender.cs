using DiGi.Node.Classes;
using DiGi.Node.Constants;
using DiGi.Node.Enums;
using DiGi.Node.UI.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Uploads the outputs of finished steps beside the loop of the tray, one task for each job, and keeps the claim of the job alive meanwhile, so that finished work is not given to another machine (16 §6.1). It changes no outbox entry: <see cref="NodeOutboxSender"/> asks how it stands and does that.
    /// </summary>
    public class NodeOutputSender : IDisposable
    {
        // How often the server may refuse the content of one output before the job fails.
        private const int Refusals = 3;

        // The requests with content that run at once; the other jobs only keep their claims.
        private const int Uploads = 2;

        // When the last upload began or came further.
        private long advancedAt;

        private readonly CancellationTokenSource cancellationTokenSource = new();

        private readonly Func<TimeSpan, CancellationToken, Task> delayAsync;

        private readonly Dictionary<Guid, (NodeOutputDelivery NodeOutputDelivery, long Timestamp)> deliveries = [];

        private readonly Lock @lock = new();

        private readonly NodeJobChannel nodeJobChannel;

        private readonly NodeOutboxStore nodeOutboxStore;

        private readonly SemaphoreSlim semaphoreSlim = new(Uploads);

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeOutputSender"/> class.
        /// </summary>
        /// <param name="nodeOutboxStore">The waiting transitions with their outputs.</param>
        /// <param name="nodeJobChannel">The requests to the server.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        /// <param name="delayAsync">The wait, or null for one on the clock.</param>
        public NodeOutputSender(NodeOutboxStore nodeOutboxStore, NodeJobChannel nodeJobChannel, TimeProvider? timeProvider = null, Func<TimeSpan, CancellationToken, Task>? delayAsync = null)
        {
            this.nodeOutboxStore = nodeOutboxStore;
            this.nodeJobChannel = nodeJobChannel;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            this.delayAsync = delayAsync ?? ((delay, cancellationToken) => Task.Delay(delay, this.timeProvider, cancellationToken));
        }

        /// <summary>
        /// Occurs when the uploads of a job have ended, well or not. It is raised on any thread.
        /// </summary>
        public event EventHandler? Changed;

        /// <summary>
        /// Gets whether outputs are on their way and came further lately. A server without space can let them wait for days, and nothing should keep the computer awake for that.
        /// </summary>
        public bool IsAdvancing
        {
            get
            {
                lock (@lock)
                {
                    return IsSending && timeProvider.GetElapsedTime(advancedAt) < UI.Constants.Timing.OutputStall;
                }
            }
        }

        /// <summary>
        /// Gets whether outputs are on their way.
        /// </summary>
        public bool IsSending
        {
            get
            {
                lock (@lock)
                {
                    return deliveries.Values.Any(x => x.NodeOutputDelivery.State == NodeOutputDeliveryState.Sending);
                }
            }
        }

        /// <summary>
        /// Says how the outputs of an entry stand, and starts their upload when nobody works on it.
        /// </summary>
        /// <param name="nodeOutboxEntry">The entry with outputs.</param>
        /// <returns>How they stand now.</returns>
        public NodeOutputDelivery Deliver(NodeOutboxEntry nodeOutboxEntry)
        {
            lock (@lock)
            {
                // What was delivered long ago is looked at again: the server keeps the files of an ended job only for a while.
                if (deliveries.TryGetValue(nodeOutboxEntry.JobId, out (NodeOutputDelivery NodeOutputDelivery, long Timestamp) delivery)
                    && (delivery.NodeOutputDelivery.State != NodeOutputDeliveryState.Delivered || timeProvider.GetElapsedTime(delivery.Timestamp) < UI.Constants.Timing.OutputRecheck))
                {
                    return delivery.NodeOutputDelivery;
                }

                NodeOutputDelivery result = new(NodeOutputDeliveryState.Sending);
                if (!cancellationTokenSource.IsCancellationRequested)
                {
                    advancedAt = timeProvider.GetTimestamp();
                    deliveries[nodeOutboxEntry.JobId] = (result, advancedAt);
                    CancellationToken cancellationToken = cancellationTokenSource.Token;
                    _ = Task.Run(() => RunAsync(nodeOutboxEntry, cancellationToken), CancellationToken.None);
                }

                return result;
            }
        }

        /// <summary>
        /// Ends the uploads. They go on where they were when the tray starts again.
        /// </summary>
        public void Dispose()
        {
            // The source and the semaphore are left to the garbage collector: a task that ends now still uses them.
            cancellationTokenSource.Cancel();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Forgets a job whose entry left the outbox or was replaced.
        /// </summary>
        /// <param name="jobId">The job.</param>
        public void Forget(Guid jobId)
        {
            lock (@lock)
            {
                deliveries.Remove(jobId);
            }
        }

        private async Task RunAsync(NodeOutboxEntry nodeOutboxEntry, CancellationToken cancellationToken)
        {
            NodeOutputDelivery? nodeOutputDelivery = null;
            try
            {
                using CancellationTokenSource cancellationTokenSource_Renew = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                Task? task_Renew = null;
                try
                {
                    nodeOutputDelivery = await SendAsync(nodeOutboxEntry, isHeld => task_Renew = isHeld == false ? null : KeepAsync(nodeOutboxEntry, cancellationTokenSource_Renew.Token), cancellationToken).ConfigureAwait(false);
                }
                finally
                {
                    await cancellationTokenSource_Renew.CancelAsync().ConfigureAwait(false);
                    if (task_Renew is not null)
                    {
                        await task_Renew.ConfigureAwait(false);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The next start goes on.
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the outputs of job {JobId} could not be sent", nameof(NodeOutputSender), nodeOutboxEntry.JobId);
                try
                {
                    await delayAsync(UI.Constants.Timing.LongestOutboxRetry, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
            }

            lock (@lock)
            {
                if (nodeOutputDelivery is null)
                {
                    deliveries.Remove(nodeOutboxEntry.JobId);
                }
                else
                {
                    deliveries[nodeOutboxEntry.JobId] = (nodeOutputDelivery, timeProvider.GetTimestamp());
                }
            }

            Changed?.Invoke(this, EventArgs.Empty);
        }

        private async Task<NodeOutputDelivery> SendAsync(NodeOutboxEntry nodeOutboxEntry, Action<bool?> action_Renewed, CancellationToken cancellationToken)
        {
            Guid jobId = nodeOutboxEntry.JobId;
            List<NodeOutboxOutput> nodeOutboxOutputs = nodeOutboxEntry.Outputs ?? [];
            string directory = nodeOutboxStore.OutputDirectory(jobId);
            string path = Path.Combine(directory, UI.Constants.FileName.Upload);
            (List<NodeOutboxTransfer> nodeOutboxTransfers, DateTimeOffset? committedAt) = Read(path, nodeOutboxOutputs.Count);
            bool wasCommitted = nodeOutboxTransfers.TrueForAll(x => x.IsCommitted);

            action_Renewed(await RenewAsync(nodeOutboxEntry, cancellationToken).ConfigureAwait(false));

            string? deliveryToken = null;
            long tokenAt = 0;
            TimeSpan tokenAge = TimeSpan.Zero;

            for (int rounds = 1; ; rounds++)
            {
                if (await uploadAsync().ConfigureAwait(false) is NodeOutputDelivery nodeOutputDelivery)
                {
                    return nodeOutputDelivery;
                }

                // The server deletes the files of an ended job after a day, also while others are still on their way. A time that lies ahead comes from a changed clock and says nothing.
                TimeSpan age = committedAt is DateTimeOffset committedAt_Value ? timeProvider.GetUtcNow() - committedAt_Value : TimeSpan.Zero;
                if (age >= TimeSpan.Zero && age <= UI.Constants.Timing.OutputAge)
                {
                    return new NodeOutputDelivery(NodeOutputDeliveryState.Delivered);
                }

                // A commit sent again changes nothing where the output is still there. Without this the job could end well with an output missing.
                bool isLost = false;
                for (int i = 0; i < nodeOutboxOutputs.Count; i++)
                {
                    NodeWebAPIResult<NodeArtifactResult>? result = await commitAsync(i).ConfigureAwait(false);
                    if (result is null)
                    {
                        return refused();
                    }

                    if (!result.IsSuccess)
                    {
                        isLost = true;
                        write(i, new NodeOutboxTransfer(Guid.Empty, 0, false));
                    }
                }

                if (!isLost)
                {
                    return new NodeOutputDelivery(NodeOutputDeliveryState.Delivered);
                }

                await BackOffAsync(rounds, null, cancellationToken).ConfigureAwait(false);
            }

            Task<NodeWebAPIResult<NodeArtifactResult>?> commitAsync(int index)
            {
                Guid uploadId = nodeOutboxTransfers[index].UploadId;
                return requestAsync((token, cancellationToken_Request) => nodeJobChannel.NodeWebAPIClient.CommitArtifactUploadAsync(jobId, uploadId, token, cancellationToken_Request), x => string.Equals(x.Sha256, nodeOutboxOutputs[index].Sha256, StringComparison.Ordinal));
            }

            // Uploads what the server does not have yet. Null when it has everything.
            async Task<NodeOutputDelivery?> uploadAsync()
            {
                for (int i = 0; i < nodeOutboxOutputs.Count; i++)
                {
                    NodeOutboxOutput nodeOutboxOutput = nodeOutboxOutputs[i];
                    int refusals = 0;
                    int losses = 0;
                    int refusals_Part = 0;
                    while (!nodeOutboxTransfers[i].IsCommitted)
                    {
                        NodeOutboxTransfer nodeOutboxTransfer = nodeOutboxTransfers[i];
                        Guid uploadId = nodeOutboxTransfer.UploadId;
                        int number = nodeOutboxTransfer.PartCount + 1;

                        int statusCode;
                        string? code;
                        string? message;
                        if (uploadId == Guid.Empty)
                        {
                            NodeArtifactUploadRequest nodeArtifactUploadRequest = new(nodeOutboxOutput.Kind, nodeOutboxOutput.Sha256, nodeOutboxOutput.MediaType, nodeOutboxOutput.FileName, nodeOutboxOutput.Name);
                            NodeWebAPIResult<NodeArtifactUploadResult>? result = await requestAsync((token, cancellationToken_Request) => nodeJobChannel.NodeWebAPIClient.StartArtifactUploadAsync(jobId, nodeArtifactUploadRequest, token, cancellationToken_Request), x => x.UploadId != Guid.Empty).ConfigureAwait(false);
                            if (result is null)
                            {
                                return refused();
                            }

                            if (result.IsSuccess)
                            {
                                write(i, new NodeOutboxTransfer(result.Value!.UploadId, 0, false));
                                continue;
                            }

                            (statusCode, code, message) = (result.StatusCode, result.Code, result.Message);
                        }
                        else if (number <= nodeOutboxOutput.PartCount)
                        {
                            string path_Part = Query.OutputPartPath(directory, i, number);
                            if (!File.Exists(path_Part))
                            {
                                return new NodeOutputDelivery(NodeOutputDeliveryState.Failed, NodeJobReason.Crash, "A part of an output is missing on this computer.");
                            }

                            NodeWebAPIResult<NodeTransfer>? result = await requestAsync((token, cancellationToken_Request) => UploadAsync(jobId, uploadId, number, path_Part, token, cancellationToken_Request), _ => true).ConfigureAwait(false);
                            if (result is null)
                            {
                                return refused();
                            }

                            // An upload that is committed already takes no part; the commit then gives its answer.
                            bool isCommitted = result.StatusCode == 409 && result.Code == NodeErrorCode.Conflict;
                            if (result.IsSuccess || isCommitted)
                            {
                                write(i, new NodeOutboxTransfer(uploadId, isCommitted ? nodeOutboxOutput.PartCount : number, false));
                                losses = result.IsSuccess ? 0 : losses;
                                refusals_Part = 0;
                                continue;
                            }

                            (statusCode, code, message) = (result.StatusCode, result.Code, result.Message);

                            // One part that arrived broken does not throw the others away.
                            if (statusCode is 400 or 413 && ++refusals_Part < Refusals)
                            {
                                await BackOffAsync(refusals_Part, null, cancellationToken).ConfigureAwait(false);
                                continue;
                            }

                            refusals_Part = 0;
                        }
                        else
                        {
                            NodeWebAPIResult<NodeArtifactResult>? result = await commitAsync(i).ConfigureAwait(false);
                            if (result is null)
                            {
                                return refused();
                            }

                            if (result.IsSuccess)
                            {
                                committedAt ??= timeProvider.GetUtcNow();
                                write(i, new NodeOutboxTransfer(uploadId, nodeOutboxOutput.PartCount, true));
                                continue;
                            }

                            (statusCode, code, message) = (result.StatusCode, result.Code, result.Message);
                        }

                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server refused output {Index} of job {JobId} (status {Status}, code {Code})", nameof(NodeOutputSender), i, jobId, statusCode, code ?? string.Empty);

                        if (code is NodeErrorCode.QuotaExceeded or NodeErrorCode.OutputLimitExceeded)
                        {
                            return new NodeOutputDelivery(NodeOutputDeliveryState.Failed, code == NodeErrorCode.QuotaExceeded ? NodeJobReason.QuotaExceeded : NodeJobReason.OutputLimitExceeded, message);
                        }

                        // An upload the server does not know was swept, which says nothing about the content.
                        bool isLost = statusCode is 404 or 410;
                        if (isLost)
                        {
                            losses++;
                        }
                        else if (++refusals >= Refusals)
                        {
                            return new NodeOutputDelivery(NodeOutputDeliveryState.Failed, statusCode == 413 ? NodeJobReason.OutputLimitExceeded : NodeJobReason.OutputMismatch, message);
                        }

                        // Only a refused content or a swept upload is gone on the server. Any other keeps its id and its parts are replaced: what a new one leaves behind would count towards the limit of the outputs.
                        bool isKept = !isLost && (statusCode == 409 || number <= nodeOutboxOutput.PartCount);
                        write(i, new NodeOutboxTransfer(isKept ? uploadId : Guid.Empty, 0, false));
                        await BackOffAsync(isLost ? losses : refusals, null, cancellationToken).ConfigureAwait(false);
                    }
                }

                return null;
            }

            // A crash after the end was accepted: the server gives no token anymore, but it answers the same end again.
            NodeOutputDelivery refused()
            {
                return new NodeOutputDelivery(wasCommitted ? NodeOutputDeliveryState.Delivered : NodeOutputDeliveryState.Refused);
            }

            void write(int index, NodeOutboxTransfer nodeOutboxTransfer)
            {
                nodeOutboxTransfers[index] = nodeOutboxTransfer;
                lock (@lock)
                {
                    advancedAt = timeProvider.GetTimestamp();
                }

                // Without the file a new start sends more again than it must.
                Modify.WriteAllTextAtomically(path, new NodeOutboxUpload(nodeOutboxTransfers, committedAt).ToJsonObject()?.ToJsonString());
            }

            // Asks until there is an answer that says something: a success, or a refusal of this request. Null when the server gives no token for the job anymore.
            async Task<NodeWebAPIResult<T>?> requestAsync<T>(Func<string, CancellationToken, Task<NodeWebAPIResult<T>>> func, Func<T, bool> func_IsAnswer)
                where T : class
            {
                int statusCode_Last = 0;
                for (int failures = 1; ; failures++)
                {
                    TimeSpan? retryAfter;
                    if (deliveryToken is null || timeProvider.GetElapsedTime(tokenAt) >= tokenAge)
                    {
                        deliveryToken = null;
                        long timestamp = timeProvider.GetTimestamp();
                        NodeWebAPIResult<NodeJobDeliveryResult> result_Token = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.DeliverJobAsync(jobId, new NodeJobRequest(nodeOutboxEntry.ClaimId), token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);
                        if (result_Token.StatusCode is 400 or 404 or 409)
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the server takes no outputs of job {JobId} anymore (status {Status})", nameof(NodeOutputSender), jobId, result_Token.StatusCode);
                            return null;
                        }

                        retryAfter = result_Token.RetryAfter;
                        statusCode_Last = result_Token.StatusCode;
                        if (result_Token.IsSuccess && !string.IsNullOrEmpty(result_Token.Value!.DeliveryToken))
                        {
                            deliveryToken = result_Token.Value.DeliveryToken;
                            tokenAt = timestamp;

                            // A minute earlier, and never at once, whatever the server says.
                            tokenAge = TimeSpan.FromSeconds(Math.Max(result_Token.Value.ExpiresIn - 60, 60));
                        }
                    }
                    else
                    {
                        retryAfter = null;
                    }

                    if (deliveryToken is not null)
                    {
                        NodeWebAPIResult<T> result;
                        await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
                        try
                        {
                            result = await func(deliveryToken, cancellationToken).ConfigureAwait(false);
                        }
                        finally
                        {
                            semaphoreSlim.Release();
                        }

                        // Any other 2xx, such as the page of a captive portal, is no answer.
                        if ((result.IsSuccess && func_IsAnswer(result.Value!)) || result.StatusCode is 400 or 404 or 409 or 410 or 413)
                        {
                            return result;
                        }

                        retryAfter = result.RetryAfter;
                        statusCode_Last = result.StatusCode;
                        if (result.StatusCode == 401)
                        {
                            deliveryToken = null;
                            if (failures == 1)
                            {
                                continue;
                            }
                        }
                    }

                    if (failures == 10)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the outputs of job {JobId} still wait, the server answered {Status} last", nameof(NodeOutputSender), jobId, statusCode_Last);
                    }

                    await BackOffAsync(failures, retryAfter, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        // Full jitter, so that machines that lost the server together do not come back together.
        private Task BackOffAsync(int failures, TimeSpan? retryAfter, CancellationToken cancellationToken)
        {
            TimeSpan delay = Query.RetryDelay(failures, UI.Constants.Timing.FirstOutboxRetry, UI.Constants.Timing.LongestOutboxRetry) * Random.Shared.NextDouble();
            if (retryAfter > delay)
            {
                delay = retryAfter.Value < UI.Constants.Timing.LongestRetryAfter ? retryAfter.Value : UI.Constants.Timing.LongestRetryAfter;
            }

            return delayAsync(delay, cancellationToken);
        }

        // Renews until the server refuses, or the outputs are there.
        private async Task KeepAsync(NodeOutboxEntry nodeOutboxEntry, CancellationToken cancellationToken)
        {
            try
            {
                do
                {
                    await delayAsync(UI.Constants.Timing.LeaseRenewal, cancellationToken).ConfigureAwait(false);
                }
                while (await RenewAsync(nodeOutboxEntry, cancellationToken).ConfigureAwait(false) != false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The outputs are delivered, or the tray ends.
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the claim of job {JobId} is not renewed anymore", nameof(NodeOutputSender), nodeOutboxEntry.JobId);
            }
        }

        // Whether this machine holds the job, or null when the server did not say. A job that was interrupted meanwhile is taken back with the same claim, as if its worker lived: its work is done.
        private async Task<bool?> RenewAsync(NodeOutboxEntry nodeOutboxEntry, CancellationToken cancellationToken)
        {
            Guid jobId = nodeOutboxEntry.JobId;
            Guid claimId = nodeOutboxEntry.ClaimId;

            // An old number renews and changes no progress.
            NodeJobProgressRequest nodeJobProgressRequest = new(claimId, 0, null, null, null, null, null, 0, null, null);
            NodeWebAPIResult<NodeJobProgressResult> result = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ProgressJobAsync(jobId, nodeJobProgressRequest, token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);
            if (result.StatusCode is not (404 or 409))
            {
                return result.IsSuccess ? true : null;
            }

            NodeWebAPIResult<NodeJobResumeResult> result_Resume = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.ResumeJobAsync(jobId, new NodeJobResumeRequest(claimId, true), token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);
            return result_Resume.StatusCode is 404 or 409 ? false : result_Resume.IsSuccess ? true : null;
        }

        // What was sent before, or nothing when the file does not fit the outputs.
        private static (List<NodeOutboxTransfer> NodeOutboxTransfers, DateTimeOffset? CommittedAt) Read(string? path, int count)
        {
            try
            {
                if (path is not null && File.Exists(path) && JsonNode.Parse(File.ReadAllText(path)) is JsonObject jsonObject)
                {
                    NodeOutboxUpload nodeOutboxUpload = new(jsonObject);
                    if (nodeOutboxUpload.NodeOutboxTransfers is List<NodeOutboxTransfer> nodeOutboxTransfers && nodeOutboxTransfers.Count == count)
                    {
                        return (nodeOutboxTransfers, nodeOutboxUpload.CommittedAt);
                    }
                }
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException or IOException or UnauthorizedAccessException)
            {
                Serilog.Modify.Log(exception, "{Type}: the progress of an upload could not be read, so it starts again", nameof(NodeOutputSender));
            }

            return ([.. Enumerable.Repeat(new NodeOutboxTransfer(Guid.Empty, 0, false), count)], null);
        }

        private async Task<NodeWebAPIResult<NodeTransfer>> UploadAsync(Guid jobId, Guid uploadId, int number, string path, string deliveryToken, CancellationToken cancellationToken)
        {
            try
            {
                FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
                await using (fileStream.ConfigureAwait(false))
                {
                    return await nodeJobChannel.NodeWebAPIClient.UploadArtifactPartAsync(jobId, uploadId, number, fileStream, deliveryToken, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // Such as a virus scanner that holds the file for a moment.
                Serilog.Modify.Log(exception, "{Type}: a part of job {JobId} could not be read", nameof(NodeOutputSender), jobId);
                return new NodeWebAPIResult<NodeTransfer>(0, null, null, "The file could not be read.", null);
            }
        }
    }
}
