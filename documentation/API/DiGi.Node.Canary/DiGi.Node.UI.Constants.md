#### [DiGi\.Node\.Canary](DiGi.Node.Canary.Overview.md 'DiGi\.Node\.Canary\.Overview')

## DiGi\.Node\.UI\.Constants Namespace
### Classes

<a name='DiGi.Node.UI.Constants.Benchmark'></a>

## Benchmark Class

What the benchmark package and the tray agree on \(04 §3\.2\)\. The package compiles this file too\.

```csharp
internal static class Benchmark
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Benchmark
### Fields

<a name='DiGi.Node.UI.Constants.Benchmark.Result'></a>

## Benchmark\.Result Field

The result: the scores on one thread and on all threads, and the number of threads\.

```csharp
internal const string Result = "benchmark";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Benchmark.RunMilliseconds'></a>

## Benchmark\.RunMilliseconds Field

The input with the length of one of the six runs in milliseconds\. Only facts shorten it\.

```csharp
internal const string RunMilliseconds = "benchmarkMilliseconds";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Benchmark.Threads'></a>

## Benchmark\.Threads Field

The input that asks for a measurement: the number of threads\.

```csharp
internal const string Threads = "benchmarkThreads";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Benchmark.Version'></a>

## Benchmark\.Version Field

The version of the scale\. Any change of the kernel, its geometry or how the score is made raises it, because old scores no longer compare\.

```csharp
internal const int Version = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Constants.WorkerMessage'></a>

## WorkerMessage Class

The names and limits of the JSON lines between the tray and the worker \(06 §3\)\. The worker compiles this file too, so both sides always agree\.

```csharp
internal static class WorkerMessage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WorkerMessage
### Fields

<a name='DiGi.Node.UI.Constants.WorkerMessage.ActualCount'></a>

## WorkerMessage\.ActualCount Field

The number of elements an input has\.

```csharp
internal const string ActualCount = "actualCount";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Artifacts'></a>

## WorkerMessage\.Artifacts Field

The artifacts of an input\.

```csharp
internal const string Artifacts = "artifacts";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Assembly'></a>

## WorkerMessage\.Assembly Field

The assembly of the entry point\.

```csharp
internal const string Assembly = "assembly";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Cancel'></a>

## WorkerMessage\.Cancel Field

To the worker: stop, with a last checkpoint if there is one\.

```csharp
internal const string Cancel = "cancel";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Checkpoint'></a>

## WorkerMessage\.Checkpoint Field

From the worker: a checkpoint\.

```csharp
internal const string Checkpoint = "checkpoint";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.CheckpointBytes'></a>

## WorkerMessage\.CheckpointBytes Field

The largest size of a checkpoint in bytes\.

```csharp
internal const string CheckpointBytes = "checkpointBytes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.CheckpointJson'></a>

## WorkerMessage\.CheckpointJson Field

The checkpoint to continue from\.

```csharp
internal const string CheckpointJson = "checkpointJson";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.CheckpointSaved'></a>

## WorkerMessage\.CheckpointSaved Field

To the worker: the checkpoint of this number and all before it were accepted\.

```csharp
internal const string CheckpointSaved = "checkpointSaved";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Current'></a>

## WorkerMessage\.Current Field

The number of finished units\.

```csharp
internal const string Current = "current";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.EntryType'></a>

## WorkerMessage\.EntryType Field

The type of the entry point\.

```csharp
internal const string EntryType = "entryType";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Error'></a>

## WorkerMessage\.Error Field

From the worker: the job failed\.

```csharp
internal const string Error = "error";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.ErrorType'></a>

## WorkerMessage\.ErrorType Field

The type of an error\.

```csharp
internal const string ErrorType = "errorType";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.ExpectedCount'></a>

## WorkerMessage\.ExpectedCount Field

The number of elements an input should have\.

```csharp
internal const string ExpectedCount = "expectedCount";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.FileName'></a>

## WorkerMessage\.FileName Field

The label of a file, or null for objects\.

```csharp
internal const string FileName = "fileName";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Files'></a>

## WorkerMessage\.Files Field

The files of the package: the path in the manifest and the path on this computer\.

```csharp
internal const string Files = "files";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Id'></a>

## WorkerMessage\.Id Field

The number of a checkpoint\.

```csharp
internal const string Id = "id";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Inputs'></a>

