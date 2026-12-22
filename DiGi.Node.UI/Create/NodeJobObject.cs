using DiGi.Node.UI.Classes;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the Job Object of the budget, which holds every worker: the hard processor limit and the memory backstop (06 §3.2).
        /// </summary>
        /// <param name="cpuPercent">The share of the whole machine all jobs may use together, 1 to 100.</param>
        /// <returns>The job, or null when Windows refuses a limit.</returns>
        internal static NodeJobObject? NodeJobObject(int cpuPercent)
        {
            Classes.NodeJobObject result = new(NativeMethods.CreateJobObject(0, 0), null);
            if (result.TrySetLimits(null, null, null) && result.TrySetCpuPercent(cpuPercent))
            {
                return result;
            }

            Serilog.Modify.Log(new Win32Exception(Marshal.GetLastPInvokeError()), "{Type}: the budget of the jobs could not be set", nameof(Classes.NodeJobObject));
            result.Dispose();
            return null;
        }

        /// <summary>
        /// Creates the Job Object of one job with all of its limits, so that no code of the job ever runs without them.
        /// </summary>
        /// <param name="memoryMiB">The memory limit in MiB.</param>
        /// <param name="processes">The highest number of processes at once.</param>
        /// <param name="nodeCoreGrant">The logical processors of the job.</param>
        /// <returns>The job, or null when Windows refuses a limit.</returns>
        internal static unsafe NodeJobObject? NodeJobObject(int memoryMiB, int processes, NodeCoreGrant nodeCoreGrant)
        {
            SafeNativeHandle safeNativeHandle = NativeMethods.CreateJobObject(0, 0);
            SafeNativeHandle safeNativeHandle_Port = NativeMethods.CreateIoCompletionPort(-1, 0, 0, 1);
            Classes.NodeJobObject result = new(safeNativeHandle, safeNativeHandle_Port);

            NativeMethods.CompletionPortAssociation completionPortAssociation = new() { Port = safeNativeHandle_Port.DangerousGetHandle() };
            NativeMethods.GroupAffinity groupAffinity = new() { Group = nodeCoreGrant.Group, Mask = (nuint)nodeCoreGrant.Mask };
            uint restrictions = NativeMethods.JobUIAll;

            // The UI limits are the only protection of the clipboard (18 §12.1).
            if (NativeMethods.SetInformationJobObject(safeNativeHandle, NativeMethods.JobAssociateCompletionPort, &completionPortAssociation, (uint)sizeof(NativeMethods.CompletionPortAssociation)) != 0
                && result.TrySetLimits(memoryMiB, processes, NativeMethods.BelowNormalPriorityClass)
                && NativeMethods.SetInformationJobObject(safeNativeHandle, NativeMethods.JobGroupInformationEx, &groupAffinity, (uint)sizeof(NativeMethods.GroupAffinity)) != 0
                && NativeMethods.SetInformationJobObject(safeNativeHandle, NativeMethods.JobBasicUIRestrictions, &restrictions, sizeof(uint)) != 0)
            {
                return result;
            }

            Serilog.Modify.Log(new Win32Exception(Marshal.GetLastPInvokeError()), "{Type}: the limits of a job could not be set", nameof(Classes.NodeJobObject));
            result.Dispose();
            return null;
        }
    }
}
