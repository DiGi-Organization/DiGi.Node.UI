using DiGi.Node.Runtime.Enums;
using DiGi.Node.Runtime.Interfaces;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// What a running job sees of the worker. It repairs what a job may get wrong, because the tray ends a job that sends a line it cannot read.
    /// </summary>
    internal sealed class NodeJobContext : INodeJobContext, IDisposable
    {
        // The tray shows progress a few times a second; more would only fill the pipe.
        private static readonly TimeSpan reportPeriod = TimeSpan.FromMilliseconds(100);

        private readonly CancellationTokenSource cancellationTokenSource = new();
        private readonly int checkpointBytes;
        private readonly Lock @lock = new();
        private readonly NodeWorkerChannel nodeWorkerChannel;
        private readonly SortedDictionary<long, TaskCompletionSource<bool>> taskCompletionSources = [];
        private readonly Timer timer;
        private long id;
        private bool isEnded;
        private (long Current, long? Total, string? Message)? report;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobContext"/> class.
        /// </summary>
        /// <param name="nodeWorkerChannel">The way to the tray.</param>
        /// <param name="inputJson">The input of the job, or null.</param>
        /// <param name="checkpointJson">The checkpoint to continue from, or null.</param>
        /// <param name="scratchDirectory">The folder the job may write to.</param>
        /// <param name="checkpointBytes">The largest size of a checkpoint in bytes.</param>
        public NodeJobContext(NodeWorkerChannel nodeWorkerChannel, string? inputJson, string? checkpointJson, string? scratchDirectory, int checkpointBytes)
        {
            this.nodeWorkerChannel = nodeWorkerChannel;
            this.checkpointBytes = checkpointBytes;
            InputJson = inputJson;
            CheckpointJson = checkpointJson;
            ScratchDirectory = scratchDirectory;
            timer = new Timer(_ => Flush(), null, reportPeriod, reportPeriod);
        }

        /// <inheritdoc/>
        public CancellationToken CancellationToken => cancellationTokenSource.Token;

        /// <inheritdoc/>
        public string? CheckpointJson { get; }

        // TODO [NodeBroker]: remove once the tray has the broker, which is built with the first package that needs a data route (06 §3.1).
        /// <inheritdoc/>
        public HttpClient? HttpClient => null;

        /// <inheritdoc/>
        public string? InputJson { get; }

        /// <inheritdoc/>
        public string? ScratchDirectory { get; }

        /// <summary>
        /// Takes the answer of the tray: this checkpoint and all before it are accepted.
        /// </summary>
        /// <param name="id_Saved">The number of the checkpoint.</param>
        public void Acknowledge(long id_Saved)
        {
            lock (@lock)
            {
                foreach (long id_Waiting in new List<long>(taskCompletionSources.Keys))
                {
                    if (id_Waiting <= id_Saved && taskCompletionSources.Remove(id_Waiting, out TaskCompletionSource<bool>? taskCompletionSource))
                    {
                        taskCompletionSource.SetResult(true);
                    }
                }
            }
        }

        /// <summary>
        /// Asks the job to stop.
        /// </summary>
        public void Cancel()
        {
            // Not on this thread: what the job registered on the token may block.
            _ = cancellationTokenSource.CancelAsync();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            timer.Dispose();
            cancellationTokenSource.Dispose();
        }

        /// <summary>
        /// Sends the last progress and accepts nothing more.
        /// </summary>
        public void End()
        {
            Flush();
            lock (@lock)
            {
                isEnded = true;
                foreach (TaskCompletionSource<bool> taskCompletionSource in taskCompletionSources.Values)
                {
                    taskCompletionSource.SetResult(false);
                }

                taskCompletionSources.Clear();
            }
        }

        /// <inheritdoc/>
        public void Log(NodeLogLevel nodeLogLevel, string? template, params object?[] values)
        {
            NodeLogLevel nodeLogLevel_Known = nodeLogLevel is >= NodeLogLevel.Debug and <= NodeLogLevel.Error ? nodeLogLevel : NodeLogLevel.Information;
            string? text = NodeWorkerChannel.Text(Query.LogText(template, values));
            nodeWorkerChannel.Write(
                WorkerMessage.Log,
                x =>
                {
                    x.WriteNumber(WorkerMessage.Level, (int)nodeLogLevel_Known);
                    x.WriteString(WorkerMessage.Message, text);
                });
        }

        /// <inheritdoc/>
        public void Report(long current, long? total = null, string? message = null)
        {
            lock (@lock)
            {
                // A report without a message keeps the last one that was not sent yet.
                report = (Math.Max(0, current), total is < 0 ? null : total, message ?? report?.Message);
            }
        }

        /// <inheritdoc/>
        public async Task<bool> SaveCheckpointAsync(string? checkpointJson, CancellationToken cancellationToken = default)
        {
            if (checkpointJson is null || Encoding.UTF8.GetByteCount(checkpointJson) > checkpointBytes || !IsJson(checkpointJson))
            {
                return false;
            }

            TaskCompletionSource<bool> taskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
            long id_New;
            lock (@lock)
            {
                if (isEnded)
                {
                    return false;
                }

                id_New = ++id;
                taskCompletionSources.Add(id_New, taskCompletionSource);
            }

            // Sent before the token is looked at: a stopping job passes a cancelled token with its last checkpoint.
            nodeWorkerChannel.Write(
                WorkerMessage.Checkpoint,
                x =>
                {
                    x.WriteNumber(WorkerMessage.Id, id_New);
                    x.WriteString(WorkerMessage.Json, checkpointJson);
                });

            return await taskCompletionSource.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Gets whether a text is JSON the tray accepts.
        /// </summary>
        /// <param name="json">The text.</param>
        /// <returns>True for valid JSON.</returns>
        public static bool IsJson(string json)
        {
            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json);
                return true;
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                return false;
            }
        }

        private void Flush()
        {
            (long Current, long? Total, string? Message)? report_Last;
            lock (@lock)
            {
                report_Last = isEnded ? null : report;
                report = null;
            }

            if (report_Last is null)
            {
                return;
            }

            (long current, long? total, string? message) = report_Last.Value;

            nodeWorkerChannel.Write(
                WorkerMessage.Progress,
                x =>
                {
                    x.WriteNumber(WorkerMessage.Current, current);
                    if (total is long total_Value)
                    {
                        x.WriteNumber(WorkerMessage.Total, total_Value);
                    }

                    if (message is not null)
                    {
                        x.WriteString(WorkerMessage.Message, NodeWorkerChannel.Text(message));
                    }
                });
        }
    }
}
