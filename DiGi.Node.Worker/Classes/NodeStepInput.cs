using DiGi.Node.Runtime.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Worker.Classes
{
    /// <summary>
    /// One input of a step.
    /// </summary>
    internal sealed class NodeStepInput : INodeStepInput
    {
        private readonly List<NodeStepArtifact> nodeStepArtifacts;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepInput"/> class.
        /// </summary>
        /// <param name="nodeStepArtifacts">The artifacts in the order of the server.</param>
        /// <param name="expectedCount">The number of elements there should be.</param>
        /// <param name="actualCount">The number of elements there are.</param>
        public NodeStepInput(List<NodeStepArtifact> nodeStepArtifacts, int expectedCount, int actualCount)
        {
            this.nodeStepArtifacts = nodeStepArtifacts;
            ExpectedCount = expectedCount;
            ActualCount = actualCount;
        }

        /// <inheritdoc/>
        public int ActualCount { get; }

        /// <inheritdoc/>
        public IReadOnlyList<INodeStepArtifact> Artifacts => nodeStepArtifacts.AsReadOnly();

        /// <inheritdoc/>
        public int ExpectedCount { get; }

        /// <inheritdoc/>
        public async Task<T?> SingleAsync<T>(CancellationToken cancellationToken = default) where T : class
        {
            return nodeStepArtifacts.Count == 1 && await nodeStepArtifacts[0].ReadAsync<T>(1, cancellationToken).ConfigureAwait(false) is { Count: 1 } values ? values[0] : null;
        }

        /// <inheritdoc/>
        public Task<string?> SingleFileAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(nodeStepArtifacts.Count == 1 ? nodeStepArtifacts[0].Path : null);
        }
    }
}
