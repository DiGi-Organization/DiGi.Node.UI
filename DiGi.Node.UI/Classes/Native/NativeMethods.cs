using Microsoft.Win32.SafeHandles;
using System;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// The Windows functions and structures the launcher of the worker needs. No logic here.
    /// </summary>
    internal static unsafe partial class NativeMethods
    {
        internal const uint CreateSuspended = 0x4;
        internal const uint CreateUnicodeEnvironment = 0x400;
        internal const uint CreateNoWindow = 0x08000000;
        internal const uint ExtendedStartupInfoPresent = 0x80000;
        internal const uint StartFUseStdHandles = 0x100;

        internal const nuint AttributeHandleList = 0x00020002;
        internal const nuint AttributeSecurityCapabilities = 0x00020009;
        internal const nuint AttributeAllApplicationPackagesPolicy = 0x0002000F;

        internal const uint SecurityGroupEnabled = 0x4;

        internal const uint ErrorAlreadyExists = 0x800700B7;

        // SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX | SEM_NOOPENFILEERRORBOX
        internal const uint ErrorModeNoDialogs = 0x1 | 0x2 | 0x8000;

        internal const int JobBasicAccounting = 1;
        internal const int JobBasicUIRestrictions = 4;
        internal const int JobAssociateCompletionPort = 7;
        internal const int JobExtendedLimits = 9;
        internal const int JobGroupInformationEx = 14;
        internal const int JobCpuRateControl = 15;

        internal const uint JobLimitActiveProcess = 0x8;
        internal const uint JobLimitPriorityClass = 0x20;
        internal const uint JobLimitJobMemory = 0x200;
        internal const uint JobLimitKillOnClose = 0x2000;

        internal const uint JobUIAll = 0xFF;

        internal const uint JobCpuRateEnable = 0x1;
        internal const uint JobCpuRateHardCap = 0x4;

        internal const uint JobMessageProcessMemoryLimit = 9;
        internal const uint JobMessageJobMemoryLimit = 10;

        internal const uint BelowNormalPriorityClass = 0x4000;

        internal const uint TokenQuery = 0x8;

        [LibraryImport("userenv.dll", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int CreateAppContainerProfile(string name, string displayName, string description, nint capabilities, uint capabilityCount, out nint sid);

        [LibraryImport("userenv.dll", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int DeleteAppContainerProfile(string name);

        [LibraryImport("kernelbase.dll", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
        internal static partial int DeriveCapabilitySidsFromName(string name, out nint* groupSids, out uint groupCount, out nint* sids, out uint count);

        [LibraryImport("advapi32.dll")]
        internal static partial nint FreeSid(nint sid);

        [LibraryImport("kernel32.dll")]
        internal static partial nint LocalFree(nint memory);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int InitializeProcThreadAttributeList(nint list, int count, int flags, ref nuint size);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int UpdateProcThreadAttribute(nint list, uint flags, nuint attribute, void* value, nuint size, nint previousValue, nint returnSize);

        [LibraryImport("kernel32.dll")]
        internal static partial void DeleteProcThreadAttributeList(nint list);

        [LibraryImport("kernel32.dll", EntryPoint = "CreateProcessW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int CreateProcess(string application, char* commandLine, nint processAttributes, nint threadAttributes, int inheritHandles, uint flags, char* environment, string currentDirectory, StartupInfoEx* startupInfo, ProcessInformation* processInformation);

        [LibraryImport("kernel32.dll", EntryPoint = "CreateJobObjectW", SetLastError = true)]
        internal static partial SafeNativeHandle CreateJobObject(nint attributes, nint name);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int SetInformationJobObject(SafeNativeHandle job, int informationClass, void* information, uint length);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int QueryInformationJobObject(SafeNativeHandle job, int informationClass, void* information, uint length, nint returnLength);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int AssignProcessToJobObject(SafeNativeHandle job, SafeNativeHandle process);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int TerminateJobObject(SafeNativeHandle job, uint exitCode);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial SafeNativeHandle CreateIoCompletionPort(nint file, nint existingPort, nuint key, uint threads);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int GetQueuedCompletionStatus(SafeNativeHandle port, out uint message, out nuint key, out nint overlapped, uint milliseconds);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int TerminateProcess(SafeNativeHandle process, uint exitCode);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial uint ResumeThread(SafeNativeHandle thread);

        [LibraryImport("kernel32.dll")]
        internal static partial uint WaitForSingleObject(SafeNativeHandle handle, uint milliseconds);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int GetExitCodeProcess(SafeNativeHandle process, out uint exitCode);

        [LibraryImport("kernel32.dll")]
        internal static partial int CloseHandle(nint handle);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial SafeNativeHandle OpenProcess(uint access, int inheritHandle, uint processId);

        [LibraryImport("ntdll.dll")]
        internal static partial int NtQueryInformationProcess(nint process, int informationClass, void* information, uint length, out uint returnLength);

        [LibraryImport("kernel32.dll")]
        internal static partial uint GetErrorMode();

        [LibraryImport("kernel32.dll")]
        internal static partial uint SetErrorMode(uint mode);

        [LibraryImport("kernel32.dll")]
        internal static partial int QueryUnbiasedInterruptTime(out ulong time);

        [LibraryImport("kernel32.dll", EntryPoint = "CreateDirectoryW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int CreateDirectory(string path, SecurityAttributes* attributes);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int GetFileInformationByHandle(SafeFileHandle file, out FileInformation fileInformation);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial int GetLogicalProcessorInformationEx(int relationship, byte* buffer, ref uint length);

        [LibraryImport("advapi32.dll", SetLastError = true)]
        internal static partial int OpenProcessToken(SafeNativeHandle process, uint access, out SafeNativeHandle token);

        [StructLayout(LayoutKind.Sequential)]
        internal struct StartupInfoEx
        {
            public uint Size;
            public nint Reserved, Desktop, Title;
            public uint X, Y, XSize, YSize, XCountChars, YCountChars, FillAttribute, Flags;
            public ushort ShowWindow, Reserved2Size;
            public nint Reserved2, StandardInput, StandardOutput, StandardError, AttributeList;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct ProcessInformation
        {
            public nint Process, Thread;
            public uint ProcessId, ThreadId;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SidAndAttributes
        {
            public nint Sid;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SecurityCapabilities
        {
            public nint AppContainerSid, Capabilities;
            public uint CapabilityCount, Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SecurityAttributes
        {
            public uint Length;
            public nint SecurityDescriptor;
            public int InheritHandle;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct ExtendedLimits
        {
            public long PerProcessUserTimeLimit, PerJobUserTimeLimit;
            public uint LimitFlags;
            public nuint MinimumWorkingSetSize, MaximumWorkingSetSize;
            public uint ActiveProcessLimit;
            public nuint Affinity;
            public uint PriorityClass, SchedulingClass;
            public ulong ReadOperations, WriteOperations, OtherOperations, ReadBytes, WriteBytes, OtherBytes;
            public nuint ProcessMemoryLimit, JobMemoryLimit, PeakProcessMemoryUsed, PeakJobMemoryUsed;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct BasicAccounting
        {
            public long TotalUserTime, TotalKernelTime, ThisPeriodTotalUserTime, ThisPeriodTotalKernelTime;
            public uint TotalPageFaultCount, TotalProcesses, ActiveProcesses, TotalTerminatedProcesses;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct FileInformation
        {
            internal uint Attributes;
            internal fixed uint Times[6];
            internal uint VolumeSerialNumber;
            internal uint SizeHigh;
            internal uint SizeLow;
            internal uint NumberOfLinks;
            internal uint IndexHigh;
            internal uint IndexLow;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct GroupAffinity
        {
            public nuint Mask;
            public ushort Group, Reserved1, Reserved2, Reserved3;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct CompletionPortAssociation
        {
            public nint Key, Port;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct CpuRate
        {
            public uint Flags, Rate;
        }
    }
}
