#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.UI.Interfaces.INodeKey'></a>

## INodeKey Interface

A node key held by Windows\. It signs; its private part cannot be exported\.

```csharp
public interface INodeKey : System.IDisposable
```

Derived  
↳ [CngNodeKey](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.CngNodeKey 'DiGi\.Node\.UI\.Classes\.CngNodeKey')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Interfaces.INodeKey.KeyKind'></a>

## INodeKey\.KeyKind Property

Gets where the key is kept\.

```csharp
DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.UI.Interfaces.INodeKey.Name'></a>

## INodeKey\.Name Property

Gets the name of the key in the Windows key storage\.

```csharp
string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Interfaces.INodeKey.PublicKey'></a>

## INodeKey\.PublicKey Property

Gets the public key as a Base64 SubjectPublicKeyInfo, the form the server reads\.

```csharp
string PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeKey.Sign(byte[])'></a>

## INodeKey\.Sign\(byte\[\]\) Method

Signs the bytes with ECDSA P\-256 and SHA\-256 in the IEEE P1363 encoding \(64 bytes\)\.

```csharp
byte[]? Sign(byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKey.Sign(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bytes to sign\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The signature, or null when the bytes are null or Windows refuses to sign\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore'></a>

## INodeKeyStore Interface

The place node keys are created, opened and deleted\.

```csharp
public interface INodeKeyStore
```

Derived  
↳ [CngNodeKeyStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.CngNodeKeyStore 'DiGi\.Node\.UI\.Classes\.CngNodeKeyStore')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Create(string)'></a>

## INodeKeyStore\.Create\(string\) Method

Creates a new key with export disabled, in the TPM when one is present, else in the software key storage\.

```csharp
DiGi.Node.UI.Interfaces.INodeKey? Create(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Create(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key; a key of this name must not exist yet\.

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when Windows could not create it\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Delete(string)'></a>

## INodeKeyStore\.Delete\(string\) Method

Deletes a key from whichever storage holds it\.

```csharp
bool Delete(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Delete(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when no key of this name is left\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Open(string)'></a>

## INodeKeyStore\.Open\(string\) Method

Opens an existing key\.

```csharp
DiGi.Node.UI.Interfaces.INodeKey? Open(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Open(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when there is none of this name or it cannot be opened\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine'></a>

## INodeMachine Interface

What the tray reads about the computer it runs on\. A value Windows does not give is null\.

```csharp
public interface INodeMachine
```

Derived  
↳ [WindowsNodeMachine](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeMachine 'DiGi\.Node\.UI\.Classes\.WindowsNodeMachine')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeMachine.AvailableMemoryMiB()'></a>

## INodeMachine\.AvailableMemoryMiB\(\) Method

Gets the physical memory that is free now\.

```csharp
System.Nullable<int> AvailableMemoryMiB();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The memory in MiB, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.BatteryPercent()'></a>

## INodeMachine\.BatteryPercent\(\) Method

Gets the charge of the battery\.

```csharp
System.Nullable<int> BatteryPercent();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The charge from 0 to 100, or null when there is no battery or Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.CpuPercent()'></a>

## INodeMachine\.CpuPercent\(\) Method

Gets the processor use of the whole machine, all programs together, averaged over at least 5 seconds since the last value\.

```csharp
System.Nullable<int> CpuPercent();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The use from 0 to 100, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.IdleTime()'></a>

## INodeMachine\.IdleTime\(\) Method

Gets the time since the last keyboard or mouse input of the user\.

```csharp
System.Nullable<System.TimeSpan> IdleTime();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.IsOnBattery()'></a>

## INodeMachine\.IsOnBattery\(\) Method

Gets whether the computer runs on battery\.

```csharp
System.Nullable<bool> IsOnBattery();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
true on battery, false on mains power and for a computer without a battery, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.OsBuild()'></a>

## INodeMachine\.OsBuild\(\) Method

Gets the build number of Windows\.

```csharp
System.Nullable<int> OsBuild();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The build, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.OsUpdatedAt()'></a>

## INodeMachine\.OsUpdatedAt\(\) Method

Gets the day of the last Windows quality update\.

```csharp
System.Nullable<System.DateTimeOffset> OsUpdatedAt();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time of the installation, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.Specification()'></a>

## INodeMachine\.Specification\(\) Method

Gets the description of the computer\. It reads the hardware, so it can take a second\.

```csharp
DiGi.Node.Classes.NodeSpecification? Specification();
```

#### Returns
[DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')  
The description, or null when nothing can be read\.

<a name='DiGi.Node.UI.Interfaces.INodeRunTurn'></a>

## INodeRunTurn Interface

The turn to run jobs: one Windows profile of a computer at a time\.

```csharp
public interface INodeRunTurn : System.IDisposable
```

Derived  
↳ [WindowsNodeRunTurn](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeRunTurn 'DiGi\.Node\.UI\.Classes\.WindowsNodeRunTurn')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Interfaces.INodeRunTurn.IsHeld'></a>

## INodeRunTurn\.IsHeld Property

Gets whether this profile has the turn\.

```csharp
bool IsHeld { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Interfaces.INodeRunTurn.IsRequested'></a>

## INodeRunTurn\.IsRequested Property

Gets whether another profile waits for the turn\.

```csharp
bool IsRequested { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeRunTurn.Release()'></a>

## INodeRunTurn\.Release\(\) Method

Gives the turn up\.

```csharp
void Release();
```

<a name='DiGi.Node.UI.Interfaces.INodeRunTurn.TryTake()'></a>

## INodeRunTurn\.TryTake\(\) Method

Takes the turn when nobody has it, and says to the holder that this profile waits when somebody has\.

```csharp
bool TryTake();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when this profile has the turn now\.

<a name='DiGi.Node.UI.Interfaces.INodeToaster'></a>

## INodeToaster Interface

Shows notifications of Windows\.

```csharp
public interface INodeToaster : System.IDisposable
```

Derived  
↳ [WindowsNodeToaster](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeToaster 'DiGi\.Node\.UI\.Classes\.WindowsNodeToaster')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeToaster.Show(string)'></a>

## INodeToaster\.Show\(string\) Method

Shows one toast\.

```csharp
bool Show(string? toastXml);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeToaster.Show(string).toastXml'></a>

`toastXml` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The XML document of the toast; its launch and button arguments are the id of the event\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when Windows took the toast\.
### Events

<a name='DiGi.Node.UI.Interfaces.INodeToaster.Activated'></a>

## INodeToaster\.Activated Event

Occurs when the user clicks a toast or its Open button, with the id of the event\. It is raised on any thread\.

```csharp
event EventHandler<Guid>? Activated;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorker'></a>

## INodeWorker Interface

One running job\. Disposing it ends whatever of it still runs\.

```csharp
public interface INodeWorker : System.IDisposable
```

Derived  
↳ [WindowsNodeWorker](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorker 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorker')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Interfaces.INodeWorker.AllowOnBattery'></a>

## INodeWorker\.AllowOnBattery Property

Gets whether the signed manifest lets the job run on battery\. It can only forbid \(08 §5\.1\)\.

```csharp
bool AllowOnBattery { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Interfaces.INodeWorker.Completion'></a>

## INodeWorker\.Completion Property

Gets the task that ends when the job ends, with how it ended\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWorkerOutcome> Completion { get; }
```

#### Property Value
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorker.IsCollecting'></a>

## INodeWorker\.IsCollecting Property

Gets whether the job has given its result and only its outputs are still taken\. Nothing of it runs anymore, so there is little to gain by stopping it\.

```csharp
bool IsCollecting { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Interfaces.INodeWorker.NodeSandboxMode'></a>

## INodeWorker\.NodeSandboxMode Property

Gets the sandbox the job runs in, as Windows applied it\.

```csharp
DiGi.Node.Enums.NodeSandboxMode NodeSandboxMode { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.UI.Interfaces.INodeWorker.UsesGpu'></a>

## INodeWorker\.UsesGpu Property

Gets whether the job uses the graphics processor\.

```csharp
bool UsesGpu { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeWorker.Cancel()'></a>

## INodeWorker\.Cancel\(\) Method

Asks the job to stop by itself; it may answer with a last checkpoint\.

```csharp
void Cancel();
```

<a name='DiGi.Node.UI.Interfaces.INodeWorker.Kill()'></a>

## INodeWorker\.Kill\(\) Method

Ends the job at once, whatever its code does\.

```csharp
void Kill();
```
### Events

<a name='DiGi.Node.UI.Interfaces.INodeWorker.Reported'></a>

## INodeWorker\.Reported Event

Occurs when the job reports progress, log lines or a checkpoint\. It is raised on any thread\.

```csharp
event EventHandler<NodeWorkerReport>? Reported;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost'></a>

## INodeWorkerHost Interface

The part that runs packages in the sandbox\. The tray decides which job runs and reports it; the host gets the package, checks it and starts the worker\.

```csharp
public interface INodeWorkerHost
```

Derived  
↳ [WindowsNodeWorkerHost](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorkerHost 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorkerHost')
### Properties

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.RuntimeApi'></a>

## INodeWorkerHost\.RuntimeApi Property

Gets the version of the runtime contract a package can use, or null when unknown\.

```csharp
System.Nullable<int> RuntimeApi { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.SandboxOk'></a>

## INodeWorkerHost\.SandboxOk Property

Gets the result of the last sandbox self\-check: null before one ran\. Only true lets the tray claim a job\.

```csharp
System.Nullable<bool> SandboxOk { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.SpeedSingle'></a>

## INodeWorkerHost\.SpeedSingle Property

Gets or sets the score of this computer on one thread, or null\. It goes out with the measures of every job started from now on\.

```csharp
System.Nullable<int> SpeedSingle { get; set; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.WorkerVersion'></a>

## INodeWorkerHost\.WorkerVersion Property

Gets the version of the worker, or null when unknown\.

```csharp
string? WorkerVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.CheckSandboxAsync(System.Threading.CancellationToken)'></a>

## INodeWorkerHost\.CheckSandboxAsync\(CancellationToken\) Method

Checks that the sandbox stops what it has to stop, and sets [SandboxOk](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.SandboxOk 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.SandboxOk') \(07 §4\.3\)\. Called after the leftover profiles are deleted and before any job is claimed, and again later while the answer is not true\.

```csharp
System.Threading.Tasks.Task CheckSandboxAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.CheckSandboxAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the check\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the check\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.DeleteLeftoverProfiles()'></a>

## INodeWorkerHost\.DeleteLeftoverProfiles\(\) Method

Deletes the sandbox profiles \(DiGi\.Node\.Worker\.\*\) that workers of an earlier run left behind\. Called once, before any worker starts \(08 §8\)\.

```csharp
void DeleteLeftoverProfiles();
```

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken)'></a>

## INodeWorkerHost\.MeasureAsync\(int, CancellationToken\) Method

Measures the speed of the computer in the sandbox, within the processor share of the jobs \(04 §3\.2\)\. It takes about 5 seconds\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Classes.BenchmarkSpecification?> MeasureAsync(int threads, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads jobs may use\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the measurement at once\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task with the scores, without a time, or null when there is no valid score or it was cancelled\. It ends after the processors are free again\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken)'></a>

## INodeWorkerHost\.PrepareAsync\(NodeJobClaimResult, string, NodeJobToken, CancellationToken\) Method

Gets the package of a claimed job and its inputs ready to run: downloaded, verified and unpacked\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWorkerOutcome?> PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, string jobDirectory, DiGi.Node.UI.Classes.NodeJobToken nodeJobToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobToken'></a>

`nodeJobToken` [NodeJobToken](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobToken 'DiGi\.Node\.UI\.Classes\.NodeJobToken')

The newest token of the job, which the inputs are downloaded with\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
null when the job can start, else how the job ends without having run, for example a rejected package\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.SetCpuPercent(int)'></a>

## INodeWorkerHost\.SetCpuPercent\(int\) Method

Sets the processor share of all jobs together, now and for later jobs\. What one job leaves unused, another one can use \(06 §3\.2\)\.

```csharp
void SetCpuPercent(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.SetCpuPercent(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The share of the whole machine, 1 to 100\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken)'></a>

## INodeWorkerHost\.StartAsync\(NodeJobClaimResult, string, string, CancellationToken\) Method

Starts a worker for a prepared job inside its limits\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.UI.Interfaces.INodeWorker?> StartAsync(DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, string jobDirectory, string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to continue from, or null to start from the beginning\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the start\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[INodeWorker](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker 'DiGi\.Node\.UI\.Interfaces\.INodeWorker')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The running worker, or null when it could not be started\.

<a name='DiGi.Node.UI.Interfaces.INodeWorkerHost.Sweep()'></a>

## INodeWorkerHost\.Sweep\(\) Method

Deletes cached packages and input files that nobody used for a long time or that have no room \(08 §8\)\. Called at the start and once a day\.

```csharp
void Sweep();
```