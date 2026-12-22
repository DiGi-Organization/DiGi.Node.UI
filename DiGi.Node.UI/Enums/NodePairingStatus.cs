namespace DiGi.Node.UI.Enums
{
    /// <summary>
    /// How a pairing ended.
    /// </summary>
    public enum NodePairingStatus
    {
        /// <summary>
        /// The machine is connected to the account.
        /// </summary>
        Paired,

        /// <summary>
        /// The code was not approved in time.
        /// </summary>
        Expired,

        /// <summary>
        /// The pairing could not be started or finished.
        /// </summary>
        Failed
    }
}
