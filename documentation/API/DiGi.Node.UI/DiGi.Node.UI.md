#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI Namespace
### Classes

<a name='DiGi.Node.UI.App'></a>

## App Class

The WPF application of DiGi Node; the tray context owns its lifetime\.

```csharp
public class App : System.Windows.Application
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.Application](https://learn.microsoft.com/en-us/dotnet/api/system.windows.application 'System\.Windows\.Application') → App
### Methods

<a name='DiGi.Node.UI.App.InitializeComponent()'></a>

## App\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

<a name='DiGi.Node.UI.App.Main()'></a>

## App\.Main\(\) Method

Application Entry Point\.

```csharp
public static void Main();
```

<a name='DiGi.Node.UI.App.OnExit(System.Windows.ExitEventArgs)'></a>

## App\.OnExit\(ExitEventArgs\) Method

Ends the work of the tray before the process ends\.

```csharp
protected override void OnExit(System.Windows.ExitEventArgs e);
```
#### Parameters

<a name='DiGi.Node.UI.App.OnExit(System.Windows.ExitEventArgs).e'></a>

`e` [System\.Windows\.ExitEventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.windows.exiteventargs 'System\.Windows\.ExitEventArgs')

The arguments of the exit\.

<a name='DiGi.Node.UI.App.OnStartup(System.Windows.StartupEventArgs)'></a>

## App\.OnStartup\(StartupEventArgs\) Method

Starts the tray: points the log at the data folder, ends at once with a message on a Windows that is not supported \(09 §6\.1\), creates the tray context and shuts down when this start is not the first one of this Windows user\.

```csharp
protected override void OnStartup(System.Windows.StartupEventArgs e);
```
#### Parameters

<a name='DiGi.Node.UI.App.OnStartup(System.Windows.StartupEventArgs).e'></a>

`e` [System\.Windows\.StartupEventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.windows.startupeventargs 'System\.Windows\.StartupEventArgs')

The arguments of the start\.

<a name='DiGi.Node.UI.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.UI.Create.AnimationIcons(System.Drawing.Icon)'></a>

## Create\.AnimationIcons\(Icon\) Method

Creates the frames of the tray icon while a job runs \(08 §2\): the icon fading out and back\.

```csharp
public static System.Collections.Generic.List<System.Drawing.Icon> AnimationIcons(System.Drawing.Icon? icon);
```
#### Parameters

<a name='DiGi.Node.UI.Create.AnimationIcons(System.Drawing.Icon).icon'></a>

`icon` [System\.Drawing\.Icon](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.icon 'System\.Drawing\.Icon')

The icon of the application, or null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Drawing\.Icon](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.icon 'System\.Drawing\.Icon')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The frames, empty without an icon\.

<a name='DiGi.Node.UI.Create.NodeBenchmarkState(string)'></a>

## Create\.NodeBenchmarkState\(string\) Method

Reads benchmark\.json\. A missing file gives null; a file that cannot be read or that is not a JSON object is logged and gives null too, so the computer is measured again\.

```csharp
public static DiGi.Node.UI.Classes.NodeBenchmarkState? NodeBenchmarkState(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeBenchmarkState(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState')  
The last benchmark, or null\.

<a name='DiGi.Node.UI.Create.NodeCapability(string)'></a>

## Create\.NodeCapability\(string\) Method

Derives the security identifier of a capability of our own\. The same name gives the same identifier on every computer\.

```csharp
internal static DiGi.Node.UI.Classes.NodeCapability? NodeCapability(string name);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeCapability(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the capability\.

#### Returns
[NodeCapability](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCapability 'DiGi\.Node\.UI\.Classes\.NodeCapability')  
The capability, or null when Windows refuses the name\.

<a name='DiGi.Node.UI.Create.NodeDataRows()'></a>

## Create\.NodeDataRows\(\) Method

Creates the rows of the table "About this machine's data" \(17 §4\.1\), the same the web shows\. The periods of jobs and of the activity are the defaults of [DiGi\.Node\.Create\.NodeSettingDefinitions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.create.nodesettingdefinitions 'DiGi\.Node\.Create\.NodeSettingDefinitions')\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeDataRow> NodeDataRows();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeDataRow](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDataRow 'DiGi\.Node\.UI\.Classes\.NodeDataRow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The rows, the last one saying what is never collected\.

<a name='DiGi.Node.UI.Create.NodeEventData(string)'></a>

## Create\.NodeEventData\(string\) Method

Reads events\.json\. A missing file gives nothing read yet; a file that cannot be read or that is not a JSON object is logged at Error and gives the same\.

```csharp
public static DiGi.Node.UI.Classes.NodeEventData NodeEventData(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeEventData(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData')  
What was read before; never null\. Its NodeId is empty when nothing was read\.

<a name='DiGi.Node.UI.Create.NodeIdentity(string)'></a>

## Create\.NodeIdentity\(string\) Method

Reads the identity file of a paired machine\. A file that cannot be read or that is not a JSON object is logged at Error and treated as absent\.

```csharp
public static DiGi.Node.UI.Classes.NodeIdentity? NodeIdentity(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeIdentity(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the identity file\.

#### Returns
[NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity')  
The identity, or null when there is no usable file, so the machine is not paired\.

<a name='DiGi.Node.UI.Create.NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.NodeJobResumeResult)'></a>

## Create\.NodeJobClaimResult\(NodeJobClaimResult, NodeJobResumeResult\) Method

Creates a claim from an earlier one and the answer of a `resume`: the new claim id, checkpoint, attempt and job token\. Without an answer it is the claim without its job token, the form that may be written to disk\.

```csharp
public static DiGi.Node.Classes.NodeJobClaimResult? NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult? nodeJobClaimResult, DiGi.Node.Classes.NodeJobResumeResult? nodeJobResumeResult);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.NodeJobResumeResult).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The earlier claim, or null\.

<a name='DiGi.Node.UI.Create.NodeJobClaimResult(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.NodeJobResumeResult).nodeJobResumeResult'></a>

`nodeJobResumeResult` [DiGi\.Node\.Classes\.NodeJobResumeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobresumeresult 'DiGi\.Node\.Classes\.NodeJobResumeResult')

The answer of the resume, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')  
The claim, or null without an earlier one\.

<a name='DiGi.Node.UI.Create.NodeJobObject(int)'></a>

## Create\.NodeJobObject\(int\) Method

Creates the Job Object of the budget, which holds every worker: the hard processor limit and the memory backstop \(06 §3\.2\)\.

```csharp
internal static DiGi.Node.UI.Classes.NodeJobObject? NodeJobObject(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeJobObject(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The share of the whole machine all jobs may use together, 1 to 100\.

#### Returns
[NodeJobObject](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobObject 'DiGi\.Node\.UI\.Classes\.NodeJobObject')  
The job, or null when Windows refuses a limit\.

<a name='DiGi.Node.UI.Create.NodeJobObject(int,int,DiGi.Node.UI.Classes.NodeCoreGrant)'></a>

## Create\.NodeJobObject\(int, int, NodeCoreGrant\) Method

Creates the Job Object of one job with all of its limits, so that no code of the job ever runs without them\.

```csharp
internal static DiGi.Node.UI.Classes.NodeJobObject? NodeJobObject(int memoryMiB, int processes, DiGi.Node.UI.Classes.NodeCoreGrant nodeCoreGrant);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeJobObject(int,int,DiGi.Node.UI.Classes.NodeCoreGrant).memoryMiB'></a>

`memoryMiB` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The memory limit in MiB\.

<a name='DiGi.Node.UI.Create.NodeJobObject(int,int,DiGi.Node.UI.Classes.NodeCoreGrant).processes'></a>

`processes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The highest number of processes at once\.

<a name='DiGi.Node.UI.Create.NodeJobObject(int,int,DiGi.Node.UI.Classes.NodeCoreGrant).nodeCoreGrant'></a>

`nodeCoreGrant` [NodeCoreGrant](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCoreGrant 'DiGi\.Node\.UI\.Classes\.NodeCoreGrant')

The logical processors of the job\.

#### Returns
[NodeJobObject](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobObject 'DiGi\.Node\.UI\.Classes\.NodeJobObject')  
The job, or null when Windows refuses a limit\.

<a name='DiGi.Node.UI.Create.NodeKeyListUpdater(string)'></a>

## Create\.NodeKeyListUpdater\(string\) Method

Creates what keeps the list of server keys \(07 §5\)\.

```csharp
internal static DiGi.Node.UI.Classes.NodeKeyListUpdater NodeKeyListUpdater(string dataDirectory);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeKeyListUpdater(string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

#### Returns
[NodeKeyListUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeKeyListUpdater 'DiGi\.Node\.UI\.Classes\.NodeKeyListUpdater')  
The updater\. The caller disposes it\.

<a name='DiGi.Node.UI.Create.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.DateTimeOffset)'></a>

## Create\.NodeOutboxEntry\(Guid, Guid, NodeWorkerOutcome, DateTimeOffset\) Method

Creates the final transition of a job from how it ended, kept inside the limits of the server \(04 §4\): a result over 1 MiB or a missing one becomes a failure, and the message is cut to 4 KB\.

```csharp
public static DiGi.Node.UI.Classes.NodeOutboxEntry NodeOutboxEntry(System.Guid jobId, System.Guid claimId, DiGi.Node.UI.Classes.NodeWorkerOutcome? nodeWorkerOutcome, System.DateTimeOffset createdAt);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.DateTimeOffset).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Create.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.DateTimeOffset).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that holds it\.

<a name='DiGi.Node.UI.Create.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.DateTimeOffset).nodeWorkerOutcome'></a>

`nodeWorkerOutcome` [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')

How the job ended, or null when its worker said nothing\.

<a name='DiGi.Node.UI.Create.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.DateTimeOffset).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time of the entry\.

#### Returns
[NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')  
The entry to keep in the outbox\.

<a name='DiGi.Node.UI.Create.NodeProcessorCores()'></a>

## Create\.NodeProcessorCores\(\) Method

Reads the physical cores of this computer, of all processor groups\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeProcessorCore> NodeProcessorCores();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeProcessorCore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeProcessorCore 'DiGi\.Node\.UI\.Classes\.NodeProcessorCore')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The cores, or an empty list when Windows does not tell\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int)'></a>

## Create\.NodeSandboxProcess\(string, NodeSandboxProfile, NodeCapability, NodeSandboxMode, string, int\) Method

Creates a process in an AppContainer\. It is suspended: nothing of it runs until its limits are set and it is resumed\.

```csharp
internal static DiGi.Node.UI.Classes.NodeSandboxProcess? NodeSandboxProcess(string path, DiGi.Node.UI.Classes.NodeSandboxProfile nodeSandboxProfile, DiGi.Node.UI.Classes.NodeCapability nodeCapability, DiGi.Node.Enums.NodeSandboxMode nodeSandboxMode, string directory, int threads);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The program\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).nodeSandboxProfile'></a>

`nodeSandboxProfile` [NodeSandboxProfile](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProfile 'DiGi\.Node\.UI\.Classes\.NodeSandboxProfile')

The profile of the job\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).nodeCapability'></a>

`nodeCapability` [NodeCapability](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCapability 'DiGi\.Node\.UI\.Classes\.NodeCapability')

The only capability the process gets\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).nodeSandboxMode'></a>