## WorkerMessage\.Inputs Field

The inputs of a step, in the order of the request\.

```csharp
internal const string Inputs = "inputs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.IsObject'></a>

## WorkerMessage\.IsObject Field

Whether an input or output holds objects and not files\.

```csharp
internal const string IsObject = "isObject";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.IsSingle'></a>

## WorkerMessage\.IsSingle Field

Whether an output takes one only\.

```csharp
internal const string IsSingle = "isSingle";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.IsStep'></a>

## WorkerMessage\.IsStep Field

Whether the package is a step and not a task\.

```csharp
internal const string IsStep = "isStep";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Json'></a>

## WorkerMessage\.Json Field

The input, checkpoint or result as JSON text\.

```csharp
internal const string Json = "json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Level'></a>

## WorkerMessage\.Level Field

The level of a log line, as a number\.

```csharp
internal const string Level = "level";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.LineBytes'></a>

## WorkerMessage\.LineBytes Field

The largest size of one line in bytes: the largest result with room for its escaped quotes\.

```csharp
internal const int LineBytes = 4194304;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Log'></a>

## WorkerMessage\.Log Field

From the worker: a line for the log of the job\.

```csharp
internal const string Log = "log";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.MediaType'></a>

## WorkerMessage\.MediaType Field

The media type of a file, or null for objects\.

```csharp
internal const string MediaType = "mediaType";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.MediaTypes'></a>

## WorkerMessage\.MediaTypes Field

The media types an output takes; none for objects\.

```csharp
internal const string MediaTypes = "mediaTypes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Message'></a>

## WorkerMessage\.Message Field

The text of a progress, a log line or an error\.

```csharp
internal const string Message = "message";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Name'></a>

## WorkerMessage\.Name Field

The name of an input or output in the manifest\.

```csharp
internal const string Name = "name";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.OutOfMemory'></a>

## WorkerMessage\.OutOfMemory Field

Whether the job failed because it got no more memory\.

```csharp
internal const string OutOfMemory = "outOfMemory";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Output'></a>

## WorkerMessage\.Output Field

From the worker: a file of an output is complete\.

```csharp
internal const string Output = "output";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.OutputFiles'></a>

## WorkerMessage\.OutputFiles Field

The most files one output of a step may take\.

```csharp
internal const int OutputFiles = 1000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Outputs'></a>

## WorkerMessage\.Outputs Field

The outputs a step may give, in the order of the manifest\. The number of an output names its folder\.

```csharp
internal const string Outputs = "outputs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.OutputsDirectory'></a>

## WorkerMessage\.OutputsDirectory Field

The folder of the finished outputs, inside the folder the job may write to\.

```csharp
internal const string OutputsDirectory = "outputs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Path'></a>

## WorkerMessage\.Path Field

The place of an unpacked artifact on this computer\.

```csharp
internal const string Path = "path";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Progress'></a>

## WorkerMessage\.Progress Field

From the worker: the progress of the job\.

```csharp
internal const string Progress = "progress";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Result'></a>

## WorkerMessage\.Result Field

From the worker: the job finished\.

```csharp
internal const string Result = "result";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.ResultBytes'></a>

## WorkerMessage\.ResultBytes Field

The largest size of the result in bytes\.

```csharp
internal const string ResultBytes = "resultBytes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Sandbox'></a>

## WorkerMessage\.Sandbox Field

The sandbox the worker found itself in\.

```csharp
internal const string Sandbox = "sandbox";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.ScratchDirectory'></a>

## WorkerMessage\.ScratchDirectory Field

The folder the job may write to\.

```csharp
internal const string ScratchDirectory = "scratchDirectory";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Sha256'></a>

## WorkerMessage\.Sha256 Field

The id of an artifact\.

```csharp
internal const string Sha256 = "sha256";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Start'></a>

## WorkerMessage\.Start Field

To the worker: the job to run\.

```csharp
internal const string Start = "start";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Started'></a>

## WorkerMessage\.Started Field

From the worker: it runs, in this sandbox\.

```csharp
internal const string Started = "started";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Total'></a>

## WorkerMessage\.Total Field

The number of all units\.

```csharp
internal const string Total = "total";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.WorkerMessage.Type'></a>

## WorkerMessage\.Type Field

The member that names the type of a line\.

```csharp
internal const string Type = "type";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')