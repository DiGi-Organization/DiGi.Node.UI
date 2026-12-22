using System;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The AppContainer profile of one job. Disposing it deletes the profile with everything the job left in it (T26).
    /// </summary>
    internal sealed class NodeSandboxProfile : IDisposable
    {
        private bool isDisposed;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSandboxProfile"/> class.
        /// </summary>
        /// <param name="name">The name of the profile.</param>
        /// <param name="sid">The security identifier Windows allocated for it.</param>
        /// <param name="sidText">The same identifier as text.</param>
        public NodeSandboxProfile(string name, nint sid, string sidText)
        {
            Name = name;
            Sid = sid;
            SidText = sidText;
        }

        /// <summary>
        /// Gets the name of the profile.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the security identifier, valid until this object is disposed.
        /// </summary>
        public nint Sid { get; }

        /// <summary>
        /// Gets the security identifier as text.
        /// </summary>
        public string SidText { get; }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            NativeMethods.FreeSid(Sid);
            Modify.TryDeleteSandboxProfile(Name);
        }
    }
}
