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
        /// Asks for a token to upload the outputs of a job with; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobDeliver = "node/jobs/{0}/deliver";

        /// <summary>
        /// Downloads an input of a job; <c>{0}</c> is the id of the job, <c>{1}</c> the id of the artifact.
        /// </summary>
        public const string JobArtifact = "node/jobs/{0}/artifacts/{1}";

        /// <summary>
        /// Starts the upload of an output; <c>{0}</c> is the id of the job.
        /// </summary>
        public const string JobArtifactUploads = "node/jobs/{0}/artifacts/uploads";

        /// <summary>
        /// Takes one part of an upload with PUT; <c>{0}</c> is the id of the job, <c>{1}</c> of the upload, <c>{2}</c> the number of the part.
        /// </summary>
        public const string JobArtifactPart = "node/jobs/{0}/artifacts/uploads/{1}/parts/{2}";

        /// <summary>
        /// Ends an upload; <c>{0}</c> is the id of the job, <c>{1}</c> of the upload.
        /// </summary>
        public const string JobArtifactCommit = "node/jobs/{0}/artifacts/uploads/{1}/commit";

        /// <summary>
        /// Lists the events about this machine after a serial, oldest first; asked with GET (04 §3).
        /// </summary>
        public const string Events = "node/events";

        /// <summary>
        /// Removes this machine from the account, signed by its node key.
        /// </summary>
        public const string SelfRemove = "node/nodes/self/remove";

        /// <summary>
        /// The ZIP of a package this machine has a job of, followed by its SHA-256.
        /// </summary>
        public const string Package = "node/packages/";

        /// <summary>
        /// The end of the route of the signed manifest, after <see cref="Package"/> and the SHA-256 of the ZIP.
        /// </summary>
        public const string PackageManifest = "/manifest";
    }
}
