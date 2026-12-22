using DiGi.Node.Classes;
using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The events about this machine (08 §2): it asks the server for what is new when the heartbeat's <c>eventSerial</c> is above what it has read, keeps the events of the last 30 days in events.json and tells which of the new ones deserve a toast.
    /// <para>The first read starts 30 days back; what existed then is history and is never told. Events of another machine, from an earlier pairing, are forgotten. Thread-safe: one update runs at a time.</para>
    /// </summary>
    public sealed class NodeEventFeed : IDisposable
    {
        // A guard against a server whose cursor never reaches the end.
        private const int Pages = 1000;

        private readonly Lock @lock = new();

        private readonly Guid nodeId;

        private readonly NodeJobChannel nodeJobChannel;

        private readonly string path;

        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);

        private readonly TimeProvider timeProvider;

        private bool? isRead;

        private NodeEventData nodeEventData;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventFeed"/> class and reads what was stored before.
        /// </summary>
        /// <param name="nodeSession">The session of the machine.</param>
        /// <param name="nodeWebAPIClient">The calls to the server.</param>
        /// <param name="dataDirectory">The data folder of the tray.</param>
        /// <param name="nodeId">The machine the tray is paired as.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeEventFeed(NodeSession nodeSession, NodeWebAPIClient nodeWebAPIClient, string dataDirectory, Guid nodeId, TimeProvider? timeProvider = null)
        {
            this.nodeId = nodeId;
            this.timeProvider = timeProvider ?? TimeProvider.System;
            path = Path.Combine(dataDirectory, FileName.Events);
            nodeJobChannel = new NodeJobChannel(nodeSession, nodeWebAPIClient);

            NodeEventData nodeEventData_Stored = Create.NodeEventData(path);
            nodeEventData = nodeEventData_Stored.NodeId == nodeId ? nodeEventData_Stored : new NodeEventData(Guid.Empty, null, 0, null);
        }

        /// <summary>
        /// Gets the serial the events are read up to, or null before the first successful read.
        /// </summary>
        public long? Cursor => Data().Cursor;

        /// <summary>
        /// Gets whether the last update reached the end of the events: null before the first one, false when it failed.
        /// </summary>
        public bool? IsRead
        {
            get
            {
                lock (@lock)
                {
                    return isRead;
                }
            }
        }

        /// <summary>
        /// Releases the lock of the updates.
        /// </summary>
        public void Dispose()
        {
            semaphoreSlim.Dispose();
        }

        /// <summary>
        /// Says whether the server has events the feed has not read.
        /// </summary>
        /// <param name="eventSerial">The <c>eventSerial</c> of the heartbeat.</param>
        /// <returns>true when nothing was read yet or the serial is above the cursor.</returns>
        public bool IsBehind(long eventSerial)
        {
            return Data().Cursor is not long cursor || eventSerial > cursor;
        }

        /// <summary>
        /// Gets the events of the last 30 days, newest first.
        /// </summary>
        /// <returns>The events, empty when there are none, or null when they are unknown: nothing was read yet.</returns>
        public List<NodeEvent>? NodeEvents()
        {
            NodeEventData nodeEventData_Temp = Data();
            if (nodeEventData_Temp.Cursor is null)
            {
                return null;
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow() - Timing.EventRetention;

            return [.. (nodeEventData_Temp.NodeEvents ?? []).Where(x => x.CreatedAt >= dateTimeOffset).OrderByDescending(x => x.CreatedAt)];
        }

        /// <summary>
        /// Reads what is new, page by page, and stores it. Nothing is asked when the serial is not above the cursor.
        /// </summary>
        /// <param name="eventSerial">The <c>eventSerial</c> of the heartbeat.</param>
        /// <param name="quietWhileWorking">Whether only decisions and security events are toasted.</param>
        /// <param name="cancellationToken">The token that cancels the requests; only a requested cancellation is thrown.</param>
        /// <returns>The new events to toast, oldest first; never the history of the first read. A read that failed is told by <see cref="IsRead"/>.</returns>
        public async Task<List<NodeEvent>> UpdateAsync(long eventSerial, bool quietWhileWorking, CancellationToken cancellationToken = default)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                List<NodeEvent> result = [];

                NodeEventData nodeEventData_Current = Data();
                if (nodeEventData_Current.NodeId != nodeId)
                {
                    // The first read of this machine: what exists now is history.
                    nodeEventData_Current = new NodeEventData(nodeId, null, eventSerial, null);
                    Store(nodeEventData_Current);
                }

                long after = nodeEventData_Current.Cursor ?? DiGi.Node.Query.NodeEventSerial(timeProvider.GetUtcNow() - Timing.EventRetention)!.Value;

                if (eventSerial <= after)
                {
                    if (nodeEventData_Current.Cursor is null)
                    {
                        Store(new NodeEventData(nodeId, after, nodeEventData_Current.HistorySerial, nodeEventData_Current.NodeEvents));
                    }

                    Read(true);
                    return result;
                }

                for (int page = 0; page < Pages; page++)
                {
                    long serial = after;
                    NodeWebAPIResult<NodeEventsResult> nodeWebAPIResult = await nodeJobChannel.SendAsync((x, token, cancellationToken_Request) => x.EventsAsync(serial, DiGi.Node.Constants.Limit.MaxTake, token, cancellationToken_Request), cancellationToken).ConfigureAwait(false);

                    if (!nodeWebAPIResult.IsSuccess || !long.TryParse(nodeWebAPIResult.Value!.Cursor, NumberStyles.Integer, CultureInfo.InvariantCulture, out long cursor))
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Debug, "{Type}: the events could not be read (status {Status})", nameof(NodeEventFeed), nodeWebAPIResult.StatusCode);
                        Read(false);
                        return result;
                    }

                    List<NodeEvent> nodeEvents = nodeEventData_Current.NodeEvents ?? [];
                    HashSet<Guid> ids = [.. nodeEvents.Select(x => x.Id)];

                    foreach (NodeEvent nodeEvent in nodeWebAPIResult.Value.NodeEvents ?? [])
                    {
                        if (!ids.Add(nodeEvent.Id))
                        {
                            continue;
                        }

                        nodeEvents.Add(nodeEvent);

                        if (DiGi.Node.Query.NodeEventSerial(nodeEvent.CreatedAt) > nodeEventData_Current.HistorySerial && Query.IsToast(nodeEvent, quietWhileWorking))
                        {
                            result.Add(nodeEvent);
                        }
                    }

                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow() - Timing.EventRetention;
                    nodeEventData_Current = new NodeEventData(nodeId, Math.Max(cursor, after), nodeEventData_Current.HistorySerial, nodeEvents.Where(x => x.CreatedAt >= dateTimeOffset));
                    Store(nodeEventData_Current);

                    if (cursor >= eventSerial || cursor <= after)
                    {
                        break;
                    }

                    after = cursor;
                }

                Read(true);
                return result;
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        private NodeEventData Data()
        {
            lock (@lock)
            {
                return nodeEventData;
            }
        }

        private void Read(bool value)
        {
            lock (@lock)
            {
                isRead = value;
            }
        }

        private void Store(NodeEventData nodeEventData_New)
        {
            lock (@lock)
            {
                nodeEventData = nodeEventData_New;
            }

            if (!nodeEventData_New.Write(path))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the events file could not be written", nameof(NodeEventFeed));
            }
        }
    }
}
