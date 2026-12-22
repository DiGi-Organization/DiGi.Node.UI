using DiGi.Node.Enums;
using DiGi.Node.UI.Interfaces;
using System;
using System.Security.Cryptography;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The node keys of the current Windows user in the Windows key storage (CNG): created with export disabled, in the TPM (<c>Microsoft Platform Crypto Provider</c>) when it works, else in the software key storage.
    /// </summary>
    public class CngNodeKeyStore : INodeKeyStore
    {
        /// <summary>
        /// Creates a new ECDSA P-256 key with export disabled, in the TPM when it can create one and sign with it, else in the software key storage.
        /// </summary>
        /// <param name="name">The name of the key; a key of this name must not exist yet.</param>
        /// <returns>The key, or null when the name is empty or taken, or Windows could not create it.</returns>
        public INodeKey? Create(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            using (INodeKey? nodeKey = Open(name))
            {
                if (nodeKey is not null)
                {
                    return null;
                }
            }

            foreach (CngProvider cngProvider in Providers())
            {
                CngKey? cngKey = null;
                try
                {
                    CngKeyCreationParameters cngKeyCreationParameters = new()
                    {
                        Provider = cngProvider,
                        ExportPolicy = CngExportPolicies.None,
                        KeyUsage = CngKeyUsages.Signing
                    };

                    cngKey = CngKey.Create(CngAlgorithm.ECDsaP256, name, cngKeyCreationParameters);

                    CngNodeKey cngNodeKey = NodeKey(cngKey, name);

                    // A provider that creates a key but cannot sign with it does not work.
                    if (cngNodeKey.Sign([0]) is not null)
                    {
                        return cngNodeKey;
                    }
                }
                catch (Exception exception) when (IsKeyStorageException(exception))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: {Provider} did not create a key ({Error})", nameof(CngNodeKeyStore), cngProvider.Provider, exception.GetType().Name);
                }

                if (cngKey is not null)
                {
                    TryDelete(cngKey);
                }
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no key storage of Windows created a node key", nameof(CngNodeKeyStore));

            return null;
        }

        /// <summary>
        /// Deletes a key from whichever storage holds it.
        /// </summary>
        /// <param name="name">The name of the key.</param>
        /// <returns>true when no key of this name is left.</returns>
        public bool Delete(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return true;
            }

            bool result = true;
            foreach (CngProvider cngProvider in Providers())
            {
                bool exists = false;
                try
                {
                    exists = CngKey.Exists(name, cngProvider);
                    if (exists)
                    {
                        // Delete disposes the handle.
                        CngKey.Open(name, cngProvider).Delete();
                    }
                }
                catch (Exception exception) when (IsKeyStorageException(exception))
                {
                    // A provider that cannot be asked at all (no TPM) holds no usable key; the software storage must answer.
                    if (exists || cngProvider == CngProvider.MicrosoftSoftwareKeyStorageProvider)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a key was not deleted from {Provider} ({Error})", nameof(CngNodeKeyStore), cngProvider.Provider, exception.GetType().Name);
                        result = false;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Opens an existing key.
        /// </summary>
        /// <param name="name">The name of the key.</param>
        /// <returns>The key, or null when there is none of this name or it cannot be opened.</returns>
        public INodeKey? Open(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            foreach (CngProvider cngProvider in Providers())
            {
                CngKey? cngKey = null;
                try
                {
                    if (!CngKey.Exists(name, cngProvider))
                    {
                        continue;
                    }

                    cngKey = CngKey.Open(name, cngProvider);

                    return NodeKey(cngKey, name);
                }
                catch (Exception exception) when (IsKeyStorageException(exception))
                {
                    cngKey?.Dispose();
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Information, "{Type}: a key could not be opened in {Provider} ({Error})", nameof(CngNodeKeyStore), cngProvider.Provider, exception.GetType().Name);
                }
            }

            return null;
        }

        private static bool IsKeyStorageException(Exception exception)
        {
            return exception is CryptographicException or PlatformNotSupportedException or UnauthorizedAccessException;
        }

        private static CngNodeKey NodeKey(CngKey cngKey, string name)
        {
            using ECDsaCng eCDsaCng = new(cngKey);

            // The public part of a key with export disabled can still be exported.
            string publicKey = System.Convert.ToBase64String(eCDsaCng.ExportSubjectPublicKeyInfo());

            NodeKeyKind nodeKeyKind = cngKey.Provider == CngProvider.MicrosoftPlatformCryptoProvider ? NodeKeyKind.Tpm : NodeKeyKind.Software;

            return new CngNodeKey(cngKey, name, nodeKeyKind, publicKey);
        }

        private static CngProvider[] Providers()
        {
            return [CngProvider.MicrosoftPlatformCryptoProvider, CngProvider.MicrosoftSoftwareKeyStorageProvider];
        }

        private static void TryDelete(CngKey cngKey)
        {
            try
            {
                cngKey.Delete();
            }
            catch (Exception exception) when (IsKeyStorageException(exception) || exception is ObjectDisposedException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: an unusable key was not deleted ({Error})", nameof(CngNodeKeyStore), exception.GetType().Name);
            }
        }
    }
}
