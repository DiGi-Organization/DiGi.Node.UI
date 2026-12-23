using System;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI.Classes
{
    /// <summary>
    /// A Windows Job Object. Every process in it ends when this object is disposed or the tray ends, however that happens.
    /// </summary>
    internal sealed class NodeJobObject : IDisposable
    {
        private readonly SafeNativeHandle safeNativeHandle;
        private readonly SafeNativeHandle? safeNativeHandle_Port;
        private bool isMemoryLimitHit;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobObject"/> class.
        /// </summary>
        /// <param name="safeNativeHandle">The job.</param>
        /// <param name="safeNativeHandle_Port">The completion port the job reports to, or null.</param>
        public NodeJobObject(SafeNativeHandle safeNativeHandle, SafeNativeHandle? safeNativeHandle_Port)
        {
            this.safeNativeHandle = safeNativeHandle;
            this.safeNativeHandle_Port = safeNativeHandle_Port;
        }

        /// <summary>
        /// Gets the number of processes that run in the job now. When Windows does not say, it counts as many: nobody may take the job for ended then.
        /// </summary>
        public int ActiveProcesses => Accounting(out bool isKnown).ActiveProcesses is uint count && isKnown ? (int)count : int.MaxValue;

        /// <summary>
        /// Gets the processor time of all processes of the job so far, in seconds.
        /// </summary>
        public double CpuSeconds
        {
            get
            {
                NativeMethods.BasicAccounting basicAccounting = Accounting(out _);
                return TimeSpan.FromTicks(basicAccounting.TotalUserTime + basicAccounting.TotalKernelTime).TotalSeconds;
            }
        }

        /// <summary>
        /// Gets the highest memory of the whole job so far in MiB.
        /// </summary>
        public unsafe int PeakMemoryMiB
        {
            get
            {
                NativeMethods.ExtendedLimits extendedLimits = default;
                NativeMethods.QueryInformationJobObject(safeNativeHandle, NativeMethods.JobExtendedLimits, &extendedLimits, (uint)sizeof(NativeMethods.ExtendedLimits), 0);
                return (int)(extendedLimits.PeakJobMemoryUsed / (1024 * 1024));
            }
        }

        /// <summary>
        /// Puts a process into the job.
        /// </summary>
        /// <param name="safeNativeHandle_Process">The process.</param>
        /// <returns>True on success.</returns>
        public bool TryAssign(SafeNativeHandle safeNativeHandle_Process)
        {
            return NativeMethods.AssignProcessToJobObject(safeNativeHandle, safeNativeHandle_Process) != 0;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            safeNativeHandle.Dispose();
            safeNativeHandle_Port?.Dispose();
        }

        /// <summary>
        /// Gets whether Windows reported so far that the job reached its memory limit. It takes the waiting messages, so it is asked regularly by one caller.
        /// </summary>
        /// <returns>True once the limit was reached.</returns>
        public bool IsMemoryLimitHit()
        {
            while (safeNativeHandle_Port is not null && NativeMethods.GetQueuedCompletionStatus(safeNativeHandle_Port, out uint message, out _, out _, 0) != 0)
            {
                isMemoryLimitHit |= message is NativeMethods.JobMessageJobMemoryLimit or NativeMethods.JobMessageProcessMemoryLimit;
            }

            return isMemoryLimitHit;
        }

        /// <summary>
        /// Ends every process of the job.
        /// </summary>
        public void Terminate()
        {
            NativeMethods.TerminateJobObject(safeNativeHandle, 1);
        }

        /// <summary>
        /// Sets the hard limit of the processor share. It counts at once, also for running processes.
        /// </summary>
        /// <param name="cpuPercent">The share of the whole machine, 1 to 100.</param>
        /// <returns>True on success.</returns>
        public unsafe bool TrySetCpuPercent(int cpuPercent)
        {
            // In hundredths of a percent.
            NativeMethods.CpuRate cpuRate = new() { Flags = NativeMethods.JobCpuRateEnable | NativeMethods.JobCpuRateHardCap, Rate = (uint)Math.Clamp(cpuPercent, 1, 100) * 100 };
            return NativeMethods.SetInformationJobObject(safeNativeHandle, NativeMethods.JobCpuRateControl, &cpuRate, (uint)sizeof(NativeMethods.CpuRate)) != 0;
        }

        /// <summary>
        /// Sets the limits that Windows keeps in one structure; each call replaces all of them.
        /// </summary>
        /// <param name="memoryMiB">The memory of the whole job in MiB, or null for no limit.</param>
        /// <param name="processes">The highest number of processes at once, or null for no limit.</param>
        /// <param name="priorityClass">The priority class of every process, or null for no limit.</param>
        /// <returns>True on success.</returns>
        public unsafe bool TrySetLimits(long? memoryMiB, int? processes, uint? priorityClass)
        {
            NativeMethods.ExtendedLimits extendedLimits = new() { LimitFlags = NativeMethods.JobLimitKillOnClose };
            if (memoryMiB is long memoryMiB_Value)
            {
                extendedLimits.LimitFlags |= NativeMethods.JobLimitJobMemory;
                extendedLimits.JobMemoryLimit = (nuint)(memoryMiB_Value * 1024 * 1024);
            }

            if (processes is int processes_Value)
            {
                extendedLimits.LimitFlags |= NativeMethods.JobLimitActiveProcess;
                extendedLimits.ActiveProcessLimit = (uint)processes_Value;
            }

            if (priorityClass is uint priorityClass_Value)
            {
                extendedLimits.LimitFlags |= NativeMethods.JobLimitPriorityClass;
                extendedLimits.PriorityClass = priorityClass_Value;
            }

            return NativeMethods.SetInformationJobObject(safeNativeHandle, NativeMethods.JobExtendedLimits, &extendedLimits, (uint)sizeof(NativeMethods.ExtendedLimits)) != 0;
        }

        private unsafe NativeMethods.BasicAccounting Accounting(out bool isKnown)
        {
            NativeMethods.BasicAccounting result = default;
            isKnown = NativeMethods.QueryInformationJobObject(safeNativeHandle, NativeMethods.JobBasicAccounting, &result, (uint)sizeof(NativeMethods.BasicAccounting), 0) != 0;
            return result;
        }
    }
}
