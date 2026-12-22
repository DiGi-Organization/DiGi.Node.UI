using DiGi.Node.Classes;
using DiGi.Node.UI.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// What Windows says about this computer (04 §3.1), read without administrator rights and without WMI. A value that cannot be read is null.
    /// </summary>
    public class WindowsNodeMachine : INodeMachine
    {
        private const string PackagesSubKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Component Based Servicing\Packages";

        private const string ProcessorSubKey = @"HARDWARE\DESCRIPTION\System\CentralProcessor\0";

        private const string VersionSubKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";

        // The state of an installed servicing package; a superseded one has 80.
        private const int PackageStateInstalled = 112;

        // The shortest time the processor use is averaged over.
        private const long CpuSampleMilliseconds = 5000;

        private readonly string? dataDirectory;

        private readonly Lock @lock = new();

        private int? cpuPercent;

        private (ulong Idle, ulong Total)? cpuTimes;

        private long cpuTimesAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="WindowsNodeMachine"/> class and takes the first processor sample.
        /// </summary>
        /// <param name="dataDirectory">The data folder of the tray, whose volume's free space is reported; null gives no free space.</param>
        public WindowsNodeMachine(string? dataDirectory)
        {
            this.dataDirectory = dataDirectory;

            cpuTimes = CpuTimes();
            cpuTimesAt = Environment.TickCount64;
        }

        /// <summary>
        /// Gets the physical memory that is free now.
        /// </summary>
        /// <returns>The memory in MiB, or null when Windows does not say.</returns>
        public int? AvailableMemoryMiB()
        {
            return Memory() is MemoryStatus memoryStatus ? Mebibytes(memoryStatus.AvailablePhysical) : null;
        }

        /// <summary>
        /// Gets the processor use of the whole machine, all programs together, averaged since the last value. A call less than 5 seconds after the last sample answers the last value.
        /// </summary>
        /// <returns>The use from 0 to 100, or null when it cannot be read or nothing was averaged yet.</returns>
        public int? CpuPercent()
        {
            lock (@lock)
            {
                long now = Environment.TickCount64;
                if (cpuTimes is not null && now - cpuTimesAt < CpuSampleMilliseconds)
                {
                    return cpuPercent;
                }

                (ulong Idle, ulong Total)? cpuTimes_Now = CpuTimes();

                cpuPercent = null;
                if (cpuTimes is (ulong, ulong) previous && cpuTimes_Now is (ulong, ulong) current && current.Item2 > previous.Item2 && current.Item1 >= previous.Item1)
                {
                    double busy = 1 - ((double)(current.Item1 - previous.Item1) / (current.Item2 - previous.Item2));
                    cpuPercent = (int)Math.Round(Math.Clamp(busy, 0, 1) * 100);
                }

                cpuTimes = cpuTimes_Now;
                cpuTimesAt = now;

                return cpuPercent;
            }
        }

        /// <summary>
        /// Gets the time since the last keyboard or mouse input of the user in this Windows session.
        /// </summary>
        /// <returns>The time, or null when Windows does not say.</returns>
        public TimeSpan? IdleTime()
        {
            LastInput lastInput = new() { Size = (uint)Marshal.SizeOf<LastInput>() };
            if (!GetLastInputInfo(ref lastInput))
            {
                return null;
            }

            // Both counts are milliseconds that wrap after 49 days; the unsigned difference stays right across the wrap.
            return TimeSpan.FromMilliseconds(unchecked((uint)Environment.TickCount - lastInput.Time));
        }

        /// <summary>
        /// Gets the charge of the battery.
        /// </summary>
        /// <returns>The charge from 0 to 100, or null for a computer without a battery or when Windows does not say.</returns>
        public int? BatteryPercent()
        {
            // 255 is "unknown"; anything above 100 is no charge.
            if (!GetSystemPowerStatus(out PowerStatus powerStatus) || HasBattery(powerStatus) != true || powerStatus.BatteryLifePercent > 100)
            {
                return null;
            }

            return powerStatus.BatteryLifePercent;
        }

        /// <summary>
        /// Gets whether the computer runs on battery.
        /// </summary>
        /// <returns>true on battery, false on mains power and for a computer without a battery, or null when Windows does not say.</returns>
        public bool? IsOnBattery()
        {
            if (!GetSystemPowerStatus(out PowerStatus powerStatus))
            {
                return null;
            }

            if (HasBattery(powerStatus) == false)
            {
                return false;
            }

            return powerStatus.LineStatus switch
            {
                0 => true,
                1 => false,
                _ => null
            };
        }

        /// <summary>
        /// Gets the build number of Windows.
        /// </summary>
        /// <returns>The build, or null when it cannot be read.</returns>
        public int? OsBuild()
        {
            return int.TryParse(RegistryValue(VersionSubKey, "CurrentBuildNumber") as string, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? result : null;
        }

        /// <summary>
        /// Gets the time of the last installed Windows quality update.
        /// </summary>
        /// <returns>The time of the installation, or null when it cannot be read.</returns>
        public DateTimeOffset? OsUpdatedAt()
        {
            long newest = 0;
            try
            {
                using RegistryKey registryKey_Machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                using RegistryKey? registryKey_Packages = registryKey_Machine.OpenSubKey(PackagesSubKey);
                if (registryKey_Packages is null)
                {
                    return null;
                }

                foreach (string name in registryKey_Packages.GetSubKeyNames())
                {
                    if (!name.StartsWith("Package_for_RollupFix", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    using RegistryKey? registryKey = registryKey_Packages.OpenSubKey(name);
                    if (registryKey?.GetValue("CurrentState") is int state && state == PackageStateInstalled && registryKey.GetValue("InstallTimeHigh") is int high && registryKey.GetValue("InstallTimeLow") is int low)
                    {
                        long fileTime = ((long)unchecked((uint)high) << 32) | unchecked((uint)low);
                        newest = Math.Max(newest, fileTime);
                    }
                }

                // The day only (04 §3.1): the exact moment of an installation would tell machines apart.
                return newest > 0 ? new DateTimeOffset(DateTime.FromFileTimeUtc(newest).Date, TimeSpan.Zero) : null;
            }
            catch (Exception exception) when (exception is SecurityException or IOException or UnauthorizedAccessException or ArgumentOutOfRangeException)
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the description of the computer. It reads the hardware, so it can take a second.
        /// </summary>
        /// <returns>The description, or null when neither the processor, the memory nor the Windows build can be read.</returns>
        public NodeSpecification? Specification()
        {
            CpuSpecification? cpuSpecification = Cpu();
            int? memoryMiB = Memory() is MemoryStatus memoryStatus ? Mebibytes(memoryStatus.TotalPhysical) : null;
            int? osBuild = OsBuild();

            if (cpuSpecification is null && memoryMiB is null && osBuild is null)
            {
                return null;
            }

            bool? hasBattery = GetSystemPowerStatus(out PowerStatus powerStatus) ? HasBattery(powerStatus) : null;

            // The benchmark runs in the sandbox, which this version does not have.
            return new NodeSpecification(cpuSpecification, memoryMiB, Gpus(), FreeDiskGiB(), OsVersion(osBuild), osBuild, OsUpdatedAt(), Environment.Version.ToString(), hasBattery, null);
        }

        private static CpuSpecification? Cpu()
        {
            string? model = (RegistryValue(ProcessorSubKey, "ProcessorNameString") as string)?.Trim();
            int? baseClockMHz = RegistryValue(ProcessorSubKey, "~MHz") is int value && value > 0 ? value : null;
            (int? physicalCores, int? logicalProcessors) = ProcessorCounts();

            if (string.IsNullOrEmpty(model) && baseClockMHz is null && logicalProcessors is null)
            {
                return null;
            }

            return new CpuSpecification(string.IsNullOrEmpty(model) ? null : model, physicalCores, logicalProcessors, baseClockMHz);
        }

        private static (ulong Idle, ulong Total)? CpuTimes()
        {
            // The kernel time includes the idle time.
            return GetSystemTimes(out ulong idle, out ulong kernel, out ulong user) ? (idle, kernel + user) : null;
        }

        private static bool? HasBattery(PowerStatus powerStatus)
        {
            // 255: unknown; bit 128: no system battery.
            if (powerStatus.BatteryFlag == 255)
            {
                return null;
            }

            return (powerStatus.BatteryFlag & 128) == 0;
        }

        private static int Mebibytes(ulong bytes)
        {
            return (int)Math.Min(bytes / (1024 * 1024), int.MaxValue);
        }

        private static MemoryStatus? Memory()
        {
            MemoryStatus memoryStatus = new() { Length = (uint)Marshal.SizeOf<MemoryStatus>() };

            return GlobalMemoryStatusEx(ref memoryStatus) ? memoryStatus : null;
        }

        private static string? OsVersion(int? osBuild)
        {
            if (RegistryValue(VersionSubKey, "ProductName") is not string productName || string.IsNullOrWhiteSpace(productName))
            {
                return null;
            }

            // The registry of Windows 11 still names the product Windows 10; the build says which one it is.
            if (osBuild >= Constants.WindowsVersion.Windows11Build)
            {
                productName = productName.Replace("Windows 10", "Windows 11", StringComparison.Ordinal);
            }

            List<string> parts = [productName];
            if (RegistryValue(VersionSubKey, "DisplayVersion") is string displayVersion && !string.IsNullOrWhiteSpace(displayVersion))
            {
                parts.Add(displayVersion);
            }

            if (osBuild is int build)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "({0})", build));
            }

            return string.Join(' ', parts);
        }

        // Physical cores and logical processors of all processor groups.
        private static (int? PhysicalCores, int? LogicalProcessors) ProcessorCounts()
        {
            const int relationProcessorCore = 0;

            uint length = 0;
            GetLogicalProcessorInformationEx(relationProcessorCore, IntPtr.Zero, ref length);
            if (length == 0)
            {
                return (null, null);
            }

            IntPtr buffer = Marshal.AllocHGlobal((int)length);
            try
            {
                if (!GetLogicalProcessorInformationEx(relationProcessorCore, buffer, ref length))
                {
                    return (null, null);
                }

                // One record per core: Relationship (4), Size (4), Flags (1), EfficiencyClass (1), Reserved (20),
                // GroupCount (2), then one GROUP_AFFINITY per group: Mask (pointer size), Group (2), Reserved (6).
                const int offset_Size = 4;
                const int offset_GroupCount = 30;
                const int offset_GroupMask = 32;
                int size_GroupAffinity = IntPtr.Size + 8;

                int physicalCores = 0;
                int logicalProcessors = 0;

                int offset = 0;
                while (offset < length)
                {
                    int size = Marshal.ReadInt32(buffer, offset + offset_Size);
                    if (size <= 0)
                    {
                        break;
                    }

                    int groupCount = Marshal.ReadInt16(buffer, offset + offset_GroupCount);
                    for (int i = 0; i < groupCount; i++)
                    {
                        IntPtr mask = Marshal.ReadIntPtr(buffer, offset + offset_GroupMask + (i * size_GroupAffinity));
                        logicalProcessors += BitOperations.PopCount(unchecked((ulong)mask.ToInt64()));
                    }

                    physicalCores++;
                    offset += size;
                }

                return (physicalCores > 0 ? physicalCores : null, logicalProcessors > 0 ? logicalProcessors : null);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        private static object? RegistryValue(string subKey, string name)
        {
            try
            {
                using RegistryKey registryKey_Machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                using RegistryKey? registryKey = registryKey_Machine.OpenSubKey(subKey);

                return registryKey?.GetValue(name);
            }
            catch (Exception exception) when (exception is SecurityException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }

        private static string Vendor(uint vendorId)
        {
            return vendorId switch
            {
                0x10DE => "NVIDIA",
                0x1002 or 0x1022 => "AMD",
                0x8086 => "Intel",
                0x1414 => "Microsoft",
                0x5143 or 0x4D4F4351 => "Qualcomm",
                _ => string.Format(CultureInfo.InvariantCulture, "0x{0:X4}", vendorId)
            };
        }

        // Whether a Direct3D 12 device of feature level 11_0 can be made on the adapter; none is made.
        private static bool? Direct3D12(IntPtr adapter)
        {
            const int featureLevel_11_0 = 0xb000;

            try
            {
                Guid guid = new("189819f1-1db6-4b57-be54-1821339b85f7");

                return D3D12CreateDevice(adapter, featureLevel_11_0, ref guid, IntPtr.Zero) >= 0;
            }
            catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException or SEHException)
            {
                return null;
            }
        }

        // The graphics adapters of DXGI without the software ones, in a fixed order so that the specification does not change with the order Windows lists them in.
        private static List<GpuSpecification>? Gpus()
        {
            const int enumAdapters1Slot = 12;
            const int getDesc1Slot = 10;
            const uint adapterFlagSoftware = 2;

            IntPtr factory = IntPtr.Zero;
            try
            {
                Guid guid = new("770aae78-f26f-4dba-a829-253c83d1b387");
                if (CreateDXGIFactory1(ref guid, out factory) < 0 || factory == IntPtr.Zero)
                {
                    return null;
                }

                EnumAdapters1 enumAdapters1 = Method<EnumAdapters1>(factory, enumAdapters1Slot);

                List<GpuSpecification> result = [];
                for (uint index = 0; enumAdapters1(factory, index, out IntPtr adapter) >= 0 && adapter != IntPtr.Zero; index++)
                {
                    try
                    {
                        if (Method<GetDesc1>(adapter, getDesc1Slot)(adapter, out AdapterDescription adapterDescription) < 0 || (adapterDescription.Flags & adapterFlagSoftware) != 0)
                        {
                            continue;
                        }

                        // A driver that hides its memory answers 0.
                        ulong dedicatedVideoMemory = adapterDescription.DedicatedVideoMemory;
                        int? dedicatedMemoryMiB = dedicatedVideoMemory == 0 ? null : Mebibytes(dedicatedVideoMemory);

                        result.Add(new GpuSpecification(adapterDescription.Description?.Trim(), Vendor(adapterDescription.VendorId), dedicatedMemoryMiB, Direct3D12(adapter)));
                    }
                    finally
                    {
                        Marshal.Release(adapter);
                    }
                }

                return [.. result.OrderByDescending(x => x.DedicatedMemoryMiB ?? 0).ThenBy(x => x.Name, StringComparer.Ordinal)];
            }
            catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException or SEHException)
            {
                return null;
            }
            finally
            {
                if (factory != IntPtr.Zero)
                {
                    Marshal.Release(factory);
                }
            }
        }

        // A method of a COM object, taken from its table of methods.
        private static T Method<T>(IntPtr instance, int slot)
            where T : Delegate
        {
            return Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), slot * IntPtr.Size));
        }

        [DllImport("dxgi.dll")]
        private static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr factory);

        [DllImport("d3d12.dll")]
        private static extern int D3D12CreateDevice(IntPtr adapter, int minimumFeatureLevel, ref Guid riid, IntPtr device);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetLastInputInfo(ref LastInput lastInput);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetLogicalProcessorInformationEx(int relationshipType, IntPtr buffer, ref uint returnedLength);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemPowerStatus(out PowerStatus systemPowerStatus);

        // A FILETIME is two DWORDs, the low one first: the same eight bytes as a little-endian ulong.
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out ulong idleTime, out ulong kernelTime, out ulong userTime);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatus buffer);

        private int? FreeDiskGiB()
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                return null;
            }

            try
            {
                string? root = Path.GetPathRoot(Path.GetFullPath(dataDirectory));
                if (string.IsNullOrWhiteSpace(root))
                {
                    return null;
                }

                return (int)Math.Min(new DriveInfo(root).AvailableFreeSpace / (1024L * 1024 * 1024), int.MaxValue);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or SecurityException)
            {
                return null;
            }
        }

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumAdapters1(IntPtr factory, uint index, out IntPtr adapter);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetDesc1(IntPtr adapter, out AdapterDescription adapterDescription);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct AdapterDescription
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string Description;
            public uint VendorId;
            public uint DeviceId;
            public uint SubSysId;
            public uint Revision;
            public UIntPtr DedicatedVideoMemory;
            public UIntPtr DedicatedSystemMemory;
            public UIntPtr SharedSystemMemory;
            public long AdapterLuid;
            public uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LastInput
        {
            public uint Size;
            public uint Time;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MemoryStatus
        {
            public uint Length;
            public uint MemoryLoad;
            public ulong TotalPhysical;
            public ulong AvailablePhysical;
            public ulong TotalPageFile;
            public ulong AvailablePageFile;
            public ulong TotalVirtual;
            public ulong AvailableVirtual;
            public ulong AvailableExtendedVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PowerStatus
        {
            public byte LineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public uint BatteryLifeTime;
            public uint BatteryFullLifeTime;
        }
    }
}
