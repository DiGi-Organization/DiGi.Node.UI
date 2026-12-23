using System;
using System.IO;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// Reads a stream and writes every byte it gives into a second one, so that content is checked and stored in one pass. It closes neither of them.
    /// </summary>
    internal sealed class TeeStream : Stream
    {
        // How much is written between two looks at the disk.
        private const long CheckBytes = 64L * 1024 * 1024;

        private readonly Func<bool>? func_HasSpace;

        private readonly Stream stream_Source;

        private readonly Stream stream_Target;

        private long position;

        private long position_Checked;

        /// <summary>
        /// Initializes a new instance of the <see cref="TeeStream"/> class.
        /// </summary>
        /// <param name="stream_Source">The stream that is read.</param>
        /// <param name="stream_Target">The stream that gets what was read.</param>
        /// <param name="func_HasSpace">Tells whether the disk still has room, or null. Without room the next read throws an <see cref="IOException"/>.</param>
        public TeeStream(Stream stream_Source, Stream stream_Target, Func<bool>? func_HasSpace = null)
        {
            this.stream_Source = stream_Source;
            this.stream_Target = stream_Target;
            this.func_HasSpace = func_HasSpace;
        }

        /// <inheritdoc/>
        public override bool CanRead => true;

        /// <inheritdoc/>
        public override bool CanSeek => false;

        /// <inheritdoc/>
        public override bool CanWrite => false;

        /// <inheritdoc/>
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc/>
        public override long Position
        {
            get => position;
            set => throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public override void Flush()
        {
            stream_Target.Flush();
        }

        /// <inheritdoc/>
        public override int Read(byte[] buffer, int offset, int count)
        {
            return Read(buffer.AsSpan(offset, count));
        }

        /// <inheritdoc/>
        public override int Read(Span<byte> buffer)
        {
            int result = stream_Source.Read(buffer);
            if (result == 0)
            {
                return 0;
            }

            if (position == 0 || position - position_Checked >= CheckBytes)
            {
                position_Checked = position;
                if (func_HasSpace?.Invoke() == false)
                {
                    throw new IOException("There is not enough free disk space.");
                }
            }

            stream_Target.Write(buffer[..result]);
            position += result;
            return result;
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
            throw new NotSupportedException();
        }
    }
}
