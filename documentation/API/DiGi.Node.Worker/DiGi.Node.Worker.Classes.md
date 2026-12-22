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