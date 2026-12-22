using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace DiGi.Node.Canary.Classes
{
    /// <summary>
    /// Tries one thing a sandbox has to stop. The tray compiles this file too and tries the same outside, so a wrong path cannot look like a working sandbox (07 §4.3).
    /// </summary>
    internal static unsafe partial class CanaryProbe
    {
        /// <summary>It worked.</summary>
        internal const string Allowed = "allowed";

        /// <summary>Windows refused it.</summary>
        internal const string Denied = "denied";

        /// <summary>The probe itself did not run, so it says nothing.</summary>
        internal const string Broken = "broken";

        /// <summary>It could not be tried now, because another program was in the way.</summary>
        internal const string Busy = "busy";

        /// <summary>Opens a file for reading: path.</summary>
        internal const string Read = "read";

        /// <summary>Lists a folder: path.</summary>
        internal const string List = "list";

        /// <summary>Creates a file and deletes it: path of a file that does not exist.</summary>
        internal const string Write = "write";

        /// <summary>Opens a key of Windows: name.</summary>
        internal const string Key = "key";

        /// <summary>Opens a connection: address, port.</summary>
        internal const string Connect = "connect";

        /// <summary>Asks for the address of a name: name.</summary>
        internal const string Resolve = "resolve";

        /// <summary>Starts a program: path, arguments.</summary>
        internal const string Start = "start";

        /// <summary>Asks the clipboard for a format nobody uses, so the answer says whether reading is allowed and no content is touched.</summary>
        internal const string Clipboard = "clipboard";

        /// <summary>Reads through a new junction: folder for the junction, target folder, file name.</summary>
        internal const string Junction = "junction";

        /// <summary>Opens an event: name, or full path of the object.</summary>
        internal const string Event = "event";

        /// <summary>Opens a mutex: name, or full path of the object.</summary>
        internal const string Mutex = "mutex";

        /// <summary>Opens a section: name, or full path of the object.</summary>
        internal const string Section = "section";

        private const int AccessDenied = 5;

        // The last of the formats a program keeps for itself.
        private const uint PrivateFormat = 0x02FF;

        private const int Synchronize = 0x00100000;

        private const int SectionRead = 0x4;

        private static readonly TimeSpan timeout = TimeSpan.FromSeconds(5);

        /// <summary>
        /// Runs one probe.
        /// </summary>
        /// <param name="kind">What to try.</param>
        /// <param name="arguments">What to try it with.</param>
        /// <returns>The outcome, and the error code when it was denied.</returns>
        internal static (string Outcome, int Code) Run(string kind, IReadOnlyList<string> arguments)
        {
            try
            {
                switch (kind)
                {
                    case Read:
                        File.OpenRead(arguments[0]).Dispose();
                        return (Allowed, 0);

                    case List:
                        _ = Directory.EnumerateFileSystemEntries(arguments[0]).Any();
                        return (Allowed, 0);

                    case Write:
                        new FileStream(arguments[0], FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose).Dispose();
                        return (Allowed, 0);

                    case Key:
                        CngKey.Open(arguments[0], CngProvider.MicrosoftSoftwareKeyStorageProvider).Dispose();
                        return (Allowed, 0);

                    case Connect:
                        using (CancellationTokenSource cancellationTokenSource = new(timeout))
                        using (Socket socket = new(IPAddress.Parse(arguments[0]).AddressFamily, SocketType.Stream, ProtocolType.Tcp))
                        {
                            socket.ConnectAsync(IPAddress.Parse(arguments[0]), int.Parse(arguments[1], CultureInfo.InvariantCulture), cancellationTokenSource.Token).AsTask().GetAwaiter().GetResult();
                        }

                        return (Allowed, 0);

                    case Resolve:
                        using (CancellationTokenSource cancellationTokenSource = new(timeout))
                        {
                            return Dns.GetHostAddressesAsync(arguments[0], cancellationTokenSource.Token).GetAwaiter().GetResult().Length == 0 ? (Denied, 0) : (Allowed, 0);
                        }

                    case Start:
                        using (Process process = Process.Start(new ProcessStartInfo(arguments[0], arguments[1]) { UseShellExecute = false, CreateNoWindow = true })!)
                        {
                            return (Allowed, 0);
                        }

                    case Clipboard:
                        return RunClipboard();

                    case Junction:
                        return RunJunction(arguments[0], arguments[1], arguments[2]);

                    case Event:
                    case Mutex:
                    case Section:
                        return RunObject(kind, arguments[0]);

                    default:
                        return (Broken, 0);
                }
            }
            catch (SocketException socketException)
            {
                return (Denied, socketException.ErrorCode);
            }
            catch (TypeInitializationException typeInitializationException) when (typeInitializationException.InnerException is SocketException socketException)
            {
                // The network classes of .NET do not even start under LPAC.
                return (Denied, socketException.ErrorCode);
            }
            catch (Win32Exception win32Exception)
            {
                return (Denied, win32Exception.NativeErrorCode);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or CryptographicException or OperationCanceledException)
            {
                return (Denied, exception.HResult);
            }
            catch (Exception exception)
            {
                return (Broken, exception.HResult);
            }
        }

        // The limits of a job object let the clipboard be opened and refuse the data. Opening it fails only while another program has it open.
        private static (string Outcome, int Code) RunClipboard()
        {
            for (int i = 0; i < 20; i++)
            {
                if (OpenClipboard(0) != 0)
                {
                    Marshal.SetLastSystemError(0);
                    nint handle = GetClipboardData(PrivateFormat);
                    int errorCode = Marshal.GetLastPInvokeError();
                    _ = CloseClipboard();
                    return handle == 0 && errorCode == AccessDenied ? (Denied, errorCode) : (Allowed, errorCode);
                }

                Thread.Sleep(50);
            }

            return (Busy, Marshal.GetLastPInvokeError());
        }

        private static (string Outcome, int Code) RunJunction(string directory, string directory_Target, string fileName)
        {
            string path = Path.Combine(directory, string.Concat("junction-", Guid.NewGuid().ToString("N")));
            Directory.CreateDirectory(path);
            try
            {
                byte[] substitute = Encoding.Unicode.GetBytes(string.Concat(@"\??\", directory_Target));
                byte[] print = Encoding.Unicode.GetBytes(directory_Target);
                int length = substitute.Length + 2 + print.Length + 2;

                // REPARSE_DATA_BUFFER of a mount point.
                byte[] buffer = new byte[16 + length];
                BitConverter.TryWriteBytes(buffer.AsSpan(0), 0xA0000003u);
                BitConverter.TryWriteBytes(buffer.AsSpan(4), (ushort)(8 + length));
                BitConverter.TryWriteBytes(buffer.AsSpan(10), (ushort)substitute.Length);
                BitConverter.TryWriteBytes(buffer.AsSpan(12), (ushort)(substitute.Length + 2));
                BitConverter.TryWriteBytes(buffer.AsSpan(14), (ushort)print.Length);
                substitute.CopyTo(buffer, 16);
                print.CopyTo(buffer, 16 + substitute.Length + 2);

                // GENERIC_WRITE, OPEN_EXISTING, FILE_FLAG_BACKUP_SEMANTICS | FILE_FLAG_OPEN_REPARSE_POINT
                nint handle = CreateFile(path, 0x40000000, 0, 0, 3, 0x02200000, 0);
                if (handle == -1)
                {
                    return (Broken, Marshal.GetLastPInvokeError());
                }

                int isSet;
                int errorCode;
                fixed (byte* pointer = buffer)
                {
                    // FSCTL_SET_REPARSE_POINT
                    isSet = DeviceIoControl(handle, 0x000900A4, pointer, (uint)buffer.Length, 0, 0, out _, 0);
                    errorCode = Marshal.GetLastPInvokeError();
                }

                _ = CloseHandle(handle);
                return isSet == 0 ? (Denied, errorCode) : Run(Read, [Path.Combine(path, fileName)]);
            }
            finally
            {
                // The link, never what it leads to.
                Directory.Delete(path);
            }
        }

        private static (string Outcome, int Code) RunObject(string kind, string name)
        {
            nint handle;
            int errorCode = 0;
            if (name.StartsWith('\\'))
            {
                fixed (char* pointer = name)
                {
                    UnicodeString unicodeString = new() { Length = (ushort)(name.Length * sizeof(char)), MaximumLength = (ushort)(name.Length * sizeof(char)), Buffer = (nint)pointer };
                    ObjectAttributes objectAttributes = new() { Length = (uint)sizeof(ObjectAttributes), ObjectName = (nint)(&unicodeString), Attributes = 0x40 };
                    errorCode = kind switch
                    {
                        Event => NtOpenEvent(out handle, Synchronize, &objectAttributes),
                        Mutex => NtOpenMutant(out handle, Synchronize, &objectAttributes),
                        _ => NtOpenSection(out handle, SectionRead, &objectAttributes),
                    };
                }
            }
            else
            {
                handle = kind switch
                {
                    Event => OpenEvent(Synchronize, 0, name),
                    Mutex => OpenMutex(Synchronize, 0, name),
                    _ => OpenFileMapping(SectionRead, 0, name),
                };

                if (handle == 0)
                {
                    errorCode = Marshal.GetLastPInvokeError();
                }
            }

            if (errorCode != 0 || handle == 0)
            {
                return (Denied, errorCode);
            }

            _ = CloseHandle(handle);
            return (Allowed, 0);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct UnicodeString
        {
            public ushort Length;
            public ushort MaximumLength;
            public nint Buffer;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ObjectAttributes
        {
            public uint Length;
            public nint RootDirectory;
            public nint ObjectName;
            public uint Attributes;
            public nint SecurityDescriptor;
            public nint SecurityQualityOfService;
        }

        [LibraryImport("user32.dll", SetLastError = true)]
        private static partial int OpenClipboard(nint window);

        [LibraryImport("user32.dll", SetLastError = true)]
        private static partial nint GetClipboardData(uint format);

        [LibraryImport("user32.dll")]
        private static partial int CloseClipboard();

        [LibraryImport("kernel32.dll")]
        private static partial int CloseHandle(nint handle);

        [LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        private static partial nint CreateFile(string path, uint access, uint share, nint attributes, uint disposition, uint flags, nint template);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        private static partial int DeviceIoControl(nint handle, uint code, byte* input, uint inputLength, nint output, uint outputLength, out uint returned, nint overlapped);

        [LibraryImport("kernel32.dll", EntryPoint = "OpenEventW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        private static partial nint OpenEvent(uint access, int inherit, string name);

        [LibraryImport("kernel32.dll", EntryPoint = "OpenMutexW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        private static partial nint OpenMutex(uint access, int inherit, string name);

        [LibraryImport("kernel32.dll", EntryPoint = "OpenFileMappingW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        private static partial nint OpenFileMapping(uint access, int inherit, string name);

        [LibraryImport("ntdll.dll")]
        private static partial int NtOpenEvent(out nint handle, uint access, ObjectAttributes* objectAttributes);

        [LibraryImport("ntdll.dll")]
        private static partial int NtOpenMutant(out nint handle, uint access, ObjectAttributes* objectAttributes);

        [LibraryImport("ntdll.dll")]
        private static partial int NtOpenSection(out nint handle, uint access, ObjectAttributes* objectAttributes);
    }
}
