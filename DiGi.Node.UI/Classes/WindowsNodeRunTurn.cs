using DiGi.Node.UI.Constants;
using DiGi.Node.UI.Interfaces;
using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The turn of the Windows profiles of one computer (15 §10): a mutex the running profile holds and an event a waiting profile sets, both open to any signed-in account.
    /// <para>A mutex belongs to a thread, so one thread of its own holds it. A mutex whose holder ended without releasing it is taken over. While this profile waits, the event is set again every 30 seconds and the turn is taken as soon as it is free.</para>
    /// </summary>
    public class WindowsNodeRunTurn : INodeRunTurn
    {
        private readonly AutoResetEvent autoResetEvent_Command = new(false);

        private readonly AutoResetEvent autoResetEvent_Done = new(false);

        private readonly string eventName;

        private readonly Lock @lock = new();

        private readonly string mutexName;

        private EventWaitHandle? eventWaitHandle;

        private volatile bool isDisposed;

        private volatile bool isHeld;

        private volatile bool isWanted;

        private Mutex? mutex;

        private Thread? thread;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeRunTurn"/> class. Nothing is opened before the first <see cref="TryTake"/>.
        /// </summary>
        /// <param name="mutexName">The name of the mutex, or null for <see cref="ObjectName.Run"/>.</param>
        /// <param name="eventName">The name of the event, or null for <see cref="ObjectName.RunWaiting"/>.</param>
        public WindowsNodeRunTurn(string? mutexName = null, string? eventName = null)
        {
            this.mutexName = mutexName ?? ObjectName.Run;
            this.eventName = eventName ?? ObjectName.RunWaiting;
        }

        /// <inheritdoc/>
        public bool IsHeld => isHeld;

        /// <inheritdoc/>
        public bool IsRequested
        {
            get
            {
                lock (@lock)
                {
                    return !isDisposed && isHeld && eventWaitHandle?.WaitOne(0) == true;
                }
            }
        }

        /// <summary>
        /// Gives the turn up and ends the thread.
        /// </summary>
        public void Dispose()
        {
            lock (@lock)
            {
                if (isDisposed)
                {
                    return;
                }

                isDisposed = true;
                isWanted = false;
                autoResetEvent_Command.Set();

                if (thread?.Join(TimeSpan.FromSeconds(5)) != false)
                {
                    mutex?.Dispose();
                    eventWaitHandle?.Dispose();
                    autoResetEvent_Command.Dispose();
                    autoResetEvent_Done.Dispose();
                }
            }

            GC.SuppressFinalize(this);
        }

        /// <inheritdoc/>
        public void Release()
        {
            lock (@lock)
            {
                if (isDisposed || thread is null || (!isWanted && !isHeld))
                {
                    return;
                }

                isWanted = false;
                Send();
            }
        }

        /// <inheritdoc/>
        public bool TryTake()
        {
            lock (@lock)
            {
                if (isDisposed || !Open())
                {
                    return false;
                }

                isWanted = true;
                Send();

                return isHeld;
            }
        }

        // Taken after a wait or at once: this profile does not wait anymore.
        private void Acquired()
        {
            isHeld = true;
            eventWaitHandle!.Reset();
        }

        private void Loop()
        {
            try
            {
                while (!isDisposed)
                {
                    bool isWaiting = isWanted && !isHeld;
                    WaitHandle[] waitHandles = isWaiting ? [autoResetEvent_Command, mutex!] : [autoResetEvent_Command];

                    int index;
                    try
                    {
                        index = WaitHandle.WaitAny(waitHandles, isWaiting ? Timing.TurnWaiting : System.Threading.Timeout.InfiniteTimeSpan);
                    }
                    catch (AbandonedMutexException abandonedMutexException)
                    {
                        index = abandonedMutexException.MutexIndex;
                    }

                    if (index == WaitHandle.WaitTimeout)
                    {
                        eventWaitHandle!.Set();
                        continue;
                    }

                    if (index == 1)
                    {
                        Acquired();
                        continue;
                    }

                    if (isDisposed)
                    {
                        break;
                    }

                    if (!isWanted)
                    {
                        if (isHeld)
                        {
                            isHeld = false;
                            mutex!.ReleaseMutex();
                        }
                        else
                        {
                            eventWaitHandle!.Reset();
                        }
                    }
                    else if (!isHeld)
                    {
                        bool isTaken;
                        try
                        {
                            isTaken = mutex!.WaitOne(0);
                        }
                        catch (AbandonedMutexException)
                        {
                            isTaken = true;
                        }

                        if (isTaken)
                        {
                            Acquired();
                        }
                        else
                        {
                            eventWaitHandle!.Set();
                        }
                    }

                    autoResetEvent_Done.Set();
                }
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "{Type}: the run turn failed", nameof(WindowsNodeRunTurn));
            }
            finally
            {
                if (isHeld)
                {
                    isHeld = false;
                    mutex?.ReleaseMutex();
                }
            }
        }

        // Opens what exists, or creates it open to every signed-in account: another profile runs as another account.
        private bool Open()
        {
            if (thread is not null)
            {
                return thread.IsAlive;
            }

            try
            {
                SecurityIdentifier securityIdentifier_Users = new(WellKnownSidType.AuthenticatedUserSid, null);
                SecurityIdentifier securityIdentifier_Current = WindowsIdentity.GetCurrent().User!;

                const MutexRights mutexRights = MutexRights.Synchronize | MutexRights.Modify;
                if (!MutexAcl.TryOpenExisting(mutexName, mutexRights, out Mutex? mutex_Temp))
                {
                    MutexSecurity mutexSecurity = new();
                    mutexSecurity.AddAccessRule(new MutexAccessRule(securityIdentifier_Current, MutexRights.FullControl, AccessControlType.Allow));
                    mutexSecurity.AddAccessRule(new MutexAccessRule(securityIdentifier_Users, mutexRights, AccessControlType.Allow));

                    try
                    {
                        mutex_Temp = MutexAcl.Create(false, mutexName, out _, mutexSecurity);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Another account created it in between.
                        mutex_Temp = MutexAcl.OpenExisting(mutexName, mutexRights);
                    }
                }

                const EventWaitHandleRights eventWaitHandleRights = EventWaitHandleRights.Synchronize | EventWaitHandleRights.Modify;
                if (!EventWaitHandleAcl.TryOpenExisting(eventName, eventWaitHandleRights, out EventWaitHandle? eventWaitHandle_Temp))
                {
                    EventWaitHandleSecurity eventWaitHandleSecurity = new();
                    eventWaitHandleSecurity.AddAccessRule(new EventWaitHandleAccessRule(securityIdentifier_Current, EventWaitHandleRights.FullControl, AccessControlType.Allow));
                    eventWaitHandleSecurity.AddAccessRule(new EventWaitHandleAccessRule(securityIdentifier_Users, eventWaitHandleRights, AccessControlType.Allow));

                    try
                    {
                        eventWaitHandle_Temp = EventWaitHandleAcl.Create(false, EventResetMode.ManualReset, eventName, out _, eventWaitHandleSecurity);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        eventWaitHandle_Temp = EventWaitHandleAcl.OpenExisting(eventName, eventWaitHandleRights);
                    }
                }

                mutex = mutex_Temp;
                eventWaitHandle = eventWaitHandle_Temp;
            }
            catch (Exception exception) when (exception is UnauthorizedAccessException or System.IO.IOException or WaitHandleCannotBeOpenedException)
            {
                Serilog.Modify.Log(exception, "{Type}: the objects of the run turn could not be opened", nameof(WindowsNodeRunTurn));
                return false;
            }

            thread = new Thread(Loop) { IsBackground = true, Name = nameof(WindowsNodeRunTurn) };
            thread.Start();

            return true;
        }

        private void Send()
        {
            autoResetEvent_Command.Set();

            if (!autoResetEvent_Done.WaitOne(TimeSpan.FromSeconds(5)))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the thread of the run turn did not answer", nameof(WindowsNodeRunTurn));
            }
        }
    }
}
