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
        /// The first wait after a failed request while a job is held (08 §3).
        /// </summary>
        public static readonly TimeSpan FirstHeldRetry = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The longest wait between attempts while a job is held.
        /// </summary>
        public static readonly TimeSpan LongestHeldRetry = TimeSpan.FromSeconds(60);

        /// <summary>
        /// The longest wait a <c>Retry-After</c> of the server is followed for.
        /// </summary>
        public static readonly TimeSpan LongestRetryAfter = TimeSpan.FromHours(1);

        /// <summary>
        /// How early a timer of Windows may end a wait. A wait with no more than this left is over: otherwise whoever woke up early waits a whole second more.
        /// </summary>
        public static readonly TimeSpan TimerTolerance = TimeSpan.FromMilliseconds(50);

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

        /// <summary>
        /// The longest time one request of a job route may take (16 §7, the control channel).
        /// </summary>
        public static readonly TimeSpan JobRequest = TimeSpan.FromSeconds(15);

        /// <summary>
        /// The longest time an <c>abandon</c> before a shutdown, a sleep or an exit is waited for (16 §6.3).
        /// </summary>
        public static readonly TimeSpan Abandon = TimeSpan.FromSeconds(2);

        /// <summary>
        /// The pause between two looks at the jobs and at the conditions of the machine.
        /// </summary>
        public static readonly TimeSpan JobTick = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The shortest time between two progress reports of one job (04 §4).
        /// </summary>
        public static readonly TimeSpan Progress = DiGi.Node.Constants.Duration.Progress;

        /// <summary>
        /// The longest time between two progress reports of one job: the lease renewal (16 §7).
        /// </summary>
        public static readonly TimeSpan LeaseRenewal = TimeSpan.FromSeconds(20);

        /// <summary>
        /// The shortest time between two checkpoints sent for one job (16 §4).
        /// </summary>
        public static readonly TimeSpan Checkpoint = DiGi.Node.Constants.Duration.Checkpoint;

        /// <summary>
        /// The time a canceled job has to stop by itself before it is killed (04 §5).
        /// </summary>
        public static readonly TimeSpan CancelGrace = TimeSpan.FromSeconds(10);

        /// <summary>
        /// The longest time the outputs of a finished step are checked and packed. A job can leave files that take almost no disk and no end of time.
        /// </summary>
        public static readonly TimeSpan Collect = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The age from which the server is asked whether it still has the outputs of a job. It deletes those of an ended job after a day.
        /// </summary>
        public static readonly TimeSpan OutputAge = TimeSpan.FromHours(12);

        /// <summary>
        /// How long uploads that do not come further still keep the computer awake.
        /// </summary>
        public static readonly TimeSpan OutputStall = TimeSpan.FromMinutes(10);

        /// <summary>
        /// How long outputs count as delivered while the end of their job is not accepted; then they are looked at again.
        /// </summary>
        public static readonly TimeSpan OutputRecheck = TimeSpan.FromHours(1);

        /// <summary>
        /// How long less than half of the free memory the settings ask for must last before the newest job is interrupted (06 §3.2).
        /// </summary>
        public static readonly TimeSpan LowMemoryInterrupt = TimeSpan.FromSeconds(60);

        /// <summary>
        /// The age of a turn from which a waiting Windows profile is let in (15 §10).
        /// </summary>
        public static readonly TimeSpan Turn = TimeSpan.FromMinutes(10);

        /// <summary>
        /// How often a waiting Windows profile says again that it waits (15 §10).
        /// </summary>
        public static readonly TimeSpan TurnWaiting = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The first pause after a final transition that was not accepted, doubled with every failure in a row (16 §8.2).
        /// </summary>
        public static readonly TimeSpan FirstOutboxRetry = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The longest pause between two tries of a final transition or of a resume (16 §8.2).
        /// </summary>
        public static readonly TimeSpan LongestOutboxRetry = TimeSpan.FromSeconds(60);

        /// <summary>
        /// How long a refused final transition is kept for diagnostics (16 §6.1).
        /// </summary>
        public static readonly TimeSpan RejectedOutbox = TimeSpan.FromDays(7);

        /// <summary>
        /// How long the window says that a job was resumed.
        /// </summary>
        public static readonly TimeSpan ResumedMessage = TimeSpan.FromSeconds(8);

        /// <summary>
        /// How long one frame of the tray icon shows while a job runs.
        /// </summary>
        public static readonly TimeSpan AnimationFrame = TimeSpan.FromMilliseconds(250);

        /// <summary>
        /// How long the tray waits for the jobs to be given up when the process or the session ends: the <c>abandon</c> and the end of the workers.
        /// </summary>
        public static readonly TimeSpan ShutdownWait = TimeSpan.FromSeconds(5);

        /// <summary>
        /// How long the tray keeps the events about this machine (08 §2).
        /// </summary>
        public static readonly TimeSpan EventRetention = TimeSpan.FromDays(30);

        /// <summary>
        /// How often the tray sweeps its log files while it runs.
        /// </summary>
        public static readonly TimeSpan LogSweep = TimeSpan.FromHours(1);

        /// <summary>
        /// The age of a benchmark from which the computer is measured again (D60).
        /// </summary>
        public static readonly TimeSpan BenchmarkAge = TimeSpan.FromDays(30);

        /// <summary>
        /// How long the computer must have been quiet before it is measured (04 §3.2).
        /// </summary>
        public static readonly TimeSpan BenchmarkQuiet = TimeSpan.FromSeconds(10);

        /// <summary>
        /// The pause after a measurement that failed.
        /// </summary>
        public static readonly TimeSpan BenchmarkRetry = TimeSpan.FromHours(1);

        /// <summary>
        /// The pause of a measurement that found another Windows profile running jobs.
        /// </summary>
        public static readonly TimeSpan BenchmarkTurnRetry = TimeSpan.FromMinutes(1);

        /// <summary>
        /// How long a download or an upload may go without a byte before it counts as broken (16 §8.2). There is no limit for the whole transfer.
        /// </summary>
        public static readonly TimeSpan DownloadStall = TimeSpan.FromSeconds(60);

        /// <summary>
        /// The longest time the end of an upload may take: the server checks the whole content before it answers. Longer than the 100 seconds after which the proxy before the server gives up.
        /// </summary>
        public static readonly TimeSpan ArtifactCommit = TimeSpan.FromMinutes(2);

        /// <summary>
        /// The longest first pause before a broken download goes on.
        /// </summary>
        public static readonly TimeSpan FirstDownloadRetry = TimeSpan.FromSeconds(1);

        /// <summary>
        /// The longest pause before a broken download goes on.
        /// </summary>
        public static readonly TimeSpan LongestDownloadRetry = TimeSpan.FromSeconds(60);

        /// <summary>
        /// How long a package nobody uses stays in the cache (08 §8).
        /// </summary>
        public static readonly TimeSpan PackageAge = TimeSpan.FromDays(30);

        /// <summary>
        /// How long an unfinished download is kept to be continued.
        /// </summary>
        public static readonly TimeSpan PartialAge = TimeSpan.FromDays(7);

        /// <summary>
        /// The pause before the self-check of the sandbox runs again when it could not judge everything, for example without a network.
        /// </summary>
        public static readonly TimeSpan SandboxRetry = TimeSpan.FromMinutes(1);

        /// <summary>
        /// How often the time an offline job has left is shown anew.
        /// </summary>
        public static readonly TimeSpan OfflineRefresh = TimeSpan.FromSeconds(15);

        /// <summary>
        /// The pause before the self-check of the sandbox runs again after it failed.
        /// </summary>
        public static readonly TimeSpan SandboxRecheck = TimeSpan.FromHours(1);

        /// <summary>
        /// The longest time an uninstall tries to tell the server that the machine is gone.
        /// </summary>
        public static readonly TimeSpan UninstallTell = TimeSpan.FromSeconds(10);

        /// <summary>
        /// The time after which the question of an uninstall answers itself with "Remove".
        /// </summary>
        public static readonly TimeSpan UninstallQuestion = TimeSpan.FromSeconds(30);

        /// <summary>
        /// The time by which the question of an uninstall is answered, counted from the start of the uninstall. The installer ends the program after 60 seconds, and the rest is for deleting.
        /// </summary>
        public static readonly TimeSpan UninstallLimit = TimeSpan.FromSeconds(45);

        /// <summary>
        /// The pause between two looks for an update (09 §5). Up to a tenth is added at random, so that the machines do not all ask at once.
        /// </summary>
        public static readonly TimeSpan UpdateCheck = TimeSpan.FromHours(4);

        /// <summary>
        /// The first pause after a look for an update that failed, doubled with every failure in a row.
        /// </summary>
        public static readonly TimeSpan FirstUpdateRetry = TimeSpan.FromMinutes(1);

        /// <summary>
        /// The longest pause after a look for an update that failed.
        /// </summary>
        public static readonly TimeSpan LongestUpdateRetry = TimeSpan.FromHours(1);

        /// <summary>
        /// How often the tray looks whether a ready update can be installed by itself.
        /// </summary>
        public static readonly TimeSpan UpdateLook = TimeSpan.FromSeconds(15);

        /// <summary>
        /// The longest time a machine takes no jobs for an update that is not ready, such as after a restart without the server.
        /// </summary>
        public static readonly TimeSpan UpdateWait = TimeSpan.FromMinutes(10);

        /// <summary>
        /// The longest time an update waits for the server to hear that this machine updates.
        /// </summary>
        public static readonly TimeSpan UpdateTell = TimeSpan.FromSeconds(5);
    }
}
