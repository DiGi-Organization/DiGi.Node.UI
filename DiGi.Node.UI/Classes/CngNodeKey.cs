using DiGi.Node.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Security.Cryptography;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A persisted ECDSA P-256 key of the Windows key storage (CNG), used as a node key.
    /// </summary>
    public sealed class CngNodeKey : INodeKey
    {
        private readonly CngKey cngKey;

        /// <summary>
        /// Initializes a new instance of the <see cref="CngNodeKey"/> class. The instance owns the handle of the key and disposes it.
        /// </summary>
        /// <param name="cngKey">The open key.</param>
        /// <param name="name">The name of the key in the Windows key storage.</param>
        /// <param name="keyKind">Where the key is kept.</param>
        /// <param name="publicKey">The public key as a Base64 SubjectPublicKeyInfo.</param>
        public CngNodeKey(CngKey cngKey, string name, NodeKeyKind keyKind, string publicKey)
        {
            this.cngKey = cngKey;
            Name = name;
            KeyKind = keyKind;
            PublicKey = publicKey;
        }

        /// <summary>
        /// Gets where the key is kept.
        /// </summary>
        public NodeKeyKind KeyKind { get; }

        /// <summary>
        /// Gets the name of the key in the Windows key storage.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the public key as a Base64 SubjectPublicKeyInfo, the form the server reads.
        /// </summary>
        public string PublicKey { get; }

        /// <summary>
        /// Releases the handle of the key. The key stays in the Windows key storage.
        /// </summary>
        public void Dispose()
        {
            cngKey.Dispose();
        }

        /// <summary>
        /// Signs the bytes with ECDSA P-256 and SHA-256 in the IEEE P1363 encoding (64 bytes).
        /// </summary>
        /// <param name="bytes">The bytes to sign.</param>
        /// <returns>The signature, or null when the bytes are null or Windows refuses to sign.</returns>
        public byte[]? Sign(byte[]? bytes)
        {
            if (bytes is null)
            {
                return null;
            }

            try
            {
                using ECDsaCng eCDsaCng = new(cngKey);
                return eCDsaCng.SignData(bytes, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
            }
            catch (Exception exception) when (exception is CryptographicException or ObjectDisposedException or ArgumentException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: Windows did not sign with the node key ({Error})", nameof(CngNodeKey), exception.GetType().Name);
                return null;
            }
        }
    }
}
