using DiGi.Node.Enums;
using DiGi.Node.UI.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        // The error mode belongs to the whole tray, so only one start at a time changes it.
        private static readonly Lock lock_ErrorMode = new();

        /// <summary>
        /// Creates a process in an AppContainer. It is suspended: nothing of it runs until its limits are set and it is resumed.
        /// </summary>
        /// <param name="path">The program.</param>
        /// <param name="nodeSandboxProfile">The profile of the job.</param>
        /// <param name="nodeCapability">The only capability the process gets.</param>
        /// <param name="nodeSandboxMode">The sandbox, LPAC or a plain AppContainer. Anything else is refused.</param>
        /// <param name="directory">The folder the process may write to, which is also its working folder.</param>
        /// <param name="threads">The number of processors .NET counts with.</param>
        /// <returns>The process, or null when it could not be created.</returns>
        internal static unsafe NodeSandboxProcess? NodeSandboxProcess(string path, NodeSandboxProfile nodeSandboxProfile, NodeCapability nodeCapability, NodeSandboxMode nodeSandboxMode, string directory, int threads)
        {
            if (nodeSandboxMode is not (NodeSandboxMode.AppContainer or NodeSandboxMode.Lpac))
            {
                return null;
            }

            // Windows replaces TEMP and TMP with this folder, so it has to exist (18 §12.1).
            string directory_Temp = Directory.CreateDirectory(Path.Combine(directory, "Packages", nodeSandboxProfile.Name, "AC", "Temp")).FullName;

            string directory_Windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            SortedDictionary<string, string> environment = new(StringComparer.OrdinalIgnoreCase)
            {
                ["SystemRoot"] = directory_Windows,
                ["windir"] = directory_Windows,
                ["SystemDrive"] = directory_Windows[..2],
                ["PATH"] = Environment.SystemDirectory,
                ["TEMP"] = directory_Temp,
                ["TMP"] = directory_Temp,

                // Without it Windows refuses to start a process in a container, with error 203.
                ["LOCALAPPDATA"] = directory,
                ["DOTNET_PROCESSOR_COUNT"] = threads.ToString(CultureInfo.InvariantCulture),

                // No debugger or profiler can attach to a job from outside, and no pipe is opened for one.
                ["DOTNET_EnableDiagnostics"] = "0",
            };

            // Only for a build that uses the installed .NET: LPAC hides the registry in which the worker would look for it. The shipped worker brings its own.
            string directory_DotNet = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
            if (File.Exists(Path.Combine(directory_DotNet, "dotnet.exe")))
            {
                environment["DOTNET_ROOT"] = directory_DotNet;
            }

            string environmentBlock = string.Concat(string.Concat(environment.Select(x => string.Concat(x.Key, "=", x.Value, "\0"))), "\0");
            char[] commandLine = string.Concat("\"", path, "\"\0").ToCharArray();

            AnonymousPipeServerStream input = new(PipeDirection.Out, HandleInheritability.Inheritable);
            AnonymousPipeServerStream output = new(PipeDirection.In, HandleInheritability.Inheritable);
            AnonymousPipeServerStream error = new(PipeDirection.In, HandleInheritability.Inheritable);

            // Only these three are inherited, whatever else the tray has open.
            nint* handles = stackalloc nint[3] { input.ClientSafePipeHandle.DangerousGetHandle(), output.ClientSafePipeHandle.DangerousGetHandle(), error.ClientSafePipeHandle.DangerousGetHandle() };

            int count = nodeSandboxMode == NodeSandboxMode.Lpac ? 3 : 2;
            nuint size = 0;
            NativeMethods.InitializeProcThreadAttributeList(0, count, 0, ref size);
            nint attributeList = Marshal.AllocHGlobal((nint)size);
            bool isInitialized = false;
            NativeMethods.ProcessInformation processInformation = default;
            bool isCreated = false;
            int errorCode = 0;
            try
            {
                fixed (byte* sid_Capability = nodeCapability.Bytes)
                fixed (char* commandLine_Pointer = commandLine)
                fixed (char* environment_Pointer = environmentBlock)
                {
                    NativeMethods.SidAndAttributes sidAndAttributes = new() { Sid = (nint)sid_Capability, Attributes = NativeMethods.SecurityGroupEnabled };
                    NativeMethods.SecurityCapabilities securityCapabilities = new() { AppContainerSid = nodeSandboxProfile.Sid, Capabilities = (nint)(&sidAndAttributes), CapabilityCount = 1 };

                    // PROCESS_CREATION_ALL_APPLICATION_PACKAGES_OPT_OUT: this makes it LPAC.
                    uint optOut = 1;

                    isInitialized = NativeMethods.InitializeProcThreadAttributeList(attributeList, count, 0, ref size) != 0;
                    if (isInitialized
                        && NativeMethods.UpdateProcThreadAttribute(attributeList, 0, NativeMethods.AttributeHandleList, handles, (nuint)(3 * sizeof(nint)), 0, 0) != 0
                        && NativeMethods.UpdateProcThreadAttribute(attributeList, 0, NativeMethods.AttributeSecurityCapabilities, &securityCapabilities, (nuint)sizeof(NativeMethods.SecurityCapabilities), 0, 0) != 0
                        && (nodeSandboxMode != NodeSandboxMode.Lpac || NativeMethods.UpdateProcThreadAttribute(attributeList, 0, NativeMethods.AttributeAllApplicationPackagesPolicy, &optOut, sizeof(uint), 0, 0) != 0))
                    {
                        NativeMethods.StartupInfoEx startupInfoEx = new()
                        {
                            Size = (uint)sizeof(NativeMethods.StartupInfoEx),
                            Flags = NativeMethods.StartFUseStdHandles,
                            StandardInput = handles[0],
                            StandardOutput = handles[1],
                            StandardError = handles[2],
                            AttributeList = attributeList,
                        };

                        lock (lock_ErrorMode)
                        {
                            // Inherited by the process: without it a program that cannot start shows a dialog and hangs until somebody closes it.
                            uint errorMode = NativeMethods.GetErrorMode();
                            _ = NativeMethods.SetErrorMode(errorMode | NativeMethods.ErrorModeNoDialogs);
                            isCreated = NativeMethods.CreateProcess(
                                path,
                                commandLine_Pointer,
                                0,
                                0,
                                1,
                                NativeMethods.CreateSuspended | NativeMethods.CreateUnicodeEnvironment | NativeMethods.ExtendedStartupInfoPresent | NativeMethods.CreateNoWindow,
                                environment_Pointer,
                                directory,
                                &startupInfoEx,
                                &processInformation) != 0;
                            errorCode = Marshal.GetLastPInvokeError();
                            _ = NativeMethods.SetErrorMode(errorMode);
                        }
                    }
                    else
                    {
                        errorCode = Marshal.GetLastPInvokeError();
                    }
                }
            }
            finally
            {
                if (isInitialized)
                {
                    NativeMethods.DeleteProcThreadAttributeList(attributeList);
                }

                Marshal.FreeHGlobal(attributeList);

                // The ends of the process: only it holds them now, so the pipes close with it.
                input.DisposeLocalCopyOfClientHandle();
                output.DisposeLocalCopyOfClientHandle();
                error.DisposeLocalCopyOfClientHandle();
                if (!isCreated)
                {
                    input.Dispose();
                    output.Dispose();
                    error.Dispose();
                }
            }

            if (!isCreated)
            {
                Serilog.Modify.Log(new Win32Exception(errorCode), "{Type}: the worker could not be started in the sandbox {Sandbox}", nameof(Classes.NodeSandboxProcess), nodeSandboxMode);
                return null;
            }

            return new Classes.NodeSandboxProcess(processInformation.ProcessId, new SafeNativeHandle(processInformation.Process), new SafeNativeHandle(processInformation.Thread), input, output, error);
        }
    }
}
