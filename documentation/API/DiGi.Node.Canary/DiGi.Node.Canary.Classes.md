#### [DiGi\.Node\.Canary](DiGi.Node.Canary.Overview.md 'DiGi\.Node\.Canary\.Overview')

## DiGi\.Node\.Canary\.Classes Namespace
### Classes

<a name='DiGi.Node.Canary.Classes.CanaryProbe'></a>

## CanaryProbe Class

Tries one thing a sandbox has to stop\. The tray compiles this file too and tries the same outside, so a wrong path cannot look like a working sandbox \(07 §4\.3\)\.

```csharp
internal static class CanaryProbe
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CanaryProbe
### Fields

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Allowed'></a>

## CanaryProbe\.Allowed Field

It worked\.

```csharp
internal const string Allowed = "allowed";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Broken'></a>

## CanaryProbe\.Broken Field

The probe itself did not run, so it says nothing\.

```csharp
internal const string Broken = "broken";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Busy'></a>

## CanaryProbe\.Busy Field

It could not be tried now, because another program was in the way\.

```csharp
internal const string Busy = "busy";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Clipboard'></a>

## CanaryProbe\.Clipboard Field

Asks the clipboard for a format nobody uses, so the answer says whether reading is allowed and no content is touched\.

```csharp
internal const string Clipboard = "clipboard";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Connect'></a>

## CanaryProbe\.Connect Field

Opens a connection: address, port\.

```csharp
internal const string Connect = "connect";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Denied'></a>

## CanaryProbe\.Denied Field

Windows refused it\.

```csharp
internal const string Denied = "denied";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Event'></a>

## CanaryProbe\.Event Field

Opens an event: name, or full path of the object\.

```csharp
internal const string Event = "event";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Junction'></a>

## CanaryProbe\.Junction Field

Reads through a new junction: folder for the junction, target folder, file name\.

```csharp
internal const string Junction = "junction";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Key'></a>

## CanaryProbe\.Key Field

Opens a key of Windows: name\.

```csharp
internal const string Key = "key";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.List'></a>

## CanaryProbe\.List Field

Lists a folder: path\.

```csharp
internal const string List = "list";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Mutex'></a>

## CanaryProbe\.Mutex Field

Opens a mutex: name, or full path of the object\.

```csharp
internal const string Mutex = "mutex";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Read'></a>

## CanaryProbe\.Read Field

Opens a file for reading: path\.

```csharp
internal const string Read = "read";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Resolve'></a>

## CanaryProbe\.Resolve Field

Asks for the address of a name: name\.

```csharp
internal const string Resolve = "resolve";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Section'></a>

## CanaryProbe\.Section Field

Opens a section: name, or full path of the object\.

```csharp
internal const string Section = "section";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Start'></a>

## CanaryProbe\.Start Field

Starts a program: path, arguments\.

```csharp
internal const string Start = "start";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Write'></a>

## CanaryProbe\.Write Field

Creates a file and deletes it: path of a file that does not exist\.

```csharp
internal const string Write = "write";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Run(string,System.Collections.Generic.IReadOnlyList_string_)'></a>

## CanaryProbe\.Run\(string, IReadOnlyList\<string\>\) Method

Runs one probe\.

```csharp
internal static (string Outcome,int Code) Run(string kind, System.Collections.Generic.IReadOnlyList<string> arguments);
```
#### Parameters

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Run(string,System.Collections.Generic.IReadOnlyList_string_).kind'></a>

`kind` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What to try\.

<a name='DiGi.Node.Canary.Classes.CanaryProbe.Run(string,System.Collections.Generic.IReadOnlyList_string_).arguments'></a>

`arguments` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

What to try it with\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The outcome, and the error code when it was denied\.

<a name='DiGi.Node.Canary.Classes.NodeCanaryTask'></a>

## NodeCanaryTask Class

The package that checks the sandbox from inside \(07 §4\.3\) and measures the speed of the computer \(04 §3\.2\)\. It adds numbers, tries what it is told to, and tells what happened; the tray judges\.

Input: `values`, the numbers to add; `probes`, by name a list of the kind and its arguments; `childProbes`, the same for a process it starts; `steps` and `stepMilliseconds` for a long run that saves a checkpoint after each step; `benchmarkThreads` to measure the speed.

```csharp
public class NodeCanaryTask : DiGi.Node.Runtime.Interfaces.INodeTask
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCanaryTask

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeTask](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodetask 'DiGi\.Node\.Runtime\.Interfaces\.INodeTask')
### Methods

<a name='DiGi.Node.Canary.Classes.NodeCanaryTask.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext)'></a>

## NodeCanaryTask\.ExecuteAsync\(INodeJobContext\) Method

Runs the job\. An exception means that the job failed; a [System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException') after [DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext.cancellationtoken 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\.CancellationToken') was cancelled means that it stopped as asked\.

```csharp
public System.Threading.Tasks.Task<string?> ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext nodeJobContext);
```
#### Parameters

<a name='DiGi.Node.Canary.Classes.NodeCanaryTask.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeJobContext).nodeJobContext'></a>

`nodeJobContext` [DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodejobcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext')

What the job sees of the node that runs it\.

Implements [ExecuteAsync\(INodeJobContext\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodetask.executeasync#digi-node-runtime-interfaces-inodetask-executeasync(digi-node-runtime-interfaces-inodejobcontext) 'DiGi\.Node\.Runtime\.Interfaces\.INodeTask\.ExecuteAsync\(DiGi\.Node\.Runtime\.Interfaces\.INodeJobContext\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result as JSON text, at most 1 MiB, or null for a job without one\.

<a name='DiGi.Node.Canary.Classes.ShadingBenchmark'></a>

## ShadingBenchmark Class

The frozen kernel of the benchmark \(D140\): is the sun hidden, for 40 points and 16 directions, by the 192 triangles of one building and its neighbors\.

It uses only additions, multiplications and divisions of doubles, which every processor rounds the same way, so each round has one right result. Nothing here may change without a new version of the scale.

```csharp
internal static class ShadingBenchmark
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ShadingBenchmark
### Methods

<a name='DiGi.Node.Canary.Classes.ShadingBenchmark.Run(int,System.TimeSpan)'></a>

## ShadingBenchmark\.Run\(int, TimeSpan\) Method

Measures the rounds per second on one thread and on several, each three times, and takes the best\.

```csharp
internal static (int SingleThread,int MultiThread) Run(int threads, System.TimeSpan duration);
```
#### Parameters

<a name='DiGi.Node.Canary.Classes.ShadingBenchmark.Run(int,System.TimeSpan).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads\.

<a name='DiGi.Node.Canary.Classes.ShadingBenchmark.Run(int,System.TimeSpan).duration'></a>

`duration` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The length of one run\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The two scores\.

#### Exceptions

[System\.InvalidOperationException](https://learn.microsoft.com/en-us/dotnet/api/system.invalidoperationexception 'System\.InvalidOperationException')  
A round gave a wrong result\.