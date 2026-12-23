using DiGi.Node.UI.Constants;
using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// Writes the lines of the worker to the tray.
    /// </summary>
    internal sealed class NodeWorkerChannel
    {
        // Enough for every text the tray keeps; the tray cuts shorter where it has to.
        private const int TextLength = 4096;

        private readonly Lock @lock = new();
        private readonly Stream stream;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkerChannel"/> class.
        /// </summary>
        /// <param name="stream">The standard output of the worker.</param>
        public NodeWorkerChannel(Stream stream)
        {
            this.stream = stream;
        }

        /// <summary>
        /// Writes one line. A tray that is gone is no error: Windows ends this process with it.
        /// </summary>
        /// <param name="type">The type of the line.</param>
        /// <param name="write">Writes the members of the line, or null for none.</param>
        public void Write(string type, Action<Utf8JsonWriter>? write = null)
        {
            ArrayBufferWriter<byte> arrayBufferWriter = new();
            using (Utf8JsonWriter utf8JsonWriter = new(arrayBufferWriter, new JsonWriterOptions() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
            {
                utf8JsonWriter.WriteStartObject();
                utf8JsonWriter.WriteString(WorkerMessage.Type, type);
                write?.Invoke(utf8JsonWriter);
                utf8JsonWriter.WriteEndObject();
            }

            arrayBufferWriter.Write("\n"u8);
            lock (@lock)
            {
                try
                {
                    stream.Write(arrayBufferWriter.WrittenSpan);
                    stream.Flush();
                }
                catch (IOException)
                {
                }
            }
        }

        /// <summary>
        /// Writes that the job failed.
        /// </summary>
        /// <param name="exception">Why it failed.</param>
        public void WriteError(Exception exception)
        {
            WriteError(exception.GetType().FullName, exception.Message, Query.IsOutOfMemory(exception));
        }

        /// <summary>
        /// Writes that the job failed.
        /// </summary>
        /// <param name="errorType">The type of the error.</param>
        /// <param name="message">Why it failed.</param>
        /// <param name="isOutOfMemory">Whether there was no more memory.</param>
        public void WriteError(string? errorType, string? message, bool isOutOfMemory = false)
        {
            Write(
                WorkerMessage.Error,
                x =>
                {
                    x.WriteString(WorkerMessage.ErrorType, errorType);
                    x.WriteString(WorkerMessage.Message, Text(message));
                    x.WriteBoolean(WorkerMessage.OutOfMemory, isOutOfMemory);
                });
        }

        /// <summary>
        /// Gets a text the tray can read: not too long, and without half a character, which cannot be written as UTF-8.
        /// </summary>
        /// <param name="text">The text, or null.</param>
        /// <returns>The text, or null.</returns>
        public static string? Text(string? text)
        {
            return text is null ? null : Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(text.Length > TextLength ? text[..TextLength] : text));
        }
    }
}