`nodeSandboxMode` [DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

The sandbox, LPAC or a plain AppContainer\. Anything else is refused\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder the process may write to, which is also its working folder\.

<a name='DiGi.Node.UI.Create.NodeSandboxProcess(string,DiGi.Node.UI.Classes.NodeSandboxProfile,DiGi.Node.UI.Classes.NodeCapability,DiGi.Node.Enums.NodeSandboxMode,string,int).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of processors \.NET counts with\.

#### Returns
[NodeSandboxProcess](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProcess 'DiGi\.Node\.UI\.Classes\.NodeSandboxProcess')  
The process, or null when it could not be created\.

<a name='DiGi.Node.UI.Create.NodeSandboxProfile(string)'></a>

## Create\.NodeSandboxProfile\(string\) Method

Creates a new AppContainer profile without any capability\. One of the same name, left by a tray that crashed, is deleted first: its folder may hold what another run of the job wrote\.

```csharp
internal static DiGi.Node.UI.Classes.NodeSandboxProfile? NodeSandboxProfile(string name);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeSandboxProfile(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the profile, at most 64 characters\.

#### Returns
[NodeSandboxProfile](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProfile 'DiGi\.Node\.UI\.Classes\.NodeSandboxProfile')  
The profile, or null when Windows refuses it\.

<a name='DiGi.Node.UI.Create.NodeSettingOptions(string)'></a>

## Create\.NodeSettingOptions\(string\) Method

Reads the settings file\. A missing file gives the defaults\. A file that cannot be read, that is not a JSON object or that breaks a rule of [NodeSettingErrors\(NodeSettingOptions\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions) 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)') is replaced by the defaults, which share nothing, with an Error in the log\. A setting the file does not name keeps its default\.

```csharp
public static DiGi.Node.UI.Classes.NodeSettingOptions NodeSettingOptions(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeSettingOptions(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the settings file\.

#### Returns
[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')  
The settings to work with; never null\.

<a name='DiGi.Node.UI.Create.NodeStepRequest(string)'></a>

## Create\.NodeStepRequest\(string\) Method

Reads the input of a claimed job as the one of a step\.

```csharp
internal static DiGi.Node.Classes.NodeStepRequest? NodeStepRequest(string? inputJson);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeStepRequest(string).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input as JSON text, or null\.

#### Returns
[DiGi\.Node\.Classes\.NodeStepRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesteprequest 'DiGi\.Node\.Classes\.NodeStepRequest')  
The parameters and inputs of the step, or null when the text is not one\.

<a name='DiGi.Node.UI.Create.NodeTrayData(string)'></a>

## Create\.NodeTrayData\(string\) Method

Reads state\.json\. A missing file gives the empty state; a file that cannot be read or that is not a JSON object is logged at Error and gives the empty state too\.

```csharp
public static DiGi.Node.UI.Classes.NodeTrayData NodeTrayData(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeTrayData(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData')  
What the tray remembers; never null\.

<a name='DiGi.Node.UI.Create.NodeUpdater()'></a>

## Create\.NodeUpdater\(\) Method

Creates what looks for updates\.

```csharp
internal static DiGi.Node.UI.Classes.NodeUpdater? NodeUpdater();
```

#### Returns
[NodeUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdater 'DiGi\.Node\.UI\.Classes\.NodeUpdater')  
The updater, or null when this program was not installed, for example when it was started from a build folder\. The caller disposes it\.

<a name='DiGi.Node.UI.Create.NodeWorkerMessage(string)'></a>

## Create\.NodeWorkerMessage\(string\) Method

Reads a line of the worker\. Job code can write anything there, so every member is checked and every text has a limit\.

```csharp
public static DiGi.Node.UI.Classes.NodeWorkerMessage? NodeWorkerMessage(string? line);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeWorkerMessage(string).line'></a>

`line` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The line, or null\.

#### Returns
[NodeWorkerMessage](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerMessage 'DiGi\.Node\.UI\.Classes\.NodeWorkerMessage')  
The message, or null when the line is not one the worker writes\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__)'></a>

## Create\.NodeWorkerStartLine\(PackageManifest, IReadOnlyDictionary\<string,string\>, string, string, string, IReadOnlyDictionary\<string,IReadOnlyList\<string\>\>\) Method

Creates the line that tells the worker what to run\.

```csharp
public static string? NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest? packageManifest, System.Collections.Generic.IReadOnlyDictionary<string,string>? paths, string? inputJson, string? checkpointJson, string? scratchDirectory, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.IReadOnlyList<string>>? inputPaths=null);
```
#### Parameters

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest of the package\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).paths'></a>

`paths` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The place of each file on this computer, by its path in the manifest\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input of the job as JSON text, or null\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to continue from, or null to start from the beginning\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).scratchDirectory'></a>

`scratchDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder the job may write to\.

<a name='DiGi.Node.UI.Create.NodeWorkerStartLine(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_,string,string,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.IReadOnlyList_string__).inputPaths'></a>

`inputPaths` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The unpacked files of each input of a step by its name, or null for a task\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The line without its end, or null when the package has no entry point or the place of a file is missing\.

<a name='DiGi.Node.UI.Create.ReleaseHttpClient()'></a>

## Create\.ReleaseHttpClient\(\) Method

Creates a client of the release files \(09 §4\), whose base address is the folder with them\.

```csharp
internal static System.Net.Http.HttpClient ReleaseHttpClient();
```

#### Returns
[System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')  
The client\. The caller disposes it\.

<a name='DiGi.Node.UI.Create.SandboxDirectory(string,string,bool)'></a>

## Create\.SandboxDirectory\(string, string, bool\) Method

Creates a folder that only Windows, this user and one sandbox can open\. The rights are part of the same call, so there is no moment without them; a path that already exists is refused, also a link \(07 §4\.2\)\.

```csharp
internal static string? SandboxDirectory(string path, string sid, bool isWritable);
```
#### Parameters

<a name='DiGi.Node.UI.Create.SandboxDirectory(string,string,bool).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new folder\.

<a name='DiGi.Node.UI.Create.SandboxDirectory(string,string,bool).sid'></a>

`sid` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The security identifier of the sandbox or of a capability\.

<a name='DiGi.Node.UI.Create.SandboxDirectory(string,string,bool).isWritable'></a>

`isWritable` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the sandbox may also write\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path, or null when the folder could not be created\.

<a name='DiGi.Node.UI.Create.WindowsNodeWorkerHost(string,string,DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_)'></a>

## Create\.WindowsNodeWorkerHost\(string, string, NodeSession, Func\<NodeSettingOptions\>\) Method

Creates the part that runs packages: the launcher of the workers, the caches with a connection of their own, and the self\-check\. Nothing runs yet, and a missing worker shows as a failed self\-check\.

```csharp
internal static DiGi.Node.UI.Classes.WindowsNodeWorkerHost WindowsNodeWorkerHost(string dataDirectory, string workerDirectory, DiGi.Node.UI.Classes.NodeSession nodeSession, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions> func_NodeSettingOptions);
```
#### Parameters

<a name='DiGi.Node.UI.Create.WindowsNodeWorkerHost(string,string,DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Create.WindowsNodeWorkerHost(string,string,DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_).workerDirectory'></a>

`workerDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the program, which holds the worker and the package of the self\-check\.

<a name='DiGi.Node.UI.Create.WindowsNodeWorkerHost(string,string,DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session the packages are downloaded with\.

<a name='DiGi.Node.UI.Create.WindowsNodeWorkerHost(string,string,DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gets the current settings\.

#### Returns
[WindowsNodeWorkerHost](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorkerHost 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorkerHost')  
The host\. The caller disposes it\.

<a name='DiGi.Node.UI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

<a name='DiGi.Node.UI.Modify.ApplyHighContrast(thisSystem.Windows.FrameworkElement)'></a>

## Modify\.ApplyHighContrast\(this FrameworkElement\) Method

Replaces the DiGi palette of a window by the colours of the contrast theme of Windows\. It does nothing while no contrast theme is on\.

```csharp
public static bool ApplyHighContrast(this System.Windows.FrameworkElement? frameworkElement);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.ApplyHighContrast(thisSystem.Windows.FrameworkElement).frameworkElement'></a>

`frameworkElement` [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement')

The window whose resources hold the theme of DiGi Node, after its markup was read; null is ignored\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the palette was replaced\.

<a name='DiGi.Node.UI.Modify.DeleteSandboxProfiles(string)'></a>

## Modify\.DeleteSandboxProfiles\(string\) Method

Deletes the sandbox profiles of this user whose names start with a text: those that workers of an earlier run left behind\. No worker may run meanwhile\.

```csharp
internal static bool DeleteSandboxProfiles(string prefix);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.DeleteSandboxProfiles(string).prefix'></a>

`prefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The start of the names\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when none is left\.

<a name='DiGi.Node.UI.Modify.DiscardJobData(string)'></a>

## Modify\.DiscardJobData\(string\) Method

Gives up what this computer still holds for jobs, after it was paired as another machine: the new one must not report, resume or show the jobs of the old\. Unconfirmed ends go to the refused ones, which are kept for some days\.

```csharp
public static void DiscardJobData(string? dataDirectory);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.DiscardJobData(string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray, or null\.

<a name='DiGi.Node.UI.Modify.MoveAsync(string,string,int,System.Threading.CancellationToken)'></a>

## Modify\.MoveAsync\(string, string, int, CancellationToken\) Method

Gives a new file or folder its final name\. A virus scanner or the search index can hold what was just written for a moment, so it is tried several times, 100 ms apart\.

```csharp
internal static System.Threading.Tasks.Task MoveAsync(string path_Source, string path_Target, int tries=20, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Modify.MoveAsync(string,string,int,System.Threading.CancellationToken).path_Source'></a>

`path_Source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file or folder\. A file replaces the one with the new name; a folder needs a free name\.

<a name='DiGi.Node.UI.Modify.MoveAsync(string,string,int,System.Threading.CancellationToken).path_Target'></a>

`path_Target` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new name on the same disk\.

<a name='DiGi.Node.UI.Modify.MoveAsync(string,string,int,System.Threading.CancellationToken).tries'></a>

`tries` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How often it is tried\. The error of the last try is thrown\.

<a name='DiGi.Node.UI.Modify.MoveAsync(string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the wait\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when it has the new name\.

<a name='DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string)'></a>

## Modify\.SetStartWithWindows\(bool, string, string, string\) Method

Adds or removes the entry that starts the application when Windows starts; the entry lives under HKEY\_CURRENT\_USER in the sub key [subKeyName](DiGi.Node.UI.md#DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string).subKeyName 'DiGi\.Node\.UI\.Modify\.SetStartWithWindows\(bool, string, string, string\)\.subKeyName')\.

```csharp
public static bool SetStartWithWindows(bool startWithWindows, string? path, string? subKeyName, string? valueName);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string).startWithWindows'></a>

`startWithWindows` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true to add the entry, false to remove it\.

<a name='DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the executable that is started\.

<a name='DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string).subKeyName'></a>

`subKeyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the sub key of HKEY\_CURRENT\_USER, e\.g\. the Windows Run key; tests use their own key\.

<a name='DiGi.Node.UI.Modify.SetStartWithWindows(bool,string,string,string).valueName'></a>

`valueName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the value under the sub key\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the value was added or removed, false when the given names are null or white space, when there is no command or when the registry refused the change\.

<a name='DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime)'></a>

## Modify\.SweepLogs\(string, int, DateTime\) Method

Sweeps the logger files of a directory: every `log-yyyyMMdd.txt` or `log-yyyyMMdd_NNN.txt` file dated before [today](DiGi.Node.UI.md#DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).today 'DiGi\.Node\.UI\.Modify\.SweepLogs\(string, int, System\.DateTime\)\.today') is moved onto `DiGi.Node.UI-yyyy-MM-dd.log` or `DiGi.Node.UI-yyyy-MM-dd_NNN.log`, overwriting an existing file of that name, and every such swept file dated before [today](DiGi.Node.UI.md#DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).today 'DiGi\.Node\.UI\.Modify\.SweepLogs\(string, int, System\.DateTime\)\.today') minus [days](DiGi.Node.UI.md#DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).days 'DiGi\.Node\.UI\.Modify\.SweepLogs\(string, int, System\.DateTime\)\.days') days is deleted\.

File names are matched with a regular expression that has a match timeout; dates are parsed with [System\.DateTime\.TryParseExact\(System\.String,System\.String,System\.IFormatProvider,System\.Globalization\.DateTimeStyles,System\.DateTime@\)](https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact#system-datetime-tryparseexact(system-string-system-string-system-iformatprovider-system-globalization-datetimestyles-system-datetime@) 'System\.DateTime\.TryParseExact\(System\.String,System\.String,System\.IFormatProvider,System\.Globalization\.DateTimeStyles,System\.DateTime@\)') and the invariant culture. An IOException or an UnauthorizedAccessException on one file is caught and the sweep continues with the next file. Files that do not match the logger names are never touched.

```csharp
public static void SweepLogs(string? logDirectory, int days, System.DateTime today);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).logDirectory'></a>

`logDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory that holds the logger files; null, white space or a missing directory is unusable and the sweep does nothing\.

<a name='DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).days'></a>

`days` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of days to keep the swept files; values below 1 count as 1\.

<a name='DiGi.Node.UI.Modify.SweepLogs(string,int,System.DateTime).today'></a>

`today` [System\.DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime 'System\.DateTime')

The reference date; only files dated before `today.Date` are moved and only swept files dated before `today.Date` minus the effective days are deleted\.

<a name='DiGi.Node.UI.Modify.TryAppendJobLog(string,System.Collections.Generic.IEnumerable_string_,System.DateTimeOffset)'></a>

## Modify\.TryAppendJobLog\(string, IEnumerable\<string\>, DateTimeOffset\) Method

Appends lines to the local log of a job, each with its time\. A log that reached 10 MiB stays as it is, so that a job cannot fill the disk through it\.

```csharp
public static bool TryAppendJobLog(string path, System.Collections.Generic.IEnumerable<string> lines, System.DateTimeOffset dateTimeOffset);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TryAppendJobLog(string,System.Collections.Generic.IEnumerable_string_,System.DateTimeOffset).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\. Its folder has to exist and must not be writable for the job\.

<a name='DiGi.Node.UI.Modify.TryAppendJobLog(string,System.Collections.Generic.IEnumerable_string_,System.DateTimeOffset).lines'></a>

`lines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The lines\.

<a name='DiGi.Node.UI.Modify.TryAppendJobLog(string,System.Collections.Generic.IEnumerable_string_,System.DateTimeOffset).dateTimeOffset'></a>

`dateTimeOffset` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time of the lines\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
False when the file could not be written\.

<a name='DiGi.Node.UI.Modify.TryDeleteDirectory(string,int)'></a>

## Modify\.TryDeleteDirectory\(string, int\) Method

Deletes a folder a job could write to\. Links in it are removed as links and never followed: the recursive delete fails over them, and following one would delete what it points to \(18 §12\.1\)\.

```csharp
public static bool TryDeleteDirectory(string? path, int tries=1);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TryDeleteDirectory(string,int).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder, or null\.

<a name='DiGi.Node.UI.Modify.TryDeleteDirectory(string,int).tries'></a>

`tries` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How often a file another program still holds is tried, 100 ms apart\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the folder is gone\.

<a name='DiGi.Node.UI.Modify.TryDeleteSandboxProfile(string)'></a>

## Modify\.TryDeleteSandboxProfile\(string\) Method

Deletes an AppContainer profile with its folder and its part of the registry\. A profile that does not exist counts as deleted\.

```csharp
internal static bool TryDeleteSandboxProfile(string name);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TryDeleteSandboxProfile(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the profile\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the profile is gone\.

<a name='DiGi.Node.UI.Modify.TryGrantSandboxRead(string,System.Collections.Generic.IReadOnlyCollection_string_)'></a>

## Modify\.TryGrantSandboxRead\(string, IReadOnlyCollection\<string\>\) Method

Lets sandboxes read and start what is in a folder, and reads the rights back: an update that replaced the folder dropped them \(07 §4\.2\)\.

```csharp
internal static bool TryGrantSandboxRead(string path, System.Collections.Generic.IReadOnlyCollection<string> sids);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TryGrantSandboxRead(string,System.Collections.Generic.IReadOnlyCollection_string_).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder\.

<a name='DiGi.Node.UI.Modify.TryGrantSandboxRead(string,System.Collections.Generic.IReadOnlyCollection_string_).sids'></a>

`sids` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The security identifiers to grant it to\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when each of them can read the folder and none of them can change it\.

<a name='DiGi.Node.UI.Modify.TrySet(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,System.Collections.Generic.List_string_)'></a>

## Modify\.TrySet\(this NodeSettingOptions, IEnumerable\<KeyValuePair\<string,string\>\>, List\<string\>\) Method

Takes entered texts into the settings, by the name of the property\. It only reads the texts: the ranges and the rules between values are checked by [NodeSettingErrors\(NodeSettingOptions\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions) 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)') when the settings are saved\.

A number is a whole number in the culture of the user, a switch is "True" or "False", an empty display name returns to the Windows name. A key that is not a setting is an error.

```csharp
public static bool TrySet(this DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,string?>>? values, out System.Collections.Generic.List<string> errors);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TrySet(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,System.Collections.Generic.List_string_).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings to change; the values that could be read are set even when others could not\.

<a name='DiGi.Node.UI.Modify.TrySet(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,System.Collections.Generic.List_string_).values'></a>

`values` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The texts by the name of the property; a setting that is not named keeps its value\.

<a name='DiGi.Node.UI.Modify.TrySet(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.IEnumerable_System.Collections.Generic.KeyValuePair_string,string__,System.Collections.Generic.List_string_).errors'></a>

`errors` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The English sentences that say which texts could not be read; empty on success\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when every text was read\.

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_)'></a>

## Modify\.TryUpdate\(this NodeSettingOptions, Action\<NodeSettingOptions\>, string, NodeSettingOptions, List\<string\>\) Method

Changes a copy of the settings and saves it at once\. Settings that break a rule of [NodeSettingErrors\(NodeSettingOptions\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions) 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)') are not saved; the given instance is never changed\.

```csharp
public static bool TryUpdate(this DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, System.Action<DiGi.Node.UI.Classes.NodeSettingOptions>? action, string? path, out DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions_Updated, out System.Collections.Generic.List<string> errors);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings in use\.

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_).action'></a>

`action` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The change to make\.

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the settings file\.

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_).nodeSettingOptions_Updated'></a>

`nodeSettingOptions_Updated` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The saved settings, or null when nothing was saved\.

<a name='DiGi.Node.UI.Modify.TryUpdate(thisDiGi.Node.UI.Classes.NodeSettingOptions,System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,string,DiGi.Node.UI.Classes.NodeSettingOptions,System.Collections.Generic.List_string_).errors'></a>

`errors` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The English sentences that say why nothing was saved; empty on success\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the changed settings were written\.

<a name='DiGi.Node.UI.Modify.Uninstall()'></a>

## Modify\.Uninstall\(\) Method

Removes DiGi Node from this Windows user and from the account while the installer uninstalls it \(09 §7\)\. Called on the main thread of the program, which has no window yet\.

```csharp
internal static void Uninstall();
```

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeBenchmarkState,string)'></a>

## Modify\.Write\(this NodeBenchmarkState, string\) Method

Writes benchmark\.json atomically\.

```csharp
public static bool Write(this DiGi.Node.UI.Classes.NodeBenchmarkState? nodeBenchmarkState, string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeBenchmarkState,string).nodeBenchmarkState'></a>

`nodeBenchmarkState` [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState')

The last benchmark\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeBenchmarkState,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeEventData,string)'></a>

## Modify\.Write\(this NodeEventData, string\) Method

Writes events\.json atomically\.

```csharp
public static bool Write(this DiGi.Node.UI.Classes.NodeEventData? nodeEventData, string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeEventData,string).nodeEventData'></a>

`nodeEventData` [NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData')

The events and how far they were read\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeEventData,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeIdentity,string)'></a>

## Modify\.Write\(this NodeIdentity, string\) Method

Writes the identity file atomically\. It holds the node id and the key names only, no secret\.

```csharp
public static bool Write(this DiGi.Node.UI.Classes.NodeIdentity? nodeIdentity, string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeIdentity,string).nodeIdentity'></a>

`nodeIdentity` [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity')

The identity to write\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeIdentity,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the identity file\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeSettingOptions,string)'></a>

## Modify\.Write\(this NodeSettingOptions, string\) Method

Writes the settings file atomically\. Settings that break a rule of [NodeSettingErrors\(NodeSettingOptions\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions) 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)') are not written\.

```csharp
public static bool Write(this DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeSettingOptions,string).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings to write\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeSettingOptions,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the settings file\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeTrayData,string)'></a>

## Modify\.Write\(this NodeTrayData, string\) Method

Writes state\.json atomically\.

```csharp
public static bool Write(this DiGi.Node.UI.Classes.NodeTrayData? nodeTrayData, string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeTrayData,string).nodeTrayData'></a>

`nodeTrayData` [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData')

What the tray remembers\.

<a name='DiGi.Node.UI.Modify.Write(thisDiGi.Node.UI.Classes.NodeTrayData,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written\.

<a name='DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string)'></a>

## Modify\.WriteAllTextAtomically\(string, string\) Method

Writes the text to the file atomically, so that a power cut at any moment leaves either the old file or the new one, never a broken one\.

The text is written as UTF-8 without a byte order mark to the temporary file [path](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.path') + ".tmp", flushed to the disk and closed; the temporary file is then renamed over the target file in one step. The parent directory of [path](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.path') is created when missing.

```csharp
public static bool WriteAllTextAtomically(string? path, string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the file to write; null or white space is unusable\.

<a name='DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text to write as UTF\-8 without a byte order mark; null is unusable\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the file was written; false when [path](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.path') is null or white space, [text](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).text 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.text') is null, or an IOException or UnauthorizedAccessException occurred\.

<a name='DiGi.Node.UI.Program'></a>

## Program Class

The entry point of DiGi Node\.

```csharp
public static class Program
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Program
### Methods

<a name='DiGi.Node.UI.Program.Main()'></a>

## Program\.Main\(\) Method

Lets the installer do its part, then runs the tray\. The installer starts the program with arguments of its own at an install, an update and an uninstall, and expects it to end without a window; the call below does not return then\.

```csharp
public static void Main();
```

<a name='DiGi.Node.UI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.UI.Query.ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Enums.NodeBusyReason,bool,bool)'></a>

## Query\.ActivityText\(NodeSettingOptions, NodeBusyReason, bool, bool\) Method

Gets the sentence that says in plain words why this machine takes no jobs for the moment\. A pause comes first\.

```csharp
public static string? ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, DiGi.Node.Enums.NodeBusyReason nodeBusyReason, bool isRunning=false, bool isSending=false);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Enums.NodeBusyReason,bool,bool).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings in use\.

<a name='DiGi.Node.UI.Query.ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Enums.NodeBusyReason,bool,bool).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason the machine is busy, or Undefined when it is not\.

<a name='DiGi.Node.UI.Query.ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Enums.NodeBusyReason,bool,bool).isRunning'></a>

`isRunning` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a job runs now, which changes what some reasons mean\.

<a name='DiGi.Node.UI.Query.ActivityText(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Enums.NodeBusyReason,bool,bool).isSending'></a>

`isSending` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether outputs of finished jobs are on their way to the server\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null when the machine is neither paused nor busy and sends nothing\.

<a name='DiGi.Node.UI.Query.ArtifactExtension(string)'></a>

## Query\.ArtifactExtension\(string\) Method

Gets the extension the stored copy of an artifact gets from its file name\. The name comes from another user, so nothing else of it is ever used for a path\.

```csharp
public static string ArtifactExtension(string? fileName);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ArtifactExtension(string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name of the artifact, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The extension with its dot, in lowercase, when it is 1 to 8 ASCII letters or digits; else an empty text\.

<a name='DiGi.Node.UI.Query.ArtifactSha256Async(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Threading.CancellationToken)'></a>

## Query\.ArtifactSha256Async\(Stream, NodeArtifactKind, CancellationToken\) Method

Gets the id of a stored artifact: the hash of its kind and its uncompressed content \(18 §4\.1\)\. The types inside are not looked at\.

```csharp
internal static System.Threading.Tasks.Task<string?> ArtifactSha256Async(System.IO.Stream? stream, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Query.ArtifactSha256Async(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The gzip file from its current position, which is left open\. A failure to read it is thrown\.

<a name='DiGi.Node.UI.Query.ArtifactSha256Async(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Threading.CancellationToken).nodeArtifactKind'></a>

`nodeArtifactKind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifact holds\.

<a name='DiGi.Node.UI.Query.ArtifactSha256Async(System.IO.Stream,DiGi.Node.Enums.NodeArtifactKind,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the reading\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id in lowercase hexadecimal, or null when the kind is unknown, the file cannot be unpacked or its content is larger than allowed\.

<a name='DiGi.Node.UI.Query.BenchmarkSpecification(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification)'></a>

## Query\.BenchmarkSpecification\(NodeBenchmarkState, NodeSpecification\) Method

Gets the score the computer reports\. A score of another processor is not its own; an old one, or one with another processor share, stays until the next measurement\.

```csharp
public static DiGi.Node.Classes.BenchmarkSpecification? BenchmarkSpecification(DiGi.Node.UI.Classes.NodeBenchmarkState? nodeBenchmarkState, DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Query.BenchmarkSpecification(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification).nodeBenchmarkState'></a>

`nodeBenchmarkState` [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState')

The last measurement, or null\.

<a name='DiGi.Node.UI.Query.BenchmarkSpecification(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The computer as it is now, or null\.

#### Returns
[DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')  
The score, or null\.

<a name='DiGi.Node.UI.Query.BudgetText(DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.NodeSpecification)'></a>

## Query\.BudgetText\(NodeBudget, NodeSpecification\) Method

Gets the one line that tells what the machine gives to the node, in the form "DiGi Node may use up to 24 of 32 threads, 38 GB of memory and 50 GB of disk\."

```csharp
public static string? BudgetText(DiGi.Node.Classes.NodeBudget? nodeBudget, DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Query.BudgetText(DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.NodeSpecification).nodeBudget'></a>

`nodeBudget` [DiGi\.Node\.Classes\.NodeBudget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodebudget 'DiGi\.Node\.Classes\.NodeBudget')

The budget of the machine, or null\.

<a name='DiGi.Node.UI.Query.BudgetText(DiGi.Node.Classes.NodeBudget,DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification of the machine, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null when the budget, its Threads, its MemoryMiB, its DiskGiB or the logical processor count is null\.

<a name='DiGi.Node.UI.Query.ConnectionState(DiGi.Node.UI.Enums.NodeSessionState,System.Nullable_bool_,bool)'></a>

## Query\.ConnectionState\(NodeSessionState, Nullable\<bool\>, bool\) Method

Gets the state of the connection to show from what the sessions and the heartbeats say\. A machine that is not paired, removed or too old for a session stays so\. A heartbeat that did not get through shows as offline even while the session token is still valid; one that got through shows as connected even while no new session can be opened\.

```csharp
public static DiGi.Node.UI.Enums.NodeSessionState ConnectionState(DiGi.Node.UI.Enums.NodeSessionState nodeSessionState, System.Nullable<bool> isDelivered, bool isUpdateRequired);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ConnectionState(DiGi.Node.UI.Enums.NodeSessionState,System.Nullable_bool_,bool).nodeSessionState'></a>

`nodeSessionState` [NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

The state the session reports\.

<a name='DiGi.Node.UI.Query.ConnectionState(DiGi.Node.UI.Enums.NodeSessionState,System.Nullable_bool_,bool).isDelivered'></a>

`isDelivered` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whether the last heartbeat got through, or null before the first one\.

<a name='DiGi.Node.UI.Query.ConnectionState(DiGi.Node.UI.Enums.NodeSessionState,System.Nullable_bool_,bool).isUpdateRequired'></a>

`isUpdateRequired` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the answer to the heartbeat asks for a newer version\.

#### Returns
[NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')  
The state to show\.

<a name='DiGi.Node.UI.Query.DataDirectory()'></a>

## Query\.DataDirectory\(\) Method

Gets the data folder of the tray application, under the local application data of the current Windows user\. The folder is not created\.

```csharp
public static string DataDirectory();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path of the data folder\.

<a name='DiGi.Node.UI.Query.DiagnosticsText(DiGi.Node.UI.Classes.NodeDiagnostics)'></a>

## Query\.DiagnosticsText\(NodeDiagnostics\) Method

Writes the diagnostics as text: versions, the sandbox check, the connection, the ids and states of the jobs and the log lines\. The whole text goes through [RedactedText\(string\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.RedactedText(string) 'DiGi\.Node\.UI\.Query\.RedactedText\(string\)')\.

```csharp
public static string? DiagnosticsText(DiGi.Node.UI.Classes.NodeDiagnostics? nodeDiagnostics);
```
#### Parameters

<a name='DiGi.Node.UI.Query.DiagnosticsText(DiGi.Node.UI.Classes.NodeDiagnostics).nodeDiagnostics'></a>

`nodeDiagnostics` [NodeDiagnostics](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDiagnostics 'DiGi\.Node\.UI\.Classes\.NodeDiagnostics')

The diagnostics, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when [nodeDiagnostics](DiGi.Node.UI.md#DiGi.Node.UI.Query.DiagnosticsText(DiGi.Node.UI.Classes.NodeDiagnostics).nodeDiagnostics 'DiGi\.Node\.UI\.Query\.DiagnosticsText\(DiGi\.Node\.UI\.Classes\.NodeDiagnostics\)\.nodeDiagnostics') is null\.

<a name='DiGi.Node.UI.Query.DisplayName(string)'></a>

## Query\.DisplayName\(string\) Method

Gets the display name to save for the text of the Rename box\. Surrounding white space is removed; an empty text and the Windows computer name itself both return to the Windows name\.

```csharp
public static string? DisplayName(string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Query.DisplayName(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text the user entered\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The display name, or null when the Windows computer name is to be used\. The result is not checked against the rules of [NodeSettingErrors\(NodeSettingOptions\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions) 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)')\.

<a name='DiGi.Node.UI.Query.EventTimeText(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset)'></a>

## Query\.EventTimeText\(Nullable\<DateTimeOffset\>, DateTimeOffset\) Method

Gets when an event happened, in the time of the computer: "today 09:14", "yesterday 17:02" or "12 Dec 09:14"\.

```csharp
public static string EventTimeText(System.Nullable<System.DateTimeOffset> createdAt, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.UI.Query.EventTimeText(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).createdAt'></a>

`createdAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the event, or null when unknown\.

<a name='DiGi.Node.UI.Query.EventTimeText(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, empty when the time is unknown\.

<a name='DiGi.Node.UI.Query.FileText(string,int)'></a>

## Query\.FileText\(string, int\) Method

Reads a file of the data folder, waiting for a program that holds it for a moment, such as a backup or an antivirus scan: a file that is held is not a damaged one\.

```csharp
public static string? FileText(string? path, int attempts=20);
```
#### Parameters

<a name='DiGi.Node.UI.Query.FileText(string,int).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.UI.Query.FileText(string,int).attempts'></a>

`attempts` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How often it is tried, 100 ms apart\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when the file does not exist or could not be read\.

<a name='DiGi.Node.UI.Query.HeartbeatTiming(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,int,int)'></a>

## Query\.HeartbeatTiming\(NodeState, NodeBusyReason, int, int\) Method

Gets how the next heartbeat is sent: the long\-poll hold asked from the server and the time to wait after an answer before the next request\. An idle node with a positive hold long\-polls for at most 60 seconds; a node whose budget is full asks again after 5 seconds; every other case waits a clamped nextHeartbeatSeconds\.

```csharp
public static (int WaitSeconds,System.TimeSpan Pause) HeartbeatTiming(DiGi.Node.Enums.NodeState nodeState, DiGi.Node.Enums.NodeBusyReason nodeBusyReason, int maxWaitSeconds, int nextHeartbeatSeconds);
```
#### Parameters

<a name='DiGi.Node.UI.Query.HeartbeatTiming(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,int,int).nodeState'></a>

`nodeState` [DiGi\.Node\.Enums\.NodeState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestate 'DiGi\.Node\.Enums\.NodeState')

The state the node reports\.

<a name='DiGi.Node.UI.Query.HeartbeatTiming(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,int,int).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason the node is busy\.

<a name='DiGi.Node.UI.Query.HeartbeatTiming(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,int,int).maxWaitSeconds'></a>

`maxWaitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The longest hold the server may keep a long poll, in seconds; a value of 0 or less never long\-polls\.

<a name='DiGi.Node.UI.Query.HeartbeatTiming(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason,int,int).nextHeartbeatSeconds'></a>

`nextHeartbeatSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The preferred time between two heartbeats, in seconds; a value of 0 or less means 15 and a value above 300 means 300\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The hold in seconds to ask the server for, and the time to wait after an answer before the next request\.

<a name='DiGi.Node.UI.Query.HoverText(string,DiGi.Node.UI.Enums.NodeTrayState)'></a>

## Query\.HoverText\(string, NodeTrayState\) Method

Gets the tooltip of the tray icon, the name followed by the state text, shortened to the Windows limit of 127 characters\.

```csharp
public static string HoverText(string? name, DiGi.Node.UI.Enums.NodeTrayState nodeTrayState);
```
#### Parameters

<a name='DiGi.Node.UI.Query.HoverText(string,DiGi.Node.UI.Enums.NodeTrayState).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name shown before the state; when it is null or white space it is omitted\.

<a name='DiGi.Node.UI.Query.HoverText(string,DiGi.Node.UI.Enums.NodeTrayState).nodeTrayState'></a>

`nodeTrayState` [NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')

The state of this machine as the tray icon shows it\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The tooltip text, never longer than 127 characters; the name is shortened with a single ellipsis when needed\.

<a name='DiGi.Node.UI.Query.HoverText(string,string)'></a>

## Query\.HoverText\(string, string\) Method

Gets the tooltip of the tray icon from a state text that is already chosen, shortened to the Windows limit of 127 characters\.

```csharp
public static string HoverText(string? name, string stateText);
```
#### Parameters

<a name='DiGi.Node.UI.Query.HoverText(string,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name shown before the state; when it is null or white space it is omitted\.

<a name='DiGi.Node.UI.Query.HoverText(string,string).stateText'></a>

`stateText` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text of the state\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The tooltip text, never longer than 127 characters unless the state text alone is; the name is shortened with a single ellipsis when needed\.

<a name='DiGi.Node.UI.Query.IndicatorColor(DiGi.Node.UI.Enums.NodeTrayState)'></a>

## Query\.IndicatorColor\(NodeTrayState\) Method

Gets the colour of the dot drawn on the tray icon for the given tray state\.

```csharp
public static System.Nullable<System.Drawing.Color> IndicatorColor(DiGi.Node.UI.Enums.NodeTrayState nodeTrayState);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IndicatorColor(DiGi.Node.UI.Enums.NodeTrayState).nodeTrayState'></a>

`nodeTrayState` [NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')

The state of this machine as the tray icon, the hover text and the main window show it\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Drawing\.Color](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.color 'System\.Drawing\.Color')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The colour of the dot, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the state draws no dot\.

<a name='DiGi.Node.UI.Query.InstallationType()'></a>

## Query\.InstallationType\(\) Method

Gets the kind of installation Windows names, for example "Client" or "Server"\.

```csharp
public static string? InstallationType();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The kind, or null when it cannot be read\.

<a name='DiGi.Node.UI.Query.IsAutostart(System.Collections.Generic.IEnumerable_string_)'></a>

## Query\.IsAutostart\(IEnumerable\<string\>\) Method

Says whether Windows started the application, which the Run entry states with [Autostart](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Argument.Autostart 'DiGi\.Node\.UI\.Constants\.Argument\.Autostart')\.

```csharp
public static bool IsAutostart(System.Collections.Generic.IEnumerable<string>? arguments);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsAutostart(System.Collections.Generic.IEnumerable_string_).arguments'></a>

`arguments` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The command line arguments of this start\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the arguments hold the autostart argument, in any letter case\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool)'></a>

## Query\.IsBenchmarkAllowed\(bool, bool, bool, Nullable\<bool\>, Nullable\<int\>, bool\) Method

Gets whether a due benchmark may start now \(D60\)\. It waits for a quiet computer; a job always goes first\.

```csharp
public static bool IsBenchmarkAllowed(bool hasJob, bool canClaim, bool hasTurn, System.Nullable<bool> onBattery, System.Nullable<int> otherCpuPercent, bool isRequested);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).hasJob'></a>

`hasJob` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a job is held or can be claimed\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).canClaim'></a>

`canClaim` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the settings and the state of the computer let jobs run now\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).hasTurn'></a>

`hasTurn` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether this Windows profile has the turn \(D55\)\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).onBattery'></a>

`onBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whether the computer runs on battery, or null when unknown\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).otherCpuPercent'></a>

`otherCpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor share of other programs, or null when unknown, which waits\.

<a name='DiGi.Node.UI.Query.IsBenchmarkAllowed(bool,bool,bool,System.Nullable_bool_,System.Nullable_int_,bool).isRequested'></a>

`isRequested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user asked with Measure again, which skips only the check of other programs\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the benchmark may start\.

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset)'></a>

## Query\.IsBenchmarkDue\(NodeBenchmarkState, NodeSpecification, int, int, DateTimeOffset\) Method

Gets whether the speed of the computer has to be measured \(D60\): never measured, another processor, memory or processor share, a new benchmark version, or a score 30 days old\. A new version of DiGi Node alone is no reason\.

```csharp
public static bool IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState? nodeBenchmarkState, DiGi.Node.Classes.NodeSpecification? nodeSpecification, int maxCpuPercent, int version, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset).nodeBenchmarkState'></a>

`nodeBenchmarkState` [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState')

The last measurement, or null when there is none\.

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The computer as it is now, or null when unknown, which answers no\.

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset).maxCpuPercent'></a>

`maxCpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share jobs may use now\.

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset).version'></a>

`version` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The version of the benchmark this tray has\.

<a name='DiGi.Node.UI.Query.IsBenchmarkDue(DiGi.Node.UI.Classes.NodeBenchmarkState,DiGi.Node.Classes.NodeSpecification,int,int,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when a measurement is due\.

<a name='DiGi.Node.UI.Query.IsToast(DiGi.Node.Classes.NodeEvent,bool)'></a>

## Query\.IsToast\(NodeEvent, bool\) Method

Tells whether the event has to be shown as a toast in the user interface: only the severities that ask for an answer or that mark a security relevant step are raised, the informational ones stay in the log\.

```csharp
public static bool IsToast(DiGi.Node.Classes.NodeEvent? nodeEvent, bool quietWhileWorking);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsToast(DiGi.Node.Classes.NodeEvent,bool).nodeEvent'></a>

`nodeEvent` [DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')

The event to inspect; a null event carries no severity and is never raised\.

<a name='DiGi.Node.UI.Query.IsToast(DiGi.Node.Classes.NodeEvent,bool).quietWhileWorking'></a>

`quietWhileWorking` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

true when the user interface works quietly and the events that only inform about progress are suppressed; false when they are raised as well\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true for [DiGi\.Node\.Enums\.NodeEventSeverity\.Decision](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.decision 'DiGi\.Node\.Enums\.NodeEventSeverity\.Decision') and [DiGi\.Node\.Enums\.NodeEventSeverity\.Security](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.security 'DiGi\.Node\.Enums\.NodeEventSeverity\.Security') and, when quiet work is not requested, for [DiGi\.Node\.Enums\.NodeEventSeverity\.Notice](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.notice 'DiGi\.Node\.Enums\.NodeEventSeverity\.Notice') and [DiGi\.Node\.Enums\.NodeEventSeverity\.Warning](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.warning 'DiGi\.Node\.Enums\.NodeEventSeverity\.Warning'); false for a null event, for [DiGi\.Node\.Enums\.NodeEventSeverity\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.undefined 'DiGi\.Node\.Enums\.NodeEventSeverity\.Undefined') and [DiGi\.Node\.Enums\.NodeEventSeverity\.Info](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity.info 'DiGi\.Node\.Enums\.NodeEventSeverity\.Info') and for every other severity\.

<a name='DiGi.Node.UI.Query.IsUninstallSilent(string)'></a>

## Query\.IsUninstallSilent\(string\) Method

Determines whether the installer uninstalls silently, from its command line: it carries `--silent` or `-s`\.

```csharp
public static bool IsUninstallSilent(string? commandLine);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsUninstallSilent(string).commandLine'></a>

`commandLine` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The command line of the installer\. When it is unknown the uninstall is not silent; its question answers itself, so nothing can hang\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when nobody may be asked\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool)'></a>

## Query\.IsUpdateDue\(string, bool, bool, bool, string, bool, bool\) Method

Determines whether the tray installs a ready update now without a click \(09 §5\): because the user chose to update when the jobs end, or because `UpdateWhenIdle` is on and nobody and nothing is disturbed\.

```csharp
public static bool IsUpdateDue(string? version_Ready, bool isWaiting, bool isOccupied, bool updateWhenIdle, string? version_Tried, bool isWindowOpen, bool isResultWaiting);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).version_Ready'></a>

`version_Ready` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version that is ready, or null\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).isWaiting'></a>

`isWaiting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user chose to update when the jobs end\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).isOccupied'></a>

`isOccupied` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a job runs, the speed is measured, a pairing runs or a question is open\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).updateWhenIdle'></a>

`updateWhenIdle` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The setting\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).version_Tried'></a>

`version_Tried` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version whose installation was started last\. It is not started by itself again, or a failing one would restart the tray without end\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).isWindowOpen'></a>

`isWindowOpen` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a window of the tray is open\.

<a name='DiGi.Node.UI.Query.IsUpdateDue(string,bool,bool,bool,string,bool,bool).isResultWaiting'></a>

`isResultWaiting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a result still waits to be delivered\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the update is installed now\.

<a name='DiGi.Node.UI.Query.IsWindowsSupported(System.Version,bool,string)'></a>

## Query\.IsWindowsSupported\(Version, bool, string\) Method

Determines whether DiGi Node may run on this Windows at all: Windows 11 or newer, 64\-bit, not a server edition \(09 §6\.1\)\.

```csharp
public static bool IsWindowsSupported(System.Version? version, bool is64BitOperatingSystem, string? installationType);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsWindowsSupported(System.Version,bool,string).version'></a>

`version` [System\.Version](https://learn.microsoft.com/en-us/dotnet/api/system.version 'System\.Version')

The version of Windows\.

<a name='DiGi.Node.UI.Query.IsWindowsSupported(System.Version,bool,string).is64BitOperatingSystem'></a>

`is64BitOperatingSystem` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether Windows is 64\-bit\.

<a name='DiGi.Node.UI.Query.IsWindowsSupported(System.Version,bool,string).installationType'></a>

`installationType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The kind of installation Windows names, for example "Client" or "Server"; an unknown kind passes\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the tray may start\.

<a name='DiGi.Node.UI.Query.IsWindowsTooOld(System.Nullable_int_,System.Nullable_int_)'></a>

## Query\.IsWindowsTooOld\(Nullable\<int\>, Nullable\<int\>\) Method

Determines whether the Windows of this machine is too old for jobs: below the build the server needs, or of a build that cannot be read\.

```csharp
public static bool IsWindowsTooOld(System.Nullable<int> osBuild, System.Nullable<int> minimumWindowsBuild);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsWindowsTooOld(System.Nullable_int_,System.Nullable_int_).osBuild'></a>

`osBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The build of this machine, or null when it cannot be read\.

<a name='DiGi.Node.UI.Query.IsWindowsTooOld(System.Nullable_int_,System.Nullable_int_).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The build the server needs, or null before the server said one\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the server needs a build this machine does not show\.

<a name='DiGi.Node.UI.Query.IsWindowsUpdateOld(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset)'></a>

## Query\.IsWindowsUpdateOld\(Nullable\<DateTimeOffset\>, DateTimeOffset\) Method

Determines whether the last Windows quality update is older than 60 days \(09 §6\.1\)\. An unknown date is not old\.

```csharp
public static bool IsWindowsUpdateOld(System.Nullable<System.DateTimeOffset> osUpdatedAt, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.UI.Query.IsWindowsUpdateOld(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).osUpdatedAt'></a>

`osUpdatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the last quality update, or null when it is unknown\.

<a name='DiGi.Node.UI.Query.IsWindowsUpdateOld(System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The time now\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the tray should warn\.

<a name='DiGi.Node.UI.Query.JobName(DiGi.Node.Classes.NodeJobClaimResult)'></a>

## Query\.JobName\(NodeJobClaimResult\) Method

Gets the name of a job: the short name of the type its package starts, because a claim carries no display name\.

```csharp
public static string JobName(DiGi.Node.Classes.NodeJobClaimResult? nodeJobClaimResult);
```
#### Parameters

<a name='DiGi.Node.UI.Query.JobName(DiGi.Node.Classes.NodeJobClaimResult).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name, `Job` when the claim names no entry point\.

<a name='DiGi.Node.UI.Query.JobText(DiGi.Node.UI.Classes.NodeJobInfo)'></a>

## Query\.JobText\(NodeJobInfo\) Method

Gets the one line of a job for the hover text of the tray icon \(08 §2\): its name, its progress and, while it is offline, how long it goes on\.

```csharp
public static string? JobText(DiGi.Node.UI.Classes.NodeJobInfo? nodeJobInfo);
```
#### Parameters

<a name='DiGi.Node.UI.Query.JobText(DiGi.Node.UI.Classes.NodeJobInfo).nodeJobInfo'></a>

`nodeJobInfo` [NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')

The job, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The line, or null without a job\.

<a name='DiGi.Node.UI.Query.LogLines(string,int)'></a>

## Query\.LogLines\(string, int\) Method

Gets the last lines of the log of the tray, across the files the logger writes \(`log-yyyyMMdd.txt`\) and the swept ones \(`DiGi.Node.UI-yyyy-MM-dd.log`\)\. A file the logger holds open is read too\.

```csharp
public static System.Collections.Generic.List<string>? LogLines(string? logDirectory, int count);
```
#### Parameters

<a name='DiGi.Node.UI.Query.LogLines(string,int).logDirectory'></a>

`logDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the log files\.

<a name='DiGi.Node.UI.Query.LogLines(string,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many lines at most\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The lines, oldest first, empty when there is no log, or null when the folder or the newest files could not be read\.

<a name='DiGi.Node.UI.Query.MachineName(DiGi.Node.UI.Classes.NodeSettingOptions)'></a>

## Query\.MachineName\(NodeSettingOptions\) Method

Gets the name this machine is shown under: the display name of the settings, or else the Windows computer name\.

```csharp
public static string MachineName(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions);
```
#### Parameters

<a name='DiGi.Node.UI.Query.MachineName(DiGi.Node.UI.Classes.NodeSettingOptions).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings, or null for the Windows computer name\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name of the machine\.

<a name='DiGi.Node.UI.Query.MailUri(string,string)'></a>

## Query\.MailUri\(string, string\) Method

Builds the mailto address the operating system opens to write an e\-mail: the address must be a plain e\-mail address, because it is handed to the shell without further escaping\.

```csharp
public static System.Uri? MailUri(string? address, string? subject);
```
#### Parameters

<a name='DiGi.Node.UI.Query.MailUri(string,string).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail address the server sent; it must be a plain address with exactly one @, at least one character before the @ and a dot after it, and without whitespace, control characters or characters that could end the address or start another part of the command\.

<a name='DiGi.Node.UI.Query.MailUri(string,string).subject'></a>

`subject` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The subject the mail opens with; null counts as an empty subject\.

#### Returns
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')  
The address to open, or null when the address is missing or does not pass\.

<a name='DiGi.Node.UI.Query.NextNodeKeyName(string,System.Guid)'></a>

## Query\.NextNodeKeyName\(string, Guid\) Method

Gets the name of the key that takes the place of another one: `DiGi.Node-<nodeId>-<n>`, with the number of the current name raised by one\.

```csharp
public static string NextNodeKeyName(string? keyName, System.Guid nodeId);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NextNodeKeyName(string,System.Guid).keyName'></a>

`keyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the current key; a name without a number counts as number 1\.

<a name='DiGi.Node.UI.Query.NextNodeKeyName(string,System.Guid).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the machine\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The name of the next key\.

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget)'></a>

## Query\.NodeActivity\(NodeSettingOptions, Nullable\<bool\>, Nullable\<TimeSpan\>, Nullable\<int\>, NodeBudget\) Method

Gets the activity the machine reports about itself from its settings and its current state\. The first matching rule wins: paused, on battery while jobs may not run on battery, in use while jobs may only run when idle, low free memory, or an exhausted budget; otherwise the machine is idle\.

```csharp
public static (DiGi.Node.Enums.NodeState NodeState,DiGi.Node.Enums.NodeBusyReason NodeBusyReason) NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions nodeSettingOptions, System.Nullable<bool> onBattery, System.Nullable<System.TimeSpan> idleTime, System.Nullable<int> availableMemoryMiB, DiGi.Node.Classes.NodeBudget? nodeBudget);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings of the tray application\.

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget).onBattery'></a>

`onBattery` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The answer whether the machine runs on battery, or null when unknown\.

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget).idleTime'></a>

`idleTime` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time since the last input, or null when unknown\.

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free memory in MiB, or null when unknown\.

<a name='DiGi.Node.UI.Query.NodeActivity(DiGi.Node.UI.Classes.NodeSettingOptions,System.Nullable_bool_,System.Nullable_System.TimeSpan_,System.Nullable_int_,DiGi.Node.Classes.NodeBudget).nodeBudget'></a>

`nodeBudget` [DiGi\.Node\.Classes\.NodeBudget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodebudget 'DiGi\.Node\.Classes\.NodeBudget')

The budget the tray lets all jobs use together, or null when unknown\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestate 'DiGi\.Node\.Enums\.NodeState')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The state of the machine and the reason it is busy\.

<a name='DiGi.Node.UI.Query.NodeBudget(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Classes.NodeSpecification)'></a>

## Query\.NodeBudget\(NodeSettingOptions, NodeSpecification\) Method

Gets the share of the machine that jobs may use together: threads, memory, disk space and the highest number of jobs at once\.

```csharp
public static DiGi.Node.Classes.NodeBudget NodeBudget(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NodeBudget(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Classes.NodeSpecification).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings that hold the shares and limits; null means nothing is given to jobs\.

<a name='DiGi.Node.UI.Query.NodeBudget(DiGi.Node.UI.Classes.NodeSettingOptions,DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The machine the budget is taken from, or null when the machine is unknown\.

#### Returns
[DiGi\.Node\.Classes\.NodeBudget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodebudget 'DiGi\.Node\.Classes\.NodeBudget')  
The budget; every value the machine or the settings do not determine is null\.

<a name='DiGi.Node.UI.Query.NodeServerUri()'></a>

## Query\.NodeServerUri\(\) Method

Gets the server this program talks to\. It is part of the program on purpose: no file, registry value or argument can change it\.

```csharp
public static System.Uri NodeServerUri();
```

#### Returns
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')  
The address\.

<a name='DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions)'></a>

## Query\.NodeSettingErrors\(NodeSettingOptions\) Method

Finds every broken rule of the given settings\.

Each int setting must be inside the Minimum..Maximum (both inclusive) of the definition with the same Key from [DiGi\.Node\.Create\.NodeSettingDefinitions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.create.nodesettingdefinitions 'DiGi\.Node\.Create\.NodeSettingDefinitions'), checked in this order: MaxCpuPercent, MaxMemoryPercent, MinFreeMemoryGiB, MaxDataDiskGiB, MinFreeDiskGiB, PackageCacheGiB, ArtifactCacheGiB, MaxConcurrentJobs, IdleMinutes, InUseCpuPercent, StopOnBatteryPercent, LogDays. Then PackageCacheGiB + ArtifactCacheGiB must not be above MaxDataDiskGiB, InUseCpuPercent must not be above MaxCpuPercent, and DisplayName must be null or hold 1 to 100 characters without control characters.

```csharp
public static System.Collections.Generic.List<string>? NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings to check, or null\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The English sentences of the broken rules, empty when the settings are valid, or null when [nodeSettingOptions](DiGi.Node.UI.md#DiGi.Node.UI.Query.NodeSettingErrors(DiGi.Node.UI.Classes.NodeSettingOptions).nodeSettingOptions 'DiGi\.Node\.UI\.Query\.NodeSettingErrors\(DiGi\.Node\.UI\.Classes\.NodeSettingOptions\)\.nodeSettingOptions') is null\.

<a name='DiGi.Node.UI.Query.NodeSettingValue(DiGi.Node.UI.Classes.NodeSettingOptions,string)'></a>

## Query\.NodeSettingValue\(NodeSettingOptions, string\) Method

Gets the value of one setting as the settings window shows it: a whole number, "True" or "False", or the display name\.

```csharp
public static string? NodeSettingValue(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, string? key);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NodeSettingValue(DiGi.Node.UI.Classes.NodeSettingOptions,string).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings, or null\.

<a name='DiGi.Node.UI.Query.NodeSettingValue(DiGi.Node.UI.Classes.NodeSettingOptions,string).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the property of [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when there are no settings, the key is unknown or the display name is not set\.

<a name='DiGi.Node.UI.Query.NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerExit)'></a>

## Query\.NodeWorkerOutcome\(NodeWorkerExit\) Method

Gets how a job ended from what the tray saw\. The first matching rule wins: a finished result counts even when a stop was asked for or the memory was short on the way; then the stop, the time limit, the memory limit, a broken protocol, the error of the job, and last a crash\.

The peak memory decides nothing: .NET gives up at three quarters of the limit (18 §12.1). A stack overflow for lack of memory that Windows did not report stays a crash.

```csharp
public static DiGi.Node.UI.Classes.NodeWorkerOutcome NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerExit? nodeWorkerExit);
```
#### Parameters

<a name='DiGi.Node.UI.Query.NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerExit).nodeWorkerExit'></a>

`nodeWorkerExit` [NodeWorkerExit](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerExit 'DiGi\.Node\.UI\.Classes\.NodeWorkerExit')

What the tray saw, or null when nothing is known\.

#### Returns
[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')  
How the job ended\.

<a name='DiGi.Node.UI.Query.OutputPartPath(string,int,int)'></a>

## Query\.OutputPartPath\(string, int, int\) Method

Gets where a part of an output waits for its upload\. The files are numbered, because a name the package gives may be one Windows keeps for a device\.

```csharp
public static string OutputPartPath(string directory, int index, int number);
```
#### Parameters

<a name='DiGi.Node.UI.Query.OutputPartPath(string,int,int).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job in the outbox\.

<a name='DiGi.Node.UI.Query.OutputPartPath(string,int,int).index'></a>

`index` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The place of the output in the outbox entry, from 0\.

<a name='DiGi.Node.UI.Query.OutputPartPath(string,int,int).number'></a>

`number` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the part, from 1, as the server counts\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path\.

<a name='DiGi.Node.UI.Query.PairingUri(string,string)'></a>

## Query\.PairingUri\(string, string\) Method

Builds the address the browser opens to approve a pairing: the verification address of the server with the user code in the query\. A verification address without a path gets the pairing page of the web application\.

```csharp
public static System.Uri? PairingUri(string? verificationUri, string? userCode);
```
#### Parameters

<a name='DiGi.Node.UI.Query.PairingUri(string,string).verificationUri'></a>

`verificationUri` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The verification address the server answered; only an absolute https address of the DiGi web application \(its host and default port\) without user information passes, because the browser is started through the shell\.

<a name='DiGi.Node.UI.Query.PairingUri(string,string).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code the user approves\.

#### Returns
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')  
The address to open, or null when an argument is missing or the address does not pass\.

<a name='DiGi.Node.UI.Query.ParentCommandLine()'></a>

## Query\.ParentCommandLine\(\) Method

Gets the command line of the program that started this one\. The installer does not say whether it runs silently, but its own command line does \(09 §7\)\.

```csharp
internal static string? ParentCommandLine();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The command line, or null when that program has ended or Windows does not tell\.

<a name='DiGi.Node.UI.Query.ProgressText(System.Nullable_long_,System.Nullable_long_)'></a>

## Query\.ProgressText\(Nullable\<long\>, Nullable\<long\>\) Method

Gets the counted progress of a job as text, for example `4,210 / 12,000  (35 %)`\.

```csharp
public static string ProgressText(System.Nullable<long> current, System.Nullable<long> total);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ProgressText(System.Nullable_long_,System.Nullable_long_).current'></a>

`current` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items are done, or null\.

<a name='DiGi.Node.UI.Query.ProgressText(System.Nullable_long_,System.Nullable_long_).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items there are, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, empty when nothing is counted\.

<a name='DiGi.Node.UI.Query.RedactedText(string)'></a>

## Query\.RedactedText\(string\) Method

Replaces every secret in the text with "\[removed\]": tokens starting with digi\_node\_, digi\_job\_ or digi\_pat\_, the token of a Bearer authorization header and JSON web tokens\.

```csharp
public static string? RedactedText(string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Query.RedactedText(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text to redact; null passes through\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text with every secret replaced by "\[removed\]", or null when the text is null\.

<a name='DiGi.Node.UI.Query.ReleaseFeedUri()'></a>

## Query\.ReleaseFeedUri\(\) Method

Gets the folder on the server that holds the release files \(09 §4\), with a slash at the end\.

```csharp
public static System.Uri ReleaseFeedUri();
```

#### Returns
[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')  
The address\.

<a name='DiGi.Node.UI.Query.ReleasePackageKeys()'></a>

## Query\.ReleasePackageKeys\(\) Method

Gets the public keys of the release that this version trusts \(07 §5\)\. They are part of the program on purpose: nothing on the computer or the server can add one\.

```csharp
public static System.Collections.Generic.List<DiGi.Node.Classes.PackageKey> ReleasePackageKeys();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The keys\. Without one every downloaded package is refused\.

<a name='DiGi.Node.UI.Query.ReleasePackageRejectionMessageAsync(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,System.Threading.CancellationToken)'></a>

## Query\.ReleasePackageRejectionMessageAsync\(string, IEnumerable\<PackageFile\>, CancellationToken\) Method

Gets the reason why a full package on this computer is not the released one \(09 §4\.1\): it must hold exactly the files of the signed index, each with its size and SHA\-256, and nothing else\. The package itself has no hash to compare, because one rebuilt from a delta is another ZIP\.

```csharp
public static System.Threading.Tasks.Task<string?> ReleasePackageRejectionMessageAsync(string path, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageFile>? packageFiles, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Query.ReleasePackageRejectionMessageAsync(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package\.

<a name='DiGi.Node.UI.Query.ReleasePackageRejectionMessageAsync(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,System.Threading.CancellationToken).packageFiles'></a>

`packageFiles` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageFile](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagefile 'DiGi\.Node\.Classes\.PackageFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The files of the signed index\.

<a name='DiGi.Node.UI.Query.ReleasePackageRejectionMessageAsync(string,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageFile_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the reading\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The reason, or null when the package is the released one\.

<a name='DiGi.Node.UI.Query.RetryDelay(int,System.TimeSpan,System.TimeSpan)'></a>

## Query\.RetryDelay\(int, TimeSpan, TimeSpan\) Method

Gets the pause before the next try: the first pause doubled with every failure in a row, never longer than the longest\.

```csharp
public static System.TimeSpan RetryDelay(int failures, System.TimeSpan first, System.TimeSpan longest);
```
#### Parameters

<a name='DiGi.Node.UI.Query.RetryDelay(int,System.TimeSpan,System.TimeSpan).failures'></a>

`failures` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of failures in a row; 1 or less gives the first pause\.

<a name='DiGi.Node.UI.Query.RetryDelay(int,System.TimeSpan,System.TimeSpan).first'></a>

`first` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The pause after the first failure\.

<a name='DiGi.Node.UI.Query.RetryDelay(int,System.TimeSpan,System.TimeSpan).longest'></a>

`longest` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The longest pause\.

#### Returns
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')  
The pause\.

<a name='DiGi.Node.UI.Query.RunCommand(string)'></a>

## Query\.RunCommand\(string\) Method

Gets the command of the Run entry: the quoted path of the executable followed by the argument that keeps the window closed\.

```csharp
public static string? RunCommand(string? path);
```
#### Parameters

<a name='DiGi.Node.UI.Query.RunCommand(string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full path of the executable\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The command, or null when [path](DiGi.Node.UI.md#DiGi.Node.UI.Query.RunCommand(string).path 'DiGi\.Node\.UI\.Query\.RunCommand\(string\)\.path') is null or white space\.

<a name='DiGi.Node.UI.Query.SandboxProfileNames(string)'></a>

## Query\.SandboxProfileNames\(string\) Method

Gets the names of the AppContainer profiles of this user that start with a text\.

```csharp
internal static System.Collections.Generic.List<string> SandboxProfileNames(string prefix);
```
#### Parameters

<a name='DiGi.Node.UI.Query.SandboxProfileNames(string).prefix'></a>

`prefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The start of the names\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The names\.

<a name='DiGi.Node.UI.Query.SandboxText(DiGi.Node.Enums.NodeSandboxMode)'></a>

## Query\.SandboxText\(NodeSandboxMode\) Method

Gets the sentence that says in which sandbox a job runs\. It is shown with the job and is the first line of its log\.

```csharp
public static string? SandboxText(DiGi.Node.Enums.NodeSandboxMode nodeSandboxMode);
```
#### Parameters

<a name='DiGi.Node.UI.Query.SandboxText(DiGi.Node.Enums.NodeSandboxMode).nodeSandboxMode'></a>

`nodeSandboxMode` [DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

The sandbox\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null for a job that does not run in one yet\.

<a name='DiGi.Node.UI.Query.Sha256Async(string,System.Threading.CancellationToken)'></a>

## Query\.Sha256Async\(string, CancellationToken\) Method

Gets the SHA\-256 of a file, read while nobody can write to it\.

```csharp
public static System.Threading.Tasks.Task<string?> Sha256Async(string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Query.Sha256Async(string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.UI.Query.Sha256Async(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the reading\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The hash in lowercase hexadecimal, or null when the file is missing or cannot be read\.

<a name='DiGi.Node.UI.Query.ShutdownBlockText(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_)'></a>

## Query\.ShutdownBlockText\(IReadOnlyList\<NodeJobInfo\>\) Method

Gets what Windows shows for this tray on its "apps are preventing shutdown" screen \(16 §6\.3\)\.

```csharp
public static string? ShutdownBlockText(System.Collections.Generic.IReadOnlyList<DiGi.Node.UI.Classes.NodeJobInfo>? nodeJobInfos);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ShutdownBlockText(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_).nodeJobInfos'></a>

`nodeJobInfos` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The held jobs, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when no job runs\.

<a name='DiGi.Node.UI.Query.SizeText(long)'></a>

## Query\.SizeText\(long\) Method

Gets a size as the user reads it, in MB below 1 GB and else in GB, at least 1 MB\.

```csharp
public static string SizeText(long bytes);
```
#### Parameters

<a name='DiGi.Node.UI.Query.SizeText(long).bytes'></a>

`bytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size in bytes\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, for example "1\.2 GB"\.

<a name='DiGi.Node.UI.Query.SpecificationText(DiGi.Node.Classes.NodeSpecification)'></a>

## Query\.SpecificationText\(NodeSpecification\) Method

Gets the one line that describes the computer: processor, cores and threads, memory, graphics and measured speed, such as "AMD Ryzen 9 7950X · 16C/32T · 64 GB · NVIDIA GeForce RTX 5090 32 GB · speed 31,200"\. What is unknown is left out\.

```csharp
public static string? SpecificationText(DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Query.SpecificationText(DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The line, or null when nothing is known\.

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.Enums.NodeBusyReason)'></a>

## Query\.StateText\(NodeBusyReason\) Method

Gets the short English text of the state of a connected machine that takes no jobs for the moment\.

```csharp
public static string StateText(DiGi.Node.Enums.NodeBusyReason nodeBusyReason);
```
#### Parameters

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.Enums.NodeBusyReason).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason the machine is busy\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text of the state\.

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.UI.Enums.NodeSessionState)'></a>

## Query\.StateText\(NodeSessionState\) Method

Gets the English text of a state of the connection\.

```csharp
public static string StateText(DiGi.Node.UI.Enums.NodeSessionState nodeSessionState);
```
#### Parameters

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.UI.Enums.NodeSessionState).nodeSessionState'></a>

`nodeSessionState` [NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

The state of the connection\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text of the state\.

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.UI.Enums.NodeTrayState)'></a>

## Query\.StateText\(NodeTrayState\) Method

Gets the English text of a state, as the main window and the hover text show it\.

```csharp
public static string StateText(DiGi.Node.UI.Enums.NodeTrayState nodeTrayState);
```
#### Parameters

<a name='DiGi.Node.UI.Query.StateText(DiGi.Node.UI.Enums.NodeTrayState).nodeTrayState'></a>

`nodeTrayState` [NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')

The state of the machine\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text of the state\.

<a name='DiGi.Node.UI.Query.TimeLeftText(System.Nullable_System.TimeSpan_)'></a>

## Query\.TimeLeftText\(Nullable\<TimeSpan\>\) Method

Gets how much time is left as text, rounded down, such as "8 min left"\.

```csharp
public static string? TimeLeftText(System.Nullable<System.TimeSpan> timeSpan);
```
#### Parameters

<a name='DiGi.Node.UI.Query.TimeLeftText(System.Nullable_System.TimeSpan_).timeSpan'></a>

`timeSpan` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time, or null when there is no limit\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null without a limit\.

<a name='DiGi.Node.UI.Query.ToastXml(DiGi.Node.Classes.NodeEvent)'></a>

## Query\.ToastXml\(NodeEvent\) Method

Builds the XML document of a toast notification for the event\.

```csharp
public static string? ToastXml(DiGi.Node.Classes.NodeEvent? nodeEvent);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ToastXml(DiGi.Node.Classes.NodeEvent).nodeEvent'></a>

`nodeEvent` [DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')

The event whose identifier and text are shown; a null event or a null or white\-space text produces no document\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The toast XML document, or null when the event or its text is missing\.

<a name='DiGi.Node.UI.Query.ToastXmls(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,int)'></a>

## Query\.ToastXmls\(IEnumerable\<NodeEvent\>, int\) Method

Gets the toasts of the new events of one read\. A long absence does not flood the screen: decisions and security events come first, then the newest, and one more toast says how many are left for the Activity list\.

```csharp
public static System.Collections.Generic.List<string> ToastXmls(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeEvent>? nodeEvents, int count=5);
```
#### Parameters

<a name='DiGi.Node.UI.Query.ToastXmls(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,int).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events to tell about, or null\.

<a name='DiGi.Node.UI.Query.ToastXmls(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events get a toast of their own\.

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The XML of each toast, the newest event last of those with a toast of their own, followed by the summary when events are left\.

<a name='DiGi.Node.UI.Query.TrayState(bool,bool)'></a>

## Query\.TrayState\(bool, bool\) Method

Gets the state of this machine from what the tray knows without a server\. A pause comes first, so that it shows on an unpaired machine too; a paired machine that is not paused counts as disconnected until the connection to the server exists\.

```csharp
public static DiGi.Node.UI.Enums.NodeTrayState TrayState(bool paired, bool paused);
```
#### Parameters

<a name='DiGi.Node.UI.Query.TrayState(bool,bool).paired'></a>

`paired` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the machine is connected to a DiGi account\.

<a name='DiGi.Node.UI.Query.TrayState(bool,bool).paused'></a>

`paused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user paused the machine\.

#### Returns
[NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')  
The state to show\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool)'></a>

## Query\.TrayState\(NodeSessionState, bool\) Method

Gets the state of this machine from the state of its connection\. A pause comes first\. A connected machine shows as available; a refused one and an offline one as disconnected; a required update as an update\.

```csharp
public static DiGi.Node.UI.Enums.NodeTrayState TrayState(DiGi.Node.UI.Enums.NodeSessionState nodeSessionState, bool paused);
```
#### Parameters

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool).nodeSessionState'></a>

`nodeSessionState` [NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

The state of the connection\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool).paused'></a>

`paused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user paused the machine\.

#### Returns
[NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')  
The state to show\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool)'></a>

## Query\.TrayState\(NodeSessionState, bool, bool, NodeBusyReason, bool, bool\) Method

Gets the state of this machine from the state of its connection and what a connected machine says about itself\. A machine that would show as available shows an old Windows first, and then that it is busy or runs a job\.

```csharp
public static DiGi.Node.UI.Enums.NodeTrayState TrayState(DiGi.Node.UI.Enums.NodeSessionState nodeSessionState, bool paused, bool isWindowsTooOld, DiGi.Node.Enums.NodeBusyReason nodeBusyReason, bool isRunning=false, bool isSandboxFailed=false);
```
#### Parameters

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).nodeSessionState'></a>

`nodeSessionState` [NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

The state of the connection\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).paused'></a>

`paused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user paused the machine\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).isWindowsTooOld'></a>

`isWindowsTooOld` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the Windows build is below the one the server needs\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason the machine is busy, or Undefined when it is not\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).isRunning'></a>

`isRunning` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a job runs now\.

<a name='DiGi.Node.UI.Query.TrayState(DiGi.Node.UI.Enums.NodeSessionState,bool,bool,DiGi.Node.Enums.NodeBusyReason,bool,bool).isSandboxFailed'></a>

`isSandboxFailed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the check of the sandbox failed, so no job runs\.

#### Returns
[NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')  
The state to show\.

<a name='DiGi.Node.UI.Query.TruncatedUtf8(string,int)'></a>

## Query\.TruncatedUtf8\(string, int\) Method

Gets the start of a text that fits a number of bytes in UTF\-8, without cutting a character in two\.

```csharp
public static string? TruncatedUtf8(string? text, int bytes);
```
#### Parameters

<a name='DiGi.Node.UI.Query.TruncatedUtf8(string,int).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text, or null\.

<a name='DiGi.Node.UI.Query.TruncatedUtf8(string,int).bytes'></a>

`bytes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most bytes the result may take\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text itself when it fits, else its start; null without a text\.

<a name='DiGi.Node.UI.Query.UpdateAnnouncementText(string,string,System.Nullable_System.DateTimeOffset_,System.DateTimeOffset)'></a>

## Query\.UpdateAnnouncementText\(string, string, Nullable\<DateTimeOffset\>, DateTimeOffset\) Method

Gets the sentence that announces the day from which this version gets no more jobs \(D91\)\.

```csharp
public static string? UpdateAnnouncementText(string? version, string? version_Next, System.Nullable<System.DateTimeOffset> nextAt, System.DateTimeOffset now);
```
#### Parameters

<a name='DiGi.Node.UI.Query.UpdateAnnouncementText(string,string,System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The installed version\.

<a name='DiGi.Node.UI.Query.UpdateAnnouncementText(string,string,System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).version_Next'></a>

`version_Next` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The next lowest version of the server, or null\.

<a name='DiGi.Node.UI.Query.UpdateAnnouncementText(string,string,System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).nextAt'></a>

`nextAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment from which it counts, or null\.

<a name='DiGi.Node.UI.Query.UpdateAnnouncementText(string,string,System.Nullable_System.DateTimeOffset_,System.DateTimeOffset).now'></a>

`now` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

The current time, whose offset gives the day the user reads\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null when nothing is announced, this version is high enough, or the moment has passed: then the server itself says that an update is required\.

<a name='DiGi.Node.UI.Query.UpdateText(string,bool,bool,bool)'></a>

## Query\.UpdateText\(string, bool, bool, bool\) Method

Gets what the banner says about an update that is downloaded and checked \(09 §5\)\.

```csharp
public static string? UpdateText(string? version, bool isWaiting, bool isInstalling, bool isRequired);
```
#### Parameters

<a name='DiGi.Node.UI.Query.UpdateText(string,bool,bool,bool).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version that is ready, or null\.

<a name='DiGi.Node.UI.Query.UpdateText(string,bool,bool,bool).isWaiting'></a>

`isWaiting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it waits for the running jobs to end\.

<a name='DiGi.Node.UI.Query.UpdateText(string,bool,bool,bool).isInstalling'></a>

`isInstalling` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is being installed\.

<a name='DiGi.Node.UI.Query.UpdateText(string,bool,bool,bool).isRequired'></a>

`isRequired` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the server gives this version no more jobs\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when there is nothing to say\.

<a name='DiGi.Node.UI.Query.VersionText(string,bool,System.Nullable_bool_)'></a>

## Query\.VersionText\(string, bool, Nullable\<bool\>\) Method

Gets the one line with the version of the tray and the state of the sandbox, such as "Version 0\.1\.0 · Sandbox OK"\.

```csharp
public static string VersionText(string? version, bool hasWorkerHost, System.Nullable<bool> sandboxOk);
```
#### Parameters

<a name='DiGi.Node.UI.Query.VersionText(string,bool,System.Nullable_bool_).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray, or null when unknown\.

<a name='DiGi.Node.UI.Query.VersionText(string,bool,System.Nullable_bool_).hasWorkerHost'></a>

`hasWorkerHost` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether this version has a part that runs packages\.

<a name='DiGi.Node.UI.Query.VersionText(string,bool,System.Nullable_bool_).sandboxOk'></a>

`sandboxOk` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The result of the sandbox check, or null before one\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The line\.

<a name='DiGi.Node.UI.Query.WorkerHostText(bool,System.Nullable_bool_)'></a>

## Query\.WorkerHostText\(bool, Nullable\<bool\>\) Method

Gets the sentence that says why no job can run on this computer, whatever it is doing\.

```csharp
public static string? WorkerHostText(bool hasWorkerHost, System.Nullable<bool> sandboxOk);
```
#### Parameters

<a name='DiGi.Node.UI.Query.WorkerHostText(bool,System.Nullable_bool_).hasWorkerHost'></a>

`hasWorkerHost` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether this version has a part that runs packages\.

<a name='DiGi.Node.UI.Query.WorkerHostText(bool,System.Nullable_bool_).sandboxOk'></a>

`sandboxOk` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The result of the sandbox check, or null before one\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The sentence, or null when jobs can run\.

<a name='DiGi.Node.UI.Query.WorkerRejectionMessage(DiGi.Node.Classes.PackageManifest,DiGi.Node.Classes.NodeJobLimits)'></a>

## Query\.WorkerRejectionMessage\(PackageManifest, NodeJobLimits\) Method

Gets why this version of the worker does not run a verified package for a job\. Such a job ends as rejected package\.

```csharp
public static string? WorkerRejectionMessage(DiGi.Node.Classes.PackageManifest? packageManifest, DiGi.Node.Classes.NodeJobLimits? nodeJobLimits);
```
#### Parameters

<a name='DiGi.Node.UI.Query.WorkerRejectionMessage(DiGi.Node.Classes.PackageManifest,DiGi.Node.Classes.NodeJobLimits).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest of the package\.

<a name='DiGi.Node.UI.Query.WorkerRejectionMessage(DiGi.Node.Classes.PackageManifest,DiGi.Node.Classes.NodeJobLimits).nodeJobLimits'></a>

`nodeJobLimits` [DiGi\.Node\.Classes\.NodeJobLimits](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejoblimits 'DiGi\.Node\.Classes\.NodeJobLimits')

The limits the server gave the job, or null for those of the package\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The reason, or null when the job may run\.