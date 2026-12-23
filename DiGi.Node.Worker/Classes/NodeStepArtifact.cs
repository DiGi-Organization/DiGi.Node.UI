using DiGi.Node.Runtime.Enums;
using DiGi.Node.Runtime.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// One artifact of an input. The tray has unpacked and checked its file, and the sandbox cannot change it.
    /// </summary>
    internal sealed class NodeStepArtifact : INodeStepArtifact
    {
        private readonly Action<NodeLogLevel, string, object?[]> action_Log;
        private readonly bool isObject;
        private readonly NodePackageSerializer nodePackageSerializer;
        private readonly string path;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepArtifact"/> class.
        /// </summary>
        /// <param name="nodePackageSerializer">Reads the objects.</param>
        /// <param name="action_Log">Writes to the log of the job.</param>
        /// <param name="path">The unpacked file.</param>
        /// <param name="isObject">Whether it holds objects and not a file.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="fileName">The label of a file, or null.</param>
        /// <param name="mediaType">The media type of a file, or null.</param>
        public NodeStepArtifact(NodePackageSerializer nodePackageSerializer, Action<NodeLogLevel, string, object?[]> action_Log, string path, bool isObject, string sha256, string? fileName, string? mediaType)
        {
            this.nodePackageSerializer = nodePackageSerializer;
            this.action_Log = action_Log;
            this.path = path;
            this.isObject = isObject;
            Sha256 = sha256;
            FileName = fileName;
            MediaType = mediaType;
        }

        /// <inheritdoc/>
        public string? FileName { get; }

        /// <inheritdoc/>
        public string? MediaType { get; }

        /// <summary>
        /// Gets the place of a file on this computer, or null for objects.
        /// </summary>
        public string? Path => isObject ? null : path;

        /// <inheritdoc/>
        public string Sha256 { get; }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<T>?> ObjectsAsync<T>(CancellationToken cancellationToken = default) where T : class
        {
            return await ReadAsync<T>(int.MaxValue, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public Task<Stream?> OpenAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<Stream?>(isObject ? null : new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, FileOptions.Asynchronous));
        }

        /// <summary>
        /// Reads the objects when there are not too many. Why there are none goes to the log, because the package gets only null.
        /// </summary>
        /// <typeparam name="T">The type of the objects.</typeparam>
        /// <param name="maxCount">The most objects the caller takes.</param>
        /// <param name="cancellationToken">The token that cancels the reading.</param>
        /// <returns>The objects, or null.</returns>
        public async Task<List<T>?> ReadAsync<T>(int maxCount, CancellationToken cancellationToken) where T : class
        {
            if (!isObject)
            {
                return null;
            }

            (List<T>? result, string? message) = await Task.Run(() => nodePackageSerializer.Read<T>(path, maxCount, cancellationToken), cancellationToken).ConfigureAwait(false);
            if (result is null)
            {
                action_Log(NodeLogLevel.Warning, "The input {Sha256} was not read: {Message}", [Sha256, message]);
            }

            return result;
        }
    }
}
