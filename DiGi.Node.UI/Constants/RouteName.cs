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

        /// <summary>
        /// Claims the next job this machine may run (04 §4).
        /// </summary>
        public const string JobClaim = "node/jobs/claim";

        /// <summary>
        /// Says that the worker of a job starts; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobStart = "node/jobs/{0}/start";

        /// <summary>
        /// Reports the progress of a job and renews its lease; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobProgress = "node/jobs/{0}/progress";

        /// <summary>
        /// Delivers the result of a job; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobComplete = "node/jobs/{0}/complete";

        /// <summary>
        /// Reports that a job failed; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobFail = "node/jobs/{0}/fail";

        /// <summary>
        /// Acknowledges a cancellation or reports one made at the machine; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobCanceled = "node/jobs/{0}/canceled";

        /// <summary>
        /// Gives a job back; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobAbandon = "node/jobs/{0}/abandon";

        /// <summary>
        /// Takes an interrupted job back; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobResume = "node/jobs/{0}/resume";

        /// <summary>
        /// Lists the events about this machine after a serial, oldest first; asked with GET (04 §3).
        /// </summary>
        public const string Events = "node/events";

        /// <summary>
        /// Removes this machine from the account, signed by its node key.
        /// </summary>
        public const string SelfRemove = "node/nodes/self/remove";
    }
}
