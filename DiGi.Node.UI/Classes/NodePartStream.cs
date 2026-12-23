using System;
using System.IO;
using System.IO.Compression;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Packs what is written to it into numbered files, each one complete gzip stream, as the server takes them one by one (18 §4.2).
    /// </summary>
    internal sealed class NodePartStream : Stream
    {
        // Between two looks at the size of the part.
        private const int WriteBytes = 64 * 1024;

        // Nothing at all, packed: a gzip stream that got no content writes no file header either, and the server takes no empty part.
        private static readonly byte[] bytes_Empty = [0x1F, 0x8B, 0x08, 0, 0, 0, 0, 0, 0, 0x0A, 0x03, 0, 0, 0, 0, 0, 0, 0, 0, 0];

        private readonly string directory;

        private readonly int index;

        private readonly long maxStoredBytes;

        private readonly long partBytes;

        private FileStream? fileStream;

        private GZipStream? gZipStream;

        private long storedBytes;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePartStream"/> class.
        /// </summary>
        /// <param name="directory">The folder of the job in the outbox.</param>
        /// <param name="index">The place of the output in the outbox entry, from 0.</param>
        /// <param name="partBytes">The packed size at which a part ends; it becomes a little larger.</param>
        /// <param name="maxStoredBytes">The largest packed size of all parts together.</param>
        public NodePartStream(string directory, int index, long partBytes, long maxStoredBytes)
        {
            this.directory = directory;
            this.index = index;
            this.partBytes = partBytes;
            this.maxStoredBytes = maxStoredBytes;
        }

        /// <inheritdoc/>
        public override bool CanRead => false;

        /// <inheritdoc/>
        public override bool CanSeek => false;

        /// <inheritdoc/>
        public override bool CanWrite => true;

        /// <summary>
        /// Gets whether the writing ended because the parts became larger than allowed.
        /// </summary>
        public bool IsTooLarge { get; private set; }

        /// <inheritdoc/>
        public override long Length => throw new NotSupportedException();

        /// <summary>
        /// Gets the number of parts begun so far.
        /// </summary>
        public int PartCount { get; private set; }

        /// <inheritdoc/>
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <summary>
        /// Gets the packed size of the parts so far.
        /// </summary>
        public long StoredBytes => storedBytes + (fileStream?.Position ?? 0);

        /// <summary>
        /// Ends the last part. Without this the parts are not complete.
        /// </summary>
        public void Complete()
        {
            if (PartCount == 0)
            {
                Open();
                gZipStream!.Dispose();
                gZipStream = null;
                fileStream!.SetLength(0);
                fileStream.Position = 0;
                fileStream.Write(bytes_Empty);
            }

            ClosePart();
        }

        /// <inheritdoc/>
        public override void Flush()
        {
            fileStream?.Flush();
        }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override void Write(byte[] buffer, int offset, int count)
        {
            Write(buffer.AsSpan(offset, count));
        }

        /// <inheritdoc/>
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            while (!buffer.IsEmpty)
            {
                if (gZipStream is null)
                {
                    Open();
                }

                int count = Math.Min(buffer.Length, WriteBytes);
                gZipStream!.Write(buffer[..count]);
                buffer = buffer[count..];

                CheckSize();
                if (fileStream!.Position >= partBytes)
                {
                    ClosePart();
                }
            }
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    gZipStream?.Dispose();
                }
                catch (IOException)
                {
                    // It writes what it still holds, and the disk may be full. Parts that were not completed are deleted anyway.
                }
                finally
                {
                    gZipStream = null;
                    fileStream?.Dispose();
                    fileStream = null;
                }
            }

            base.Dispose(disposing);
        }

        private void CheckSize()
        {
            if (StoredBytes > maxStoredBytes)
            {
                IsTooLarge = true;
                throw new IOException("The output is larger than allowed.");
            }
        }

        // On the disk before the outbox entry names it.
        private void ClosePart()
        {
            if (fileStream is null)
            {
                return;
            }

            gZipStream?.Dispose();
            gZipStream = null;
            CheckSize();
            fileStream.Flush(true);
            storedBytes += fileStream.Position;
            fileStream.Dispose();
            fileStream = null;
        }

        private void Open()
        {
            fileStream = new FileStream(Query.OutputPartPath(directory, index, PartCount + 1), FileMode.CreateNew, FileAccess.Write, FileShare.None);
            PartCount++;
            gZipStream = new GZipStream(fileStream, CompressionLevel.Optimal, true);
        }
    }
}
