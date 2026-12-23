using DiGi.Node.UI.Constants;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// One output of a step: files in a folder of its own, each told to the tray when it is complete. All objects go into one file, because the server counts equal artifacts of an output once.
    /// </summary>
    internal sealed class NodeStepOutput : IDisposable
    {
        private readonly string directory;
        private readonly bool isSingle;
        private readonly List<string> mediaTypes;
        private readonly string name;
        private readonly NodeWorkerChannel nodeWorkerChannel;
        private readonly SemaphoreSlim semaphoreSlim = new(1, 1);
        private int count;
        private FileStream? fileStream_Objects;
        private bool isClosed;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepOutput"/> class.
        /// </summary>
        /// <param name="nodeWorkerChannel">The way to the tray.</param>
        /// <param name="name">The name in the manifest.</param>
        /// <param name="isObject">Whether it takes objects and not files.</param>
        /// <param name="isSingle">Whether it takes one only.</param>
        /// <param name="mediaTypes">The media types of its files.</param>
        /// <param name="directory">The folder for its files, made when the first one comes.</param>
        public NodeStepOutput(NodeWorkerChannel nodeWorkerChannel, string name, bool isObject, bool isSingle, List<string> mediaTypes, string directory)
        {
            this.nodeWorkerChannel = nodeWorkerChannel;
            this.name = name;
            this.isSingle = isSingle;
            this.mediaTypes = mediaTypes;
            this.directory = directory;
            IsObject = isObject;
        }

        /// <summary>
        /// Gets a value indicating whether the output takes objects and not files.
        /// </summary>
        public bool IsObject { get; }

        /// <summary>
        /// Adds a file: a copy, so the step may change or delete its own afterwards.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <param name="cancellationToken">The token that cancels the copy.</param>
        /// <returns>The task that ends when the copy is complete.</returns>
        public async Task AddFileAsync(string path, CancellationToken cancellationToken)
        {
            string fileName = Path.GetFileName(path);
            string mediaType = Query.MediaType(fileName, mediaTypes) ?? throw new InvalidOperationException(string.Concat("The ending of the file ", fileName, " fits none of the media types of the output ", name, "."));

            await AddAsync(
                async () =>
                {
                    string path_New = Path.Combine(directory, count.ToString(CultureInfo.InvariantCulture));
                    try
                    {
                        FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                        await using (fileStream.ConfigureAwait(false))
                        {
                            FileStream fileStream_New = new(path_New, FileMode.Create, FileAccess.Write, FileShare.None);
                            await using (fileStream_New.ConfigureAwait(false))
                            {
                                await fileStream.CopyToAsync(fileStream_New, cancellationToken).ConfigureAwait(false);
                            }
                        }
                    }
                    catch
                    {
                        File.Delete(path_New);
                        throw;
                    }

                    Announce(count, fileName, mediaType);
                },
                cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Adds an object.
        /// </summary>
        /// <param name="bytes">The object as JSON.</param>
        /// <param name="cancellationToken">The token that cancels the writing.</param>
        /// <returns>The task that ends when the object is written.</returns>
        public async Task AddObjectAsync(byte[] bytes, CancellationToken cancellationToken)
        {
            await AddAsync(
                async () =>
                {
                    fileStream_Objects ??= new FileStream(Path.Combine(directory, "0"), FileMode.Create, FileAccess.Write, FileShare.Read);
                    long length = fileStream_Objects.Position;
                    try
                    {
                        fileStream_Objects.WriteByte(count == 0 ? (byte)'[' : (byte)',');
                        await fileStream_Objects.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
                        await fileStream_Objects.FlushAsync(cancellationToken).ConfigureAwait(false);
                    }
                    catch
                    {
                        // A step may go on after the error; half an object must not stay.
                        fileStream_Objects.SetLength(length);
                        fileStream_Objects.Position = length;
                        throw;
                    }
                },
                cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Takes nothing more, and completes and tells the file of the objects. What is being added now is waited for.
        /// </summary>
        public void Close()
        {
            semaphoreSlim.Wait();
            try
            {
                isClosed = true;
                if (fileStream_Objects is null)
                {
                    return;
                }

                if (count > 0)
                {
                    fileStream_Objects.WriteByte((byte)']');
                }

                fileStream_Objects.Dispose();
                fileStream_Objects = null;
                if (count > 0)
                {
                    Announce(0, null, null);
                }
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            fileStream_Objects?.Dispose();
            semaphoreSlim.Dispose();
        }

        private async Task AddAsync(Func<Task> func, CancellationToken cancellationToken)
        {
            await semaphoreSlim.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (isClosed)
                {
                    throw new InvalidOperationException(string.Concat("The step has ended, so the output ", name, " takes nothing more."));
                }

                if (isSingle && count > 0)
                {
                    throw new InvalidOperationException(string.Concat("The output ", name, " takes only one."));
                }

                if (!IsObject && count >= WorkerMessage.OutputFiles)
                {
                    throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"The output {name} takes at most {WorkerMessage.OutputFiles} files."));
                }

                Directory.CreateDirectory(directory);
                await func().ConfigureAwait(false);
                count++;
            }
            finally
            {
                semaphoreSlim.Release();
            }
        }

        private void Announce(int index, string? fileName, string? mediaType)
        {
            nodeWorkerChannel.Write(
                WorkerMessage.Output,
                x =>
                {
                    x.WriteString(WorkerMessage.Name, name);
                    x.WriteNumber(WorkerMessage.Id, index);
                    x.WriteString(WorkerMessage.FileName, fileName);
                    x.WriteString(WorkerMessage.MediaType, mediaType);
                });
        }
    }
}
