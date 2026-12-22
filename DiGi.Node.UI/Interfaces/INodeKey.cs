using DiGi.Node.Enums;
using System;

namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// A node key held by Windows. It signs; its private part cannot be exported.
    /// </summary>
    public interface INodeKey : IDisposable
    {
        /// <summary>
        /// Gets where the key is kept.
        /// </summary>
        NodeKeyKind KeyKind { get; }

        /// <summary>
        /// Gets the name of the key in the Windows key storage.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the public key as a Base64 SubjectPublicKeyInfo, the form the server reads.
        /// </summary>
        string PublicKey { get; }

        /// <summary>
        /// Signs the bytes with ECDSA P-256 and SHA-256 in the IEEE P1363 encoding (64 bytes).
        /// </summary>
        /// <param name="bytes">The bytes to sign.</param>
        /// <returns>The signature, or null when the bytes are null or Windows refuses to sign.</returns>
        byte[]? Sign(byte[]? bytes);
    }
}
