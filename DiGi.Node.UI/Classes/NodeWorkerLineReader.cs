using DiGi.Node.UI.Constants;
using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Reads the lines a worker writes. Unlike a stream reader it stops at a line that is too long, so job code cannot fill the memory of the tray.
    /// </summary>
    public class NodeWorkerLineReader
    {
        private static readonly UTF8Encoding uTF8Encoding = new(false, true);

        private readonly ArrayBufferWriter<byte> arrayBufferWriter = new();
        private readonly byte[] buffer = new byte[81920];
        private readonly int lineBytes;
        private readonly Stream stream;
        private int count;
        private int index;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerLineReader"/> class.
        /// </summary>
        /// <param name="stream">The output of the worker. It is not closed.</param>
        /// <param name="lineBytes">The largest size of one line in bytes.</param>
        public NodeWorkerLineReader(Stream stream, int lineBytes = WorkerMessage.LineBytes)
        {
            this.stream = stream;
            this.lineBytes = lineBytes;
        }

        /// <summary>
        /// Gets a value indicating whether a line was too long or no UTF-8. Nothing is read after it.
        /// </summary>
        public bool IsBroken { get; private set; }

        /// <summary>
        /// Reads the next line.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the read.</param>
        /// <returns>The line without its end, or null at the end of the stream or after a broken line. A last line without an end is dropped: the worker was ended while it wrote it.</returns>
        public async Task<string?> ReadAsync(CancellationToken cancellationToken = default)
        {
            while (!IsBroken)
            {
                if (index == count)
                {
                    index = 0;
                    count = await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
                    if (count == 0)
                    {
                        return null;
                    }
                }

                int length = Array.IndexOf(buffer, (byte)'\n', index, count - index) - index;
                bool isEnd = length >= 0;
                if (!isEnd)
                {
                    length = count - index;
                }

                if (arrayBufferWriter.WrittenCount + length > lineBytes)
                {
                    IsBroken = true;
                    break;
                }

                arrayBufferWriter.Write(buffer.AsSpan(index, length));
                index += isEnd ? length + 1 : length;
                if (!isEnd)
                {
                    continue;
                }

                try
                {
                    return uTF8Encoding.GetString(arrayBufferWriter.WrittenSpan);
                }
                catch (DecoderFallbackException)
                {
                    IsBroken = true;
                }
                finally
                {
                    arrayBufferWriter.ResetWrittenCount();
                }
            }

            return null;
        }
    }
}
