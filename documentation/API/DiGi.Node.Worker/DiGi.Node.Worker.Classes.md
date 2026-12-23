#### [DiGi\.Node\.Worker](DiGi.Node.Worker.Overview.md 'DiGi\.Node\.Worker\.Overview')

## DiGi\.Node\.Worker\.Classes Namespace
### Classes

<a name='DiGi.Node.Worker.Classes.NodeJobContext'></a>

## NodeJobContext Class

What a running job sees of the worker\. It repairs what a job may get wrong, because the tray ends a job that sends a line it cannot read\.

```csharp
internal sealed class NodeJobContext : DiGi.Node.Runtime.Interfaces.INodeJobContext, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobContext

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int)'></a>

## NodeJobContext\(NodeWorkerChannel, string, string, string, int\) Constructor

Initializes a new instance of the [NodeJobContext](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeJobContext 'DiGi\.Node\.Worker\.Classes\.NodeJobContext') class\.

```csharp
public NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel nodeWorkerChannel, string? inputJson, string? checkpointJson, string? scratchDirectory, int checkpointBytes);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int).nodeWorkerChannel'></a>

`nodeWorkerChannel` [NodeWorkerChannel](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeWorkerChannel 'DiGi\.Node\.Worker\.Classes\.NodeWorkerChannel')

The way to the tray\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The input of the job, or null\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to continue from, or null\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int).scratchDirectory'></a>

`scratchDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder the job may write to\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.NodeJobContext(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,string,string,int).checkpointBytes'></a>

`checkpointBytes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest size of a checkpoint in bytes\.
### Properties

<a name='DiGi.Node.Worker.Classes.NodeJobContext.CancellationToken'></a>

## NodeJobContext\.CancellationToken Property

Gets the token that is cancelled when the job must stop\.

```csharp
public System.Threading.CancellationToken CancellationToken { get; }
```

