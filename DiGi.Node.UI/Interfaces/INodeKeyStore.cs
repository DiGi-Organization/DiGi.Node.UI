namespace DiGi.Node.UI.Interfaces
{
    /// <summary>
    /// The place node keys are created, opened and deleted.
    /// </summary>
    public interface INodeKeyStore
    {
        /// <summary>
        /// Creates a new key with export disabled, in the TPM when one is present, else in the software key storage.
        /// </summary>
        /// <param name="name">The name of the key; a key of this name must not exist yet.</param>
        /// <returns>The key, or null when Windows could not create it.</returns>
        INodeKey? Create(string? name);

        /// <summary>
        /// Deletes a key from whichever storage holds it.
        /// </summary>
        /// <param name="name">The name of the key.</param>
        /// <returns>true when no key of this name is left.</returns>
        bool Delete(string? name);

        /// <summary>
        /// Opens an existing key.
        /// </summary>
        /// <param name="name">The name of the key.</param>
        /// <returns>The key, or null when there is none of this name or it cannot be opened.</returns>
        INodeKey? Open(string? name);
    }
}
