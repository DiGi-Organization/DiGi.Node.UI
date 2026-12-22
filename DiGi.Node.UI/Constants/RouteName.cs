namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The routes of the node web API the tray calls, relative to the base address (04 §2).
    /// </summary>
    public static class RouteName
    {
        /// <summary>
        /// Reports the state of the machine and takes the answer back (04 §3).
        /// </summary>
        public const string Heartbeat = "node/heartbeat";

        /// <summary>
        /// Starts a pairing.
        /// </summary>
        public const string Pairing = "node/pairings";

        /// <summary>
        /// Polls for the result of a pairing.
        /// </summary>
        public const string PairingToken = "node/pairings/token";

        /// <summary>
        /// Asks for a challenge to sign.
        /// </summary>
        public const string SessionChallenge = "node/session/challenge";

        /// <summary>
        /// Opens a session.
        /// </summary>
        public const string Session = "node/session";

        /// <summary>
        /// Registers a new node key as pending.
        /// </summary>
        public const string KeyRotation = "node/key/rotate";

        /// <summary>
        /// Confirms the pending node key.
        /// </summary>
        public const string KeyRotationConfirm = "node/key/rotate/confirm";
    }
}