Implements [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.cancellationtoken 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.CancellationToken')

#### Property Value
[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.CheckpointJson'></a>

## NodeJobContext\.CheckpointJson Property

Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning\.

```csharp
public string? CheckpointJson { get; }
```

Implements [CheckpointJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.checkpointjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.CheckpointJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.HttpClient'></a>

## NodeJobContext\.HttpClient Property

Gets the client whose requests go through the broker of the tray, or null when the node has no broker\. The worker itself has no network\.

```csharp
public System.Net.Http.HttpClient? HttpClient { get; }
```

Implements [HttpClient](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.httpclient 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.HttpClient')

#### Property Value
[System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.InputJson'></a>

## NodeJobContext\.InputJson Property

Gets the input of the job as JSON text\.

```csharp
public string? InputJson { get; }
```

Implements [InputJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.inputjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.InputJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.ScratchDirectory'></a>

## NodeJobContext\.ScratchDirectory Property

Gets the folder the job may write to\. It is deleted after the job\.

```csharp
public string? ScratchDirectory { get; }
```

Implements [ScratchDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.scratchdirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.ScratchDirectory')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Acknowledge(long)'></a>

## NodeJobContext\.Acknowledge\(long\) Method

Takes the answer of the tray: this checkpoint and all before it are accepted\.

```csharp
public void Acknowledge(long id_Saved);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Acknowledge(long).id_Saved'></a>

`id_Saved` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of the checkpoint\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Cancel()'></a>

## NodeJobContext\.Cancel\(\) Method

Asks the job to stop\.

```csharp
public void Cancel();
```

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Dispose()'></a>

## NodeJobContext\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.End()'></a>

## NodeJobContext\.End\(\) Method

Sends the last progress and accepts nothing more\.

```csharp
public void End();
```

<a name='DiGi.Node.Worker.Classes.NodeJobContext.IsJson(string)'></a>

## NodeJobContext\.IsJson\(string\) Method

Gets whether a text is JSON the tray accepts\.

```csharp
public static bool IsJson(string json);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.IsJson(string).json'></a>

`json` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True for valid JSON\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[])'></a>

## NodeJobContext\.Log\(NodeLogLevel, string, object\[\]\) Method

Writes a line to the log of the job\.

```csharp
public void Log(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, params object?[] values);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).nodeLogLevel'></a>

`nodeLogLevel` [DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template with named placeholders\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values of the placeholders, in order\.

Implements [Log\(NodeLogLevel, string, object\[\]\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.log#digi-node-runtime-interfaces-inodejobcontext-log(digi-node-runtime-enums-nodeloglevel-system-string-system-object[]) 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.Log\(DiGi\.Node\.Runtime\.Enums\.NodeLogLevel,System\.String,System\.Object\[\]\)')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Report(long,System.Nullable_long_,string)'></a>

## NodeJobContext\.Report\(long, Nullable\<long\>, string\) Method

Reports the progress of the job\.

```csharp
public void Report(long current, System.Nullable<long> total=null, string? message=null);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Report(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Report(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null when it is unknown\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.Report(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user\.

Implements [Report\(long, Nullable&lt;long&gt;, string\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.report#digi-node-runtime-interfaces-inodejobcontext-report(system-int64-system-nullable{system-int64}-system-string) 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.Report\(System\.Int64,System\.Nullable\{System\.Int64\},System\.String\)')

<a name='DiGi.Node.Worker.Classes.NodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken)'></a>

## NodeJobContext\.SaveCheckpointAsync\(string, CancellationToken\) Method

Saves a checkpoint from which the job can continue on any machine\.

```csharp
public System.Threading.Tasks.Task<bool> SaveCheckpointAsync(string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint as JSON text, at most 256 KiB\.

<a name='DiGi.Node.Worker.Classes.NodeJobContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SaveCheckpointAsync\(string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.savecheckpointasync#digi-node-runtime-interfaces-inodejobcontext-savecheckpointasync(system-string-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.SaveCheckpointAsync\(System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending\.

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext'></a>

## NodePackageLoadContext Class

Loads the assemblies of one package from the package cache, where a file is named by its hash and keeps its extension: Windows loads no library without one\. Only the file map of the manifest decides; no folder is searched\.

```csharp
internal sealed class NodePackageLoadContext : System.Runtime.Loader.AssemblyLoadContext
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Runtime\.Loader\.AssemblyLoadContext](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.loader.assemblyloadcontext 'System\.Runtime\.Loader\.AssemblyLoadContext') → NodePackageLoadContext
### Constructors

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.NodePackageLoadContext(System.Collections.Generic.IReadOnlyDictionary_string,string_)'></a>

## NodePackageLoadContext\(IReadOnlyDictionary\<string,string\>\) Constructor

Initializes a new instance of the [NodePackageLoadContext](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageLoadContext 'DiGi\.Node\.Worker\.Classes\.NodePackageLoadContext') class\.

```csharp
public NodePackageLoadContext(System.Collections.Generic.IReadOnlyDictionary<string,string> paths);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.NodePackageLoadContext(System.Collections.Generic.IReadOnlyDictionary_string,string_).paths'></a>

`paths` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The place of each file on this computer, by its path in the manifest\.
### Methods

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.Contains(System.Reflection.Assembly)'></a>

## NodePackageLoadContext\.Contains\(Assembly\) Method

Gets whether an assembly is one of the package, and not one of \.NET or the worker\.

```csharp
public bool Contains(System.Reflection.Assembly assembly);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.Contains(System.Reflection.Assembly).assembly'></a>

`assembly` [System\.Reflection\.Assembly](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.assembly 'System\.Reflection\.Assembly')

The assembly\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when it was loaded from the files of the package\.

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.LoadEntry(string)'></a>

## NodePackageLoadContext\.LoadEntry\(string\) Method

Loads the assembly of the entry point\.

```csharp
public System.Reflection.Assembly LoadEntry(string fileName);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageLoadContext.LoadEntry(string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name of the assembly in the package\.

#### Returns
[System\.Reflection\.Assembly](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.assembly 'System\.Reflection\.Assembly')  
The assembly\.

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer'></a>

## NodePackageSerializer Class

Reads and writes DiGi objects with the DiGi\.Core the package brings\. The worker has none of its own, so only bytes, texts and types of the runtime cross the border\.

DiGi.Core skips an object whose type it does not find, and makes a placeholder for it in some places. So every type is looked up before the first object is made (18 §4.4).

```csharp
internal sealed class NodePackageSerializer
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePackageSerializer
### Constructors

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.NodePackageSerializer(DiGi.Node.Worker.Classes.NodePackageLoadContext)'></a>

## NodePackageSerializer\(NodePackageLoadContext\) Constructor

Initializes a new instance of the [NodePackageSerializer](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageSerializer 'DiGi\.Node\.Worker\.Classes\.NodePackageSerializer') class\. DiGi\.Core is loaded at the first use, so a step for files alone needs none\.

```csharp
public NodePackageSerializer(DiGi.Node.Worker.Classes.NodePackageLoadContext nodePackageLoadContext);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.NodePackageSerializer(DiGi.Node.Worker.Classes.NodePackageLoadContext).nodePackageLoadContext'></a>

`nodePackageLoadContext` [NodePackageLoadContext](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageLoadContext 'DiGi\.Node\.Worker\.Classes\.NodePackageLoadContext')

The assemblies of the package\.
### Methods

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken)'></a>

## NodePackageSerializer\.Read\<T\>\(string, int, CancellationToken\) Method

Reads the objects of an unpacked artifact\.

```csharp
public (System.Collections.Generic.List<T>? Values,string? Message) Read<T>(string path, int maxCount, System.Threading.CancellationToken cancellationToken)
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken).T'></a>

`T`

The type every object must have\.
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file, a JSON array of objects\.

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most objects the caller takes\.

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the reading\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[T](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageSerializer.Read_T_(string,int,System.Threading.CancellationToken).T 'DiGi\.Node\.Worker\.Classes\.NodePackageSerializer\.Read\<T\>\(string, int, System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The objects in their order, or null and why there are none\. Nothing was made when a type does not fit\.

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Write(object)'></a>

## NodePackageSerializer\.Write\(object\) Method

Writes an object as JSON\.

```csharp
public byte[] Write(object? value);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodePackageSerializer.Write(object).value'></a>

`value` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object, which must be one of the DiGi\.Core of the package\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The UTF\-8 text\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact'></a>

## NodeStepArtifact Class

One artifact of an input\. The tray has unpacked and checked its file, and the sandbox cannot change it\.

```csharp
internal sealed class NodeStepArtifact : DiGi.Node.Runtime.Interfaces.INodeStepArtifact
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepArtifact

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact')
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string)'></a>

## NodeStepArtifact\(NodePackageSerializer, Action\<NodeLogLevel,string,object\[\]\>, string, bool, string, string, string\) Constructor

Initializes a new instance of the [NodeStepArtifact](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepArtifact 'DiGi\.Node\.Worker\.Classes\.NodeStepArtifact') class\.

```csharp
public NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer nodePackageSerializer, System.Action<DiGi.Node.Runtime.Enums.NodeLogLevel,string,object?[]> action_Log, string path, bool isObject, string sha256, string? fileName, string? mediaType);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).nodePackageSerializer'></a>

`nodePackageSerializer` [NodePackageSerializer](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageSerializer 'DiGi\.Node\.Worker\.Classes\.NodePackageSerializer')

Reads the objects\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).action_Log'></a>

`action_Log` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-3 'System\.Action\`3')[DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')[,](https://learn.microsoft.com/en-us/dotnet/api/system.action-3 'System\.Action\`3')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.action-3 'System\.Action\`3')[System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-3 'System\.Action\`3')

Writes to the log of the job\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The unpacked file\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).isObject'></a>

`isObject` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it holds objects and not a file\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The label of a file, or null\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.NodeStepArtifact(DiGi.Node.Worker.Classes.NodePackageSerializer,System.Action_DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]_,string,bool,string,string,string).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type of a file, or null\.
### Properties

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.FileName'></a>

## NodeStepArtifact\.FileName Property

Gets the file name of an artifact that is a file, or null\. It is a label and never a path\.

```csharp
public string? FileName { get; }
```

Implements [FileName](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.filename 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.FileName')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.MediaType'></a>

## NodeStepArtifact\.MediaType Property

Gets the media type of an artifact that is a file, or null\.

```csharp
public string? MediaType { get; }
```

Implements [MediaType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.mediatype 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.MediaType')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.Path'></a>

## NodeStepArtifact\.Path Property

Gets the place of a file on this computer, or null for objects\.

```csharp
public string? Path { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.Sha256'></a>

## NodeStepArtifact\.Sha256 Property

Gets the id of the artifact as lower\-case hexadecimal\.

```csharp
public string Sha256 { get; }
```

Implements [Sha256](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.sha256 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.Sha256')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken)'></a>

## NodeStepArtifact\.ObjectsAsync\<T\>\(CancellationToken\) Method

Reads the objects of the artifact\. Every type in it is checked against the manifest and the files of the package before any object is made\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>?> ObjectsAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the objects, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [ObjectsAsync&lt;T&gt;\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.objectsasync--1#digi-node-runtime-interfaces-inodestepartifact-objectsasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\`\`1\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[T](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepArtifact.ObjectsAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Worker\.Classes\.NodeStepArtifact\.ObjectsAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The objects in their order, or null when the artifact is a file or holds an object of another type\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.OpenAsync(System.Threading.CancellationToken)'></a>

## NodeStepArtifact\.OpenAsync\(CancellationToken\) Method

Opens the uncompressed content of a file\. The caller disposes the stream\.

```csharp
public System.Threading.Tasks.Task<System.IO.Stream?> OpenAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.OpenAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [OpenAsync\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.openasync#digi-node-runtime-interfaces-inodestepartifact-openasync(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.OpenAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The stream, or null for an artifact of objects: those are read only through [DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync&lt;&gt;\.Threading\.CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact.objectsasync--1#digi-node-runtime-interfaces-inodestepartifact-objectsasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact\.ObjectsAsync\`\`1\(System\.Threading\.CancellationToken\)'), which checks their types\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ReadAsync_T_(int,System.Threading.CancellationToken)'></a>

## NodeStepArtifact\.ReadAsync\<T\>\(int, CancellationToken\) Method

Reads the objects when there are not too many\. Why there are none goes to the log, because the package gets only null\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<T>?> ReadAsync<T>(int maxCount, System.Threading.CancellationToken cancellationToken)
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ReadAsync_T_(int,System.Threading.CancellationToken).T'></a>

`T`

The type of the objects\.
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ReadAsync_T_(int,System.Threading.CancellationToken).maxCount'></a>

`maxCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most objects the caller takes\.

<a name='DiGi.Node.Worker.Classes.NodeStepArtifact.ReadAsync_T_(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the reading\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[T](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepArtifact.ReadAsync_T_(int,System.Threading.CancellationToken).T 'DiGi\.Node\.Worker\.Classes\.NodeStepArtifact\.ReadAsync\<T\>\(int, System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The objects, or null\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext'></a>

## NodeStepContext Class

What a running step sees of the worker\. Progress, log and checkpoints are those of every job\.

```csharp
internal sealed class NodeStepContext : DiGi.Node.Runtime.Interfaces.INodeStepContext, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepContext

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string)'></a>

## NodeStepContext\(NodeJobContext, NodePackageSerializer, NodeWorkerChannel, JsonElement, string\) Constructor

Initializes a new instance of the [NodeStepContext](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepContext 'DiGi\.Node\.Worker\.Classes\.NodeStepContext') class\.

```csharp
public NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext nodeJobContext, DiGi.Node.Worker.Classes.NodePackageSerializer nodePackageSerializer, DiGi.Node.Worker.Classes.NodeWorkerChannel nodeWorkerChannel, System.Text.Json.JsonElement jsonElement, string outputsDirectory);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string).nodeJobContext'></a>

`nodeJobContext` [NodeJobContext](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeJobContext 'DiGi\.Node\.Worker\.Classes\.NodeJobContext')

What every job has\. Its input is the parameters of the step\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string).nodePackageSerializer'></a>

`nodePackageSerializer` [NodePackageSerializer](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodePackageSerializer 'DiGi\.Node\.Worker\.Classes\.NodePackageSerializer')

Reads and writes the objects\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string).nodeWorkerChannel'></a>

`nodeWorkerChannel` [NodeWorkerChannel](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeWorkerChannel 'DiGi\.Node\.Worker\.Classes\.NodeWorkerChannel')

The way to the tray\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string).jsonElement'></a>

`jsonElement` [System\.Text\.Json\.JsonElement](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonelement 'System\.Text\.Json\.JsonElement')

The first line of the tray\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.NodeStepContext(DiGi.Node.Worker.Classes.NodeJobContext,DiGi.Node.Worker.Classes.NodePackageSerializer,DiGi.Node.Worker.Classes.NodeWorkerChannel,System.Text.Json.JsonElement,string).outputsDirectory'></a>

`outputsDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder for the outputs\.
### Properties

<a name='DiGi.Node.Worker.Classes.NodeStepContext.CancellationToken'></a>

## NodeStepContext\.CancellationToken Property

Gets the token that is cancelled when the job must stop\.

```csharp
public System.Threading.CancellationToken CancellationToken { get; }
```

Implements [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.cancellationtoken 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CancellationToken')

#### Property Value
[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.CheckpointJson'></a>

## NodeStepContext\.CheckpointJson Property

Gets the last checkpoint stored on the server for this job, or null when the job starts from the beginning\. A checkpoint is complete in itself: nothing else of an earlier run is there\.

```csharp
public string? CheckpointJson { get; }
```

Implements [CheckpointJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.checkpointjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CheckpointJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Inputs'></a>

## NodeStepContext\.Inputs Property

Gets the inputs of the step by the names of its manifest\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,DiGi.Node.Runtime.Interfaces.INodeStepInput> Inputs { get; }
```

Implements [Inputs](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.inputs 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Inputs')

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.ParametersJson'></a>

## NodeStepContext\.ParametersJson Property

Gets the parameters of the step as JSON text, already checked against the schema of its manifest\.

```csharp
public string? ParametersJson { get; }
```

Implements [ParametersJson](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.parametersjson 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ParametersJson')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.ScratchDirectory'></a>

## NodeStepContext\.ScratchDirectory Property

Gets the folder the step may write to\. It is deleted after the job\.

```csharp
public string? ScratchDirectory { get; }
```

Implements [ScratchDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.scratchdirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken)'></a>

## NodeStepContext\.AddOutputAsync\(string, object, CancellationToken\) Method

Adds a DiGi object to an output\. It throws when the manifest does not declare the output, and at a second object of an output that takes one\.

```csharp
public System.Threading.Tasks.Task AddOutputAsync(string name, object value, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).value'></a>

`value` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')

The object, an `ISerializableObject` of the DiGi\.Core the package brings\. This assembly references nothing, so it cannot name that type; the worker refuses any other object\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputAsync(string,object,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [AddOutputAsync\(string, object, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.addoutputasync#digi-node-runtime-interfaces-inodestepcontext-addoutputasync(system-string-system-object-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.AddOutputAsync\(System\.String,System\.Object,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the object is stored on this machine\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken)'></a>

## NodeStepContext\.AddOutputFileAsync\(string, string, CancellationToken\) Method

Adds a file to an output\. It throws when the manifest does not declare the output, and at a second file of an output that takes one\.

```csharp
public System.Threading.Tasks.Task AddOutputFileAsync(string name, string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file, inside [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.scratchdirectory 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ScratchDirectory')\. Its name becomes the label of the artifact\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.AddOutputFileAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [AddOutputFileAsync\(string, string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.addoutputfileasync#digi-node-runtime-interfaces-inodestepcontext-addoutputfileasync(system-string-system-string-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.AddOutputFileAsync\(System\.String,System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the file is stored on this machine\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Close()'></a>

## NodeStepContext\.Close\(\) Method

Takes no more outputs and tells the tray those with objects\.

```csharp
public void Close();
```

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Dispose()'></a>

## NodeStepContext\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[])'></a>

## NodeStepContext\.Log\(NodeLogLevel, string, object\[\]\) Method

Writes a line to the log of the job\.

```csharp
public void Log(DiGi.Node.Runtime.Enums.NodeLogLevel nodeLogLevel, string? template, params object?[] values);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).nodeLogLevel'></a>

`nodeLogLevel` [DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

The level of the line\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message template with named placeholders\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Log(DiGi.Node.Runtime.Enums.NodeLogLevel,string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values of the placeholders, in order\.

Implements [Log\(NodeLogLevel, string, object\[\]\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.log#digi-node-runtime-interfaces-inodestepcontext-log(digi-node-runtime-enums-nodeloglevel-system-string-system-object[]) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Log\(DiGi\.Node\.Runtime\.Enums\.NodeLogLevel,System\.String,System\.Object\[\]\)')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Report(long,System.Nullable_long_,string)'></a>

## NodeStepContext\.Report\(long, Nullable\<long\>, string\) Method

Reports the progress of the job\.

```csharp
public void Report(long current, System.Nullable<long> total=null, string? message=null);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Report(long,System.Nullable_long_,string).current'></a>

`current` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of finished units\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Report(long,System.Nullable_long_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of all units, or null when it is unknown\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.Report(long,System.Nullable_long_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message for the user\.

Implements [Report\(long, Nullable&lt;long&gt;, string\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.report#digi-node-runtime-interfaces-inodestepcontext-report(system-int64-system-nullable{system-int64}-system-string) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.Report\(System\.Int64,System\.Nullable\{System\.Int64\},System\.String\)')

<a name='DiGi.Node.Worker.Classes.NodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken)'></a>

## NodeStepContext\.SaveCheckpointAsync\(string, CancellationToken\) Method

Saves a checkpoint from which the job can continue on any machine\.

```csharp
public System.Threading.Tasks.Task<bool> SaveCheckpointAsync(string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint as JSON text, at most 256 KiB\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.SaveCheckpointAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SaveCheckpointAsync\(string, CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.savecheckpointasync#digi-node-runtime-interfaces-inodestepcontext-savecheckpointasync(system-string-system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.SaveCheckpointAsync\(System\.String,System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tray accepted the checkpoint for delivery; false when it is null, too large, or the job is ending\.

<a name='DiGi.Node.Worker.Classes.NodeStepContext.ToolDirectory(string)'></a>

## NodeStepContext\.ToolDirectory\(string\) Method

Gets the folder of a tool package the manifest declares\. A step may read it and start its programs, not write to it\.

```csharp
public string? ToolDirectory(string toolName);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepContext.ToolDirectory(string).toolName'></a>

`toolName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the tool without its version, for example energyplus\.

Implements [ToolDirectory\(string\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.tooldirectory#digi-node-runtime-interfaces-inodestepcontext-tooldirectory(system-string) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.ToolDirectory\(System\.String\)')

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The folder, or null when the manifest does not declare the tool\.

<a name='DiGi.Node.Worker.Classes.NodeStepInput'></a>

## NodeStepInput Class

One input of a step\.

```csharp
internal sealed class NodeStepInput : DiGi.Node.Runtime.Interfaces.INodeStepInput
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepInput

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput')
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeStepInput.NodeStepInput(System.Collections.Generic.List_DiGi.Node.Worker.Classes.NodeStepArtifact_,int,int)'></a>

## NodeStepInput\(List\<NodeStepArtifact\>, int, int\) Constructor

Initializes a new instance of the [NodeStepInput](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepInput 'DiGi\.Node\.Worker\.Classes\.NodeStepInput') class\.

```csharp
public NodeStepInput(System.Collections.Generic.List<DiGi.Node.Worker.Classes.NodeStepArtifact> nodeStepArtifacts, int expectedCount, int actualCount);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepInput.NodeStepInput(System.Collections.Generic.List_DiGi.Node.Worker.Classes.NodeStepArtifact_,int,int).nodeStepArtifacts'></a>

`nodeStepArtifacts` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeStepArtifact](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepArtifact 'DiGi\.Node\.Worker\.Classes\.NodeStepArtifact')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The artifacts in the order of the server\.

<a name='DiGi.Node.Worker.Classes.NodeStepInput.NodeStepInput(System.Collections.Generic.List_DiGi.Node.Worker.Classes.NodeStepArtifact_,int,int).expectedCount'></a>

`expectedCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of elements there should be\.

<a name='DiGi.Node.Worker.Classes.NodeStepInput.NodeStepInput(System.Collections.Generic.List_DiGi.Node.Worker.Classes.NodeStepArtifact_,int,int).actualCount'></a>

`actualCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of elements there are\.
### Properties

<a name='DiGi.Node.Worker.Classes.NodeStepInput.ActualCount'></a>

## NodeStepInput\.ActualCount Property

Gets the number of elements there are\.

```csharp
public int ActualCount { get; }
```

Implements [ActualCount](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.actualcount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ActualCount')

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.Worker.Classes.NodeStepInput.Artifacts'></a>

## NodeStepInput\.Artifacts Property

Gets the artifacts\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Runtime.Interfaces.INodeStepArtifact> Artifacts { get; }
```

Implements [Artifacts](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.artifacts 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.Artifacts')

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepartifact 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepArtifact')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.Worker.Classes.NodeStepInput.ExpectedCount'></a>

## NodeStepInput\.ExpectedCount Property

Gets the number of elements there should be\. For a step that collects the outputs of a map it is higher than [DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ActualCount](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.actualcount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ActualCount') when elements failed within the limit of the workflow\.

```csharp
public int ExpectedCount { get; }
```

Implements [ExpectedCount](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.expectedcount 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.ExpectedCount')

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.Worker.Classes.NodeStepInput.SingleAsync_T_(System.Threading.CancellationToken)'></a>

## NodeStepInput\.SingleAsync\<T\>\(CancellationToken\) Method

Reads the only object of an input that takes one\.

```csharp
public System.Threading.Tasks.Task<T?> SingleAsync<T>(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.Worker.Classes.NodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).T'></a>

`T`

The type of the object, one the manifest allows for the input\.
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SingleAsync&lt;T&gt;\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.singleasync--1#digi-node-runtime-interfaces-inodestepinput-singleasync--1(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.SingleAsync\`\`1\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[T](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepInput.SingleAsync_T_(System.Threading.CancellationToken).T 'DiGi\.Node\.Worker\.Classes\.NodeStepInput\.SingleAsync\<T\>\(System\.Threading\.CancellationToken\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The object, or null when the input does not hold exactly one or it is of another type\.

<a name='DiGi.Node.Worker.Classes.NodeStepInput.SingleFileAsync(System.Threading.CancellationToken)'></a>

## NodeStepInput\.SingleFileAsync\(CancellationToken\) Method

Puts the only file of an input that takes one on this machine, under a name the worker chooses\.

```csharp
public System.Threading.Tasks.Task<string?> SingleFileAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepInput.SingleFileAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token of the job\.

Implements [SingleFileAsync\(CancellationToken\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepinput.singlefileasync#digi-node-runtime-interfaces-inodestepinput-singlefileasync(system-threading-cancellationtoken) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepInput\.SingleFileAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The path of the file, or null when the input does not hold exactly one file\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput'></a>

## NodeStepOutput Class

One output of a step: files in a folder of its own, each told to the tray when it is complete\. All objects go into one file, because the server counts equal artifacts of an output once\.

```csharp
internal sealed class NodeStepOutput : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepOutput

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string)'></a>

## NodeStepOutput\(NodeWorkerChannel, string, bool, bool, List\<string\>, string\) Constructor

Initializes a new instance of the [NodeStepOutput](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeStepOutput 'DiGi\.Node\.Worker\.Classes\.NodeStepOutput') class\.

```csharp
public NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel nodeWorkerChannel, string name, bool isObject, bool isSingle, System.Collections.Generic.List<string> mediaTypes, string directory);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).nodeWorkerChannel'></a>

`nodeWorkerChannel` [NodeWorkerChannel](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeWorkerChannel 'DiGi\.Node\.Worker\.Classes\.NodeWorkerChannel')

The way to the tray\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name in the manifest\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).isObject'></a>

`isObject` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it takes objects and not files\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).isSingle'></a>

`isSingle` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it takes one only\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).mediaTypes'></a>

`mediaTypes` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The media types of its files\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.NodeStepOutput(DiGi.Node.Worker.Classes.NodeWorkerChannel,string,bool,bool,System.Collections.Generic.List_string_,string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder for its files, made when the first one comes\.
### Properties

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.IsObject'></a>

## NodeStepOutput\.IsObject Property

Gets a value indicating whether the output takes objects and not files\.

```csharp
public bool IsObject { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddFileAsync(string,System.Threading.CancellationToken)'></a>

## NodeStepOutput\.AddFileAsync\(string, CancellationToken\) Method

Adds a file: a copy, so the step may change or delete its own afterwards\.

```csharp
public System.Threading.Tasks.Task AddFileAsync(string path, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddFileAsync(string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddFileAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the copy\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the copy is complete\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddObjectAsync(byte[],System.Threading.CancellationToken)'></a>

## NodeStepOutput\.AddObjectAsync\(byte\[\], CancellationToken\) Method

Adds an object\.

```csharp
public System.Threading.Tasks.Task AddObjectAsync(byte[] bytes, System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddObjectAsync(byte[],System.Threading.CancellationToken).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The object as JSON\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.AddObjectAsync(byte[],System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the writing\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task that ends when the object is written\.

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.Close()'></a>

## NodeStepOutput\.Close\(\) Method

Takes nothing more, and completes and tells the file of the objects\. What is being added now is waited for\.

```csharp
public void Close();
```

<a name='DiGi.Node.Worker.Classes.NodeStepOutput.Dispose()'></a>

## NodeStepOutput\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel'></a>

## NodeWorkerChannel Class

Writes the lines of the worker to the tray\.

```csharp
internal sealed class NodeWorkerChannel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerChannel
### Constructors

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.NodeWorkerChannel(System.IO.Stream)'></a>

## NodeWorkerChannel\(Stream\) Constructor

Initializes a new instance of the [NodeWorkerChannel](DiGi.Node.Worker.Classes.md#DiGi.Node.Worker.Classes.NodeWorkerChannel 'DiGi\.Node\.Worker\.Classes\.NodeWorkerChannel') class\.

```csharp
public NodeWorkerChannel(System.IO.Stream stream);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.NodeWorkerChannel(System.IO.Stream).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The standard output of the worker\.
### Methods

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.Text(string)'></a>

## NodeWorkerChannel\.Text\(string\) Method

Gets a text the tray can read: not too long, and without half a character, which cannot be written as UTF\-8\.

```csharp
public static string? Text(string? text);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.Text(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.Write(string,System.Action_System.Text.Json.Utf8JsonWriter_)'></a>

## NodeWorkerChannel\.Write\(string, Action\<Utf8JsonWriter\>\) Method

Writes one line\. A tray that is gone is no error: Windows ends this process with it\.

```csharp
public void Write(string type, System.Action<System.Text.Json.Utf8JsonWriter>? write=null);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.Write(string,System.Action_System.Text.Json.Utf8JsonWriter_).type'></a>

`type` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the line\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.Write(string,System.Action_System.Text.Json.Utf8JsonWriter_).write'></a>

`write` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.Text\.Json\.Utf8JsonWriter](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.utf8jsonwriter 'System\.Text\.Json\.Utf8JsonWriter')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Writes the members of the line, or null for none\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(string,string,bool)'></a>

## NodeWorkerChannel\.WriteError\(string, string, bool\) Method

Writes that the job failed\.

```csharp
public void WriteError(string? errorType, string? message, bool isOutOfMemory=false);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(string,string,bool).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(string,string,bool).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why it failed\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(string,string,bool).isOutOfMemory'></a>

`isOutOfMemory` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether there was no more memory\.

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(System.Exception)'></a>

## NodeWorkerChannel\.WriteError\(Exception\) Method

Writes that the job failed\.

```csharp
public void WriteError(System.Exception exception);
```
#### Parameters

<a name='DiGi.Node.Worker.Classes.NodeWorkerChannel.WriteError(System.Exception).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

Why it failed\.