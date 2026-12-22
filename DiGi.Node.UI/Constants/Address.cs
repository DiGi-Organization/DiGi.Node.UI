namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The web addresses the tray application opens.
    /// </summary>
    public static class Address
    {
        /// <summary>
        /// The page that lists the machines of the signed-in user.
        /// </summary>
        public const string Nodes = DiGi.Node.Constants.Default.PairingVerificationUri + "/settings/nodes";

        /// <summary>
        /// The path of the pairing page of the web application.
        /// </summary>
        public const string PairingPath = "/settings/nodes/pair";
    }
}
