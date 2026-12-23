using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The body of an upload that tells when bytes went out, so that an upload may take any time as long as it moves. The stream stays open and belongs to the caller.
    /// </summary>
    internal sealed class NodePartContent : HttpContent
    {
        private readonly Action action;

        private readonly Stream stream;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePartContent"/> class.
        /// </summary>
        /// <param name="stream">The seekable stream; all of it is sent.</param>
        /// <param name="action">Called whenever bytes went out.</param>
        public NodePartContent(Stream stream, Action action)
        {
            this.stream = stream;
            this.action = action;
            Length = stream.Length;
        }

        /// <summary>
        /// Gets the error of the stream itself, or null. An error of the connection is not kept here.
        /// </summary>
        public ExceptionDispatchInfo? ExceptionDispatchInfo { get; private set; }

        /// <summary>
        /// Gets the length of the body in bytes.
        /// </summary>
        public long Length { get; }

        /// <inheritdoc/>
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            return SerializeToStreamAsync(stream, context, CancellationToken.None);
        }

        /// <inheritdoc/>
        protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
        {
            byte[] bytes = new byte[64 * 1024];
            long offset = 0;
            while (offset < Length)
            {
                int count;
                try
                {
                    // The body is sent again when a kept connection turns out to be closed.
                    this.stream.Position = offset;
                    count = await this.stream.ReadAsync(bytes.AsMemory(0, (int)Math.Min(bytes.Length, Length - offset)), cancellationToken).ConfigureAwait(false);
                    if (count == 0)
                    {
                        throw new EndOfStreamException("The part became shorter while it was sent.");
                    }
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    ExceptionDispatchInfo = ExceptionDispatchInfo.Capture(exception);
                    throw;
                }

                await stream.WriteAsync(bytes.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
                offset += count;
                action();
            }
        }

        /// <inheritdoc/>
        protected override bool TryComputeLength(out long length)
        {
            length = Length;
            return true;
        }
    }
}
