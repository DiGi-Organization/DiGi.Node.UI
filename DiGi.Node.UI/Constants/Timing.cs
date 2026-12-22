using System;

namespace DiGi.Node.UI.Constants
{
    /// <summary>
    /// The periods and counts of the connection of the tray to the server.
    /// </summary>
    public static class Timing
    {
        /// <summary>
        /// The age of a session token from which a new one is asked for (04 §2.5).
        /// </summary>
        public static readonly TimeSpan SessionRenewal = TimeSpan.FromMinutes(12);

        /// <summary>
        /// The age of a node key from which it is rotated, one day before the server refuses it (04 §2.1 rule 6).
        /// </summary>
        public static readonly TimeSpan KeyRotationDue = DiGi.Node.Constants.Duration.KeyRotation - TimeSpan.FromDays(1);

        /// <summary>
        /// The number of refused sessions in a row, each with a fresh challenge, after which the machine counts as removed.
        /// </summary>
        public const int RefusalsBeforeRefused = 3;

        /// <summary>
        /// The pause between two tries of a refused machine.
        /// </summary>
        public static readonly TimeSpan RefusedRetry = TimeSpan.FromHours(1);

        /// <summary>
        /// The first pause after a failed session, doubled with every failure in a row.
        /// </summary>
        public static readonly TimeSpan FirstRetry = TimeSpan.FromSeconds(5);

        /// <summary>
        /// The longest pause between two tries of an offline machine.
        /// </summary>
        public static readonly TimeSpan LongestRetry = TimeSpan.FromMinutes(5);

        /// <summary>
        /// The longest wait a <c>Retry-After</c> of the server is followed for.
        /// </summary>
        public static readonly TimeSpan LongestRetryAfter = TimeSpan.FromHours(1);

        /// <summary>
        /// The pause between two rounds of the background loop.
        /// </summary>
        public static readonly TimeSpan Loop = TimeSpan.FromMinutes(1);

        /// <summary>
        /// The first pause after a failed key rotation, doubled with every failure in a row.
        /// </summary>
        public static readonly TimeSpan FirstRotationRetry = TimeSpan.FromMinutes(5);

        /// <summary>
        /// The longest pause between two tries of a key rotation.
        /// </summary>
        public static readonly TimeSpan LongestRotationRetry = TimeSpan.FromHours(1);

        /// <summary>
        /// The longest pause between two polls of a pairing that gets no usable answer; short, because a lost answer is repeated only for two minutes (04 §2.1 rule 4).
        /// </summary>
        public static readonly TimeSpan LongestPairingRetry = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The longest time one request may take, its answer included.
        /// </summary>
        public static readonly TimeSpan Request = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The long-poll hold assumed until the server has answered once (04 §3.3).
        /// </summary>
        public const int FirstMaxWaitSeconds = 10;

        /// <summary>
        /// How often the local activity is looked at while a heartbeat is held.
        /// </summary>
        public static readonly TimeSpan ActivityWatch = TimeSpan.FromSeconds(3);

        /// <summary>
        /// The age from which the machine specification is collected again (04 §3.1).
        /// </summary>
        public static readonly TimeSpan SpecificationAge = TimeSpan.FromMinutes(10);

        /// <summary>
        /// A long poll answered sooner than this, or sooner than half of the hold asked, was not held.
        /// </summary>
        public static readonly TimeSpan EarlyAnswer = TimeSpan.FromSeconds(2);

        /// <summary>
        /// The pause after the first long poll that was not held; a second one in a row waits as long as a plain heartbeat.
        /// </summary>
        public static readonly TimeSpan EarlyAnswerPause = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The age of the last Windows quality update from which the tray warns (09 §6.1).
        /// </summary>
        public static readonly TimeSpan WindowsUpdateAge = TimeSpan.FromDays(60);
    }
}
