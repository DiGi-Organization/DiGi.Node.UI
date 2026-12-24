#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Constants Namespace
### Classes

<a name='DiGi.Node.UI.Constants.Address'></a>

## Address Class

The web addresses the tray application opens\.

```csharp
public static class Address
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Address
### Fields

<a name='DiGi.Node.UI.Constants.Address.Nodes'></a>

## Address\.Nodes Field

The page that lists the machines of the signed\-in user\.

```csharp
public const string Nodes = "https://gis.digiproject.uk/settings/nodes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Address.PairingPath'></a>

## Address\.PairingPath Field

The path of the pairing page of the web application\.

```csharp
public const string PairingPath = "/settings/nodes/pair";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Argument'></a>

## Argument Class

The command line arguments of the tray application\.

```csharp
public static class Argument
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Argument
### Fields

<a name='DiGi.Node.UI.Constants.Argument.Autostart'></a>

## Argument\.Autostart Field

The argument the Run entry carries: Windows started the application, so the window is not shown\.

```csharp
public const string Autostart = "--autostart";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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

<a name='DiGi.Node.UI.Constants.DirectoryName'></a>

## DirectoryName Class

The names of the folders of the tray application\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.Node.UI.Constants.DirectoryName.Artifacts'></a>

## DirectoryName\.Artifacts Field

The folder of the cached input files and unfinished downloads of them, inside the data folder\. Closed to sandboxes\.

```csharp
public const string Artifacts = "artifacts";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Canary'></a>

## DirectoryName\.Canary Field

The folder of the sandbox self\-check, inside the data folder\. It exists only while the check runs\.

```csharp
public const string Canary = "canary";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Claims'></a>

## DirectoryName\.Claims Field

The folder of the claims of the held jobs, inside the data folder; a restarted tray starts the worker again from it\. It is not inside a job folder, which the job can write\.

```csharp
public const string Claims = "claims";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Data'></a>

## DirectoryName\.Data Field

The data folder under the local application data of the user\. It is separate from the install folder, which a repair or an uninstall deletes \(D6\)\.

```csharp
public const string Data = "DiGi.Node.Data";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Downloads'></a>

## DirectoryName\.Downloads Field

The folder of the downloaded inputs of a job that is not the owner's, inside its job folder\. Closed to sandboxes and deleted before the job starts\.

```csharp
public const string Downloads = "downloads";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Files'></a>

## DirectoryName\.Files Field

The folder of the unpacked package files, inside the data folder\. Sandboxes can read it\.

```csharp
public const string Files = "files";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Inputs'></a>

## DirectoryName\.Inputs Field

The folder of the checked and unpacked inputs of a step, inside its job folder\. Only the sandbox of that job can read it\.

```csharp
public const string Inputs = "inputs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Jobs'></a>

## DirectoryName\.Jobs Field

The folder of the job folders, inside the data folder\.

```csharp
public const string Jobs = "jobs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Logs'></a>

## DirectoryName\.Logs Field

The folder of the log files, inside the data folder; the shared logger writes there\.

```csharp
public const string Logs = "logs";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Outbox'></a>

## DirectoryName\.Outbox Field

The folder of the final transitions the server has not confirmed, inside the data folder\.

```csharp
public const string Outbox = "outbox";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Packages'></a>

## DirectoryName\.Packages Field

The folder of the downloaded packages and unfinished downloads, inside the data folder\. Closed to sandboxes\.

```csharp
public const string Packages = "packages";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Rejected'></a>

## DirectoryName\.Rejected Field

The folder of the refused final transitions, inside [Outbox](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.DirectoryName.Outbox 'DiGi\.Node\.UI\.Constants\.DirectoryName\.Outbox')\.

```csharp
public const string Rejected = "rejected";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName.Tools'></a>

## DirectoryName\.Tools Field

The folder of the native tools of packages, inside the data folder\. Sandboxes can read it and start what is in it, and never write to it\.

```csharp
public const string Tools = "tools";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileExtension'></a>

## FileExtension Class

The extensions of files in the data folder\.

```csharp
public static class FileExtension
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileExtension
### Fields

<a name='DiGi.Node.UI.Constants.FileExtension.Artifact'></a>

## FileExtension\.Artifact Field

A stored artifact: its content as a gzip file, named by its id\.

```csharp
public const string Artifact = ".gz";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName'></a>

## FileName Class

The names of the files in the data folder\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.UI.Constants.FileName.Benchmark'></a>

## FileName\.Benchmark Field

The last benchmark and the computer it was measured on\.

```csharp
public const string Benchmark = "benchmark.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Canary'></a>

## FileName\.Canary Field

The package of the self\-check and the benchmark, in the folder of the program\.

```csharp
public const string Canary = "DiGi.Node.Canary.dll";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Events'></a>

## FileName\.Events Field

The events about this machine of the last 30 days, the list the window shows; it holds no secret\.

```csharp
public const string Events = "events.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Identity'></a>

## FileName\.Identity Field

The node id and the names of the node keys; it holds no secret\.

```csharp
public const string Identity = "identity.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.JobLog'></a>

## FileName\.JobLog Field

The local copy of the log of a job, in the part of its folder the job cannot reach\.

```csharp
public const string JobLog = "job.log";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Journal'></a>

## FileName\.Journal Field

The jobs this computer holds \(16 §6\.1\); it holds no secret\.

```csharp
public const string Journal = "journal.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.KeyList'></a>

## FileName\.KeyList Field

The newest list of server keys, as a release key signed it \(07 §5\); it holds no secret\. Outside the program folder, so that an update or a repair brings no older one back\.

```csharp
public const string KeyList = "keylist.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Settings'></a>

## FileName\.Settings Field

The settings of the tray application; it holds no secret\.

```csharp
public const string Settings = "settings.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.State'></a>

## FileName\.State Field

What the tray remembers between starts and the user does not set; it holds no secret\.

```csharp
public const string State = "state.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Upload'></a>

## FileName\.Upload Field

How far the uploads of a waiting job have come, in its folder in the outbox\.

```csharp
public const string Upload = "upload.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Worker'></a>

## FileName\.Worker Field

The program that runs one job, in the folder of the program\.

```csharp
public const string Worker = "DiGi.Node.Worker.exe";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.KeyName'></a>

## KeyName Class

The names of the node keys in the Windows key storage \(08 §5\)\.

```csharp
public static class KeyName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → KeyName
### Fields

<a name='DiGi.Node.UI.Constants.KeyName.Prefix'></a>

## KeyName\.Prefix Field

The first characters of every node key name\.

```csharp
public const string Prefix = "DiGi.Node-";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ObjectName'></a>

## ObjectName Class

The names of the objects all Windows profiles of one computer share \(15 §10\)\.

```csharp
public static class ObjectName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ObjectName
### Fields

<a name='DiGi.Node.UI.Constants.ObjectName.PackageCacheCapability'></a>

## ObjectName\.PackageCacheCapability Field

The capability that opens the package cache to a sandbox \(07 §4\.1\)\.

```csharp
public const string PackageCacheCapability = "DiGi.Node.PackageCache";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ObjectName.Run'></a>

## ObjectName\.Run Field

The mutex the profile that runs jobs holds\.

```csharp
public const string Run = "Global\DiGi.Node.Run";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ObjectName.RunWaiting'></a>

## ObjectName\.RunWaiting Field

The manual\-reset event a waiting profile sets\.

```csharp
public const string RunWaiting = "Global\DiGi.Node.Run.Waiting";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ObjectName.SandboxProfilePrefix'></a>

## ObjectName\.SandboxProfilePrefix Field

The start of the name of every sandbox profile; the number of the job follows\.

```csharp
public const string SandboxProfilePrefix = "DiGi.Node.Worker.";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ProductName'></a>

## ProductName Class

The name all names on a computer start with: folders, registry values, keys and shared objects\.

```csharp
public static class ProductName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ProductName
### Fields

<a name='DiGi.Node.UI.Constants.ProductName.Id'></a>

## ProductName\.Id Field

The id of the package and the start of every name on the computer\.

```csharp
public const string Id = "DiGi.Node";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName'></a>

## RegistryName Class

The registry names the tray application uses under HKEY\_CURRENT\_USER\.

```csharp
public static class RegistryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → RegistryName
### Fields

<a name='DiGi.Node.UI.Constants.RegistryName.ApplicationUserModelId'></a>

## RegistryName\.ApplicationUserModelId Field

The application user model id of the toasts of this application\.

```csharp
public const string ApplicationUserModelId = "DiGi.Node.UI";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName.ApplicationUserModelSubKey'></a>

## RegistryName\.ApplicationUserModelSubKey Field

The sub key under which Windows looks up the applications that show notifications\.

```csharp
public const string ApplicationUserModelSubKey = "Software\Classes\AppUserModelId";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName.RunSubKey'></a>

## RegistryName\.RunSubKey Field

The sub key whose values Windows starts when the user signs in\.

```csharp
public const string RunSubKey = "Software\Microsoft\Windows\CurrentVersion\Run";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName.RunValue'></a>

## RegistryName\.RunValue Field

The name of the value of this application in [RunSubKey](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.RegistryName.RunSubKey 'DiGi\.Node\.UI\.Constants\.RegistryName\.RunSubKey')\.

```csharp
public const string RunValue = "DiGi.Node.UI";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ResourceName'></a>

## ResourceName Class

The resources embedded in the tray application\.

```csharp
public static class ResourceName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ResourceName
### Fields

<a name='DiGi.Node.UI.Constants.ResourceName.HighContrast'></a>

## ResourceName\.HighContrast Field

The address of the palette for a contrast theme of Windows\.

```csharp
public const string HighContrast = "/DiGi.Node.UI;component/Themes/HighContrast.xaml";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ResourceName.Icon'></a>

## ResourceName\.Icon Field

The pack address of the tray and application icon\.

```csharp
public const string Icon = "pack://application:,,,/DiGi.Node.UI;component/Resources/DiGi.Node.ico";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName'></a>

## RouteName Class

The routes of the node web API the tray calls, relative to the base address \(04 §2\)\.

```csharp
public static class RouteName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → RouteName
### Fields

<a name='DiGi.Node.UI.Constants.RouteName.Events'></a>

## RouteName\.Events Field

Lists the events about this machine after a serial, oldest first; asked with GET \(04 §3\)\.

```csharp
public const string Events = "node/events";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.Heartbeat'></a>

## RouteName\.Heartbeat Field

Reports the state of the machine and takes the answer back \(04 §3\)\.

```csharp
public const string Heartbeat = "node/heartbeat";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobAbandon'></a>

## RouteName\.JobAbandon Field

Gives a job back; `{0}` is the id of the job\.

```csharp
public const string JobAbandon = "node/jobs/{0}/abandon";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobArtifact'></a>

## RouteName\.JobArtifact Field

Downloads an input of a job; `{0}` is the id of the job, `{1}` the id of the artifact\.

```csharp
public const string JobArtifact = "node/jobs/{0}/artifacts/{1}";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobArtifactCommit'></a>

## RouteName\.JobArtifactCommit Field

Ends an upload; `{0}` is the id of the job, `{1}` of the upload\.

```csharp
public const string JobArtifactCommit = "node/jobs/{0}/artifacts/uploads/{1}/commit";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobArtifactPart'></a>

## RouteName\.JobArtifactPart Field

Takes one part of an upload with PUT; `{0}` is the id of the job, `{1}` of the upload, `{2}` the number of the part\.

```csharp
public const string JobArtifactPart = "node/jobs/{0}/artifacts/uploads/{1}/parts/{2}";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobArtifactUploads'></a>

## RouteName\.JobArtifactUploads Field

Starts the upload of an output; `{0}` is the id of the job\.

```csharp
public const string JobArtifactUploads = "node/jobs/{0}/artifacts/uploads";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobCanceled'></a>

## RouteName\.JobCanceled Field

Acknowledges a cancellation or reports one made at the machine; `{0}` is the id of the job\.

```csharp
public const string JobCanceled = "node/jobs/{0}/canceled";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobClaim'></a>

## RouteName\.JobClaim Field

Claims the next job this machine may run \(04 §4\)\.

```csharp
public const string JobClaim = "node/jobs/claim";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobComplete'></a>

## RouteName\.JobComplete Field

Delivers the result of a job; `{0}` is the id of the job\.

```csharp
public const string JobComplete = "node/jobs/{0}/complete";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobDeliver'></a>

## RouteName\.JobDeliver Field

Asks for a token to upload the outputs of a job with; `{0}` is the id of the job\.

```csharp
public const string JobDeliver = "node/jobs/{0}/deliver";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobFail'></a>

## RouteName\.JobFail Field

Reports that a job failed; `{0}` is the id of the job\.

```csharp
public const string JobFail = "node/jobs/{0}/fail";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobProgress'></a>

## RouteName\.JobProgress Field

Reports the progress of a job and renews its lease; `{0}` is the id of the job\.

```csharp
public const string JobProgress = "node/jobs/{0}/progress";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobResume'></a>

## RouteName\.JobResume Field

Takes an interrupted job back; `{0}` is the id of the job\.

```csharp
public const string JobResume = "node/jobs/{0}/resume";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.JobStart'></a>

## RouteName\.JobStart Field

Says that the worker of a job starts; `{0}` is the id of the job\.

```csharp
public const string JobStart = "node/jobs/{0}/start";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.KeyRotation'></a>

## RouteName\.KeyRotation Field

Registers a new node key as pending\.

```csharp
public const string KeyRotation = "node/key/rotate";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.KeyRotationConfirm'></a>

## RouteName\.KeyRotationConfirm Field

Confirms the pending node key\.

```csharp
public const string KeyRotationConfirm = "node/key/rotate/confirm";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.Package'></a>

## RouteName\.Package Field

The ZIP of a package this machine has a job of, followed by its SHA\-256\.

```csharp
public const string Package = "node/packages/";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.PackageManifest'></a>

## RouteName\.PackageManifest Field

The end of the route of the signed manifest, after [Package](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.RouteName.Package 'DiGi\.Node\.UI\.Constants\.RouteName\.Package') and the SHA\-256 of the ZIP\.

```csharp
public const string PackageManifest = "/manifest";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.Pairing'></a>

## RouteName\.Pairing Field

Starts a pairing\.

```csharp
public const string Pairing = "node/pairings";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.PairingToken'></a>

## RouteName\.PairingToken Field

Polls for the result of a pairing\.

```csharp
public const string PairingToken = "node/pairings/token";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.SelfRemove'></a>

## RouteName\.SelfRemove Field

Removes this machine from the account, signed by its node key\.

```csharp
public const string SelfRemove = "node/nodes/self/remove";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.Session'></a>

## RouteName\.Session Field

Opens a session\.

```csharp
public const string Session = "node/session";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RouteName.SessionChallenge'></a>

## RouteName\.SessionChallenge Field

Asks for a challenge to sign\.

```csharp
public const string SessionChallenge = "node/session/challenge";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Timing'></a>

## Timing Class

The periods and counts of the connection of the tray to the server\.

```csharp
public static class Timing
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Timing
### Fields

<a name='DiGi.Node.UI.Constants.Timing.Abandon'></a>

## Timing\.Abandon Field

The longest time an `abandon` before a shutdown, a sleep or an exit is waited for \(16 §6\.3\)\.

```csharp
public static readonly TimeSpan Abandon;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.ActivityWatch'></a>

## Timing\.ActivityWatch Field

How often the local activity is looked at while a heartbeat is held\.

```csharp
public static readonly TimeSpan ActivityWatch;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.AnimationFrame'></a>

## Timing\.AnimationFrame Field

How long one frame of the tray icon shows while a job runs\.

```csharp
public static readonly TimeSpan AnimationFrame;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.ArtifactCommit'></a>

## Timing\.ArtifactCommit Field

The longest time the end of an upload may take: the server checks the whole content before it answers\. Longer than the 100 seconds after which the proxy before the server gives up\.

```csharp
public static readonly TimeSpan ArtifactCommit;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.BenchmarkAge'></a>

## Timing\.BenchmarkAge Field

The age of a benchmark from which the computer is measured again \(D60\)\.

```csharp
public static readonly TimeSpan BenchmarkAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.BenchmarkQuiet'></a>

## Timing\.BenchmarkQuiet Field

How long the computer must have been quiet before it is measured \(04 §3\.2\)\.

```csharp
public static readonly TimeSpan BenchmarkQuiet;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.BenchmarkRetry'></a>

## Timing\.BenchmarkRetry Field

The pause after a measurement that failed\.

```csharp
public static readonly TimeSpan BenchmarkRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.BenchmarkTurnRetry'></a>

## Timing\.BenchmarkTurnRetry Field

The pause of a measurement that found another Windows profile running jobs\.

```csharp
public static readonly TimeSpan BenchmarkTurnRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.CancelGrace'></a>

## Timing\.CancelGrace Field

The time a canceled job has to stop by itself before it is killed \(04 §5\)\.

```csharp
public static readonly TimeSpan CancelGrace;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Checkpoint'></a>

## Timing\.Checkpoint Field

The shortest time between two checkpoints sent for one job \(16 §4\)\.

```csharp
public static readonly TimeSpan Checkpoint;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Collect'></a>

## Timing\.Collect Field

The longest time the outputs of a finished step are checked and packed\. A job can leave files that take almost no disk and no end of time\.

```csharp
public static readonly TimeSpan Collect;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.DownloadStall'></a>

## Timing\.DownloadStall Field

How long a download or an upload may go without a byte before it counts as broken \(16 §8\.2\)\. There is no limit for the whole transfer\.

```csharp
public static readonly TimeSpan DownloadStall;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.EarlyAnswer'></a>

## Timing\.EarlyAnswer Field

A long poll answered sooner than this, or sooner than half of the hold asked, was not held\.

```csharp
public static readonly TimeSpan EarlyAnswer;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.EarlyAnswerPause'></a>

## Timing\.EarlyAnswerPause Field

The pause after the first long poll that was not held; a second one in a row waits as long as a plain heartbeat\.

```csharp
public static readonly TimeSpan EarlyAnswerPause;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.EventRetention'></a>

## Timing\.EventRetention Field

How long the tray keeps the events about this machine \(08 §2\)\.

```csharp
public static readonly TimeSpan EventRetention;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstDownloadRetry'></a>

## Timing\.FirstDownloadRetry Field

The longest first pause before a broken download goes on\.

```csharp
public static readonly TimeSpan FirstDownloadRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstHeldRetry'></a>

## Timing\.FirstHeldRetry Field

The first wait after a failed request while a job is held \(08 §3\)\.

```csharp
public static readonly TimeSpan FirstHeldRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstMaxWaitSeconds'></a>

## Timing\.FirstMaxWaitSeconds Field

The long\-poll hold assumed until the server has answered once \(04 §3\.3\)\.

```csharp
public const int FirstMaxWaitSeconds = 10;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Constants.Timing.FirstOutboxRetry'></a>

## Timing\.FirstOutboxRetry Field

The first pause after a final transition that was not accepted, doubled with every failure in a row \(16 §8\.2\)\.

```csharp
public static readonly TimeSpan FirstOutboxRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstRetry'></a>

## Timing\.FirstRetry Field

The first pause after a failed session, doubled with every failure in a row\.

```csharp
public static readonly TimeSpan FirstRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstRotationRetry'></a>

## Timing\.FirstRotationRetry Field

The first pause after a failed key rotation, doubled with every failure in a row\.

```csharp
public static readonly TimeSpan FirstRotationRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.FirstUpdateRetry'></a>

## Timing\.FirstUpdateRetry Field

The first pause after a look for an update that failed, doubled with every failure in a row\.

```csharp
public static readonly TimeSpan FirstUpdateRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.JobRequest'></a>

## Timing\.JobRequest Field

The longest time one request of a job route may take \(16 §7, the control channel\)\.

```csharp
public static readonly TimeSpan JobRequest;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.JobTick'></a>

## Timing\.JobTick Field

The pause between two looks at the jobs and at the conditions of the machine\.

```csharp
public static readonly TimeSpan JobTick;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.KeyRotationDue'></a>

## Timing\.KeyRotationDue Field

The age of a node key from which it is rotated, one day before the server refuses it \(04 §2\.1 rule 6\)\.

```csharp
public static readonly TimeSpan KeyRotationDue;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LeaseRenewal'></a>

## Timing\.LeaseRenewal Field

The longest time between two progress reports of one job: the lease renewal \(16 §7\)\.

```csharp
public static readonly TimeSpan LeaseRenewal;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LogSweep'></a>

## Timing\.LogSweep Field

How often the tray sweeps its log files while it runs\.

```csharp
public static readonly TimeSpan LogSweep;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestDownloadRetry'></a>

## Timing\.LongestDownloadRetry Field

The longest pause before a broken download goes on\.

```csharp
public static readonly TimeSpan LongestDownloadRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestHeldRetry'></a>

## Timing\.LongestHeldRetry Field

The longest wait between attempts while a job is held\.

```csharp
public static readonly TimeSpan LongestHeldRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestOutboxRetry'></a>

## Timing\.LongestOutboxRetry Field

The longest pause between two tries of a final transition or of a resume \(16 §8\.2\)\.

```csharp
public static readonly TimeSpan LongestOutboxRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestPairingRetry'></a>

## Timing\.LongestPairingRetry Field

The longest pause between two polls of a pairing that gets no usable answer; short, because a lost answer is repeated only for two minutes \(04 §2\.1 rule 4\)\.

```csharp
public static readonly TimeSpan LongestPairingRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestRetry'></a>

## Timing\.LongestRetry Field

The longest pause between two tries of an offline machine\.

```csharp
public static readonly TimeSpan LongestRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestRetryAfter'></a>

## Timing\.LongestRetryAfter Field

The longest wait a `Retry-After` of the server is followed for\.

```csharp
public static readonly TimeSpan LongestRetryAfter;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestRotationRetry'></a>

## Timing\.LongestRotationRetry Field

The longest pause between two tries of a key rotation\.

```csharp
public static readonly TimeSpan LongestRotationRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LongestUpdateRetry'></a>

## Timing\.LongestUpdateRetry Field

The longest pause after a look for an update that failed\.

```csharp
public static readonly TimeSpan LongestUpdateRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Loop'></a>

## Timing\.Loop Field

The pause between two rounds of the background loop\.

```csharp
public static readonly TimeSpan Loop;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.LowMemoryInterrupt'></a>

## Timing\.LowMemoryInterrupt Field

How long less than half of the free memory the settings ask for must last before the newest job is interrupted \(06 §3\.2\)\.

```csharp
public static readonly TimeSpan LowMemoryInterrupt;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.OfflineRefresh'></a>

## Timing\.OfflineRefresh Field

How often the time an offline job has left is shown anew\.

```csharp
public static readonly TimeSpan OfflineRefresh;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.OutputAge'></a>

## Timing\.OutputAge Field

The age from which the server is asked whether it still has the outputs of a job\. It deletes those of an ended job after a day\.

```csharp
public static readonly TimeSpan OutputAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.OutputRecheck'></a>

## Timing\.OutputRecheck Field

How long outputs count as delivered while the end of their job is not accepted; then they are looked at again\.

```csharp
public static readonly TimeSpan OutputRecheck;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.OutputStall'></a>

## Timing\.OutputStall Field

How long uploads that do not come further still keep the computer awake\.

```csharp
public static readonly TimeSpan OutputStall;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.PackageAge'></a>

## Timing\.PackageAge Field

How long a package nobody uses stays in the cache \(08 §8\)\.

```csharp
public static readonly TimeSpan PackageAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.PartialAge'></a>

## Timing\.PartialAge Field

How long an unfinished download is kept to be continued\.

```csharp
public static readonly TimeSpan PartialAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Progress'></a>

## Timing\.Progress Field

The shortest time between two progress reports of one job \(04 §4\)\.

```csharp
public static readonly TimeSpan Progress;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.RefusalsBeforeRefused'></a>

## Timing\.RefusalsBeforeRefused Field

The number of refused sessions in a row, each with a fresh challenge, after which the machine counts as removed\.

```csharp
public const int RefusalsBeforeRefused = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Constants.Timing.RefusedRetry'></a>

## Timing\.RefusedRetry Field

The pause between two tries of a refused machine\.

```csharp
public static readonly TimeSpan RefusedRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.RejectedOutbox'></a>

## Timing\.RejectedOutbox Field

How long a refused final transition is kept for diagnostics \(16 §6\.1\)\.

```csharp
public static readonly TimeSpan RejectedOutbox;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Request'></a>

## Timing\.Request Field

The longest time one request may take, its answer included\.

```csharp
public static readonly TimeSpan Request;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.ResumedMessage'></a>

## Timing\.ResumedMessage Field

How long the window says that a job was resumed\.

```csharp
public static readonly TimeSpan ResumedMessage;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.SandboxRecheck'></a>

## Timing\.SandboxRecheck Field

The pause before the self\-check of the sandbox runs again after it failed\.

```csharp
public static readonly TimeSpan SandboxRecheck;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.SandboxRetry'></a>

## Timing\.SandboxRetry Field

The pause before the self\-check of the sandbox runs again when it could not judge everything, for example without a network\.

```csharp
public static readonly TimeSpan SandboxRetry;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.SessionRenewal'></a>

## Timing\.SessionRenewal Field

The age of a session token from which a new one is asked for \(04 §2\.5\)\.

```csharp
public static readonly TimeSpan SessionRenewal;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.ShutdownWait'></a>

## Timing\.ShutdownWait Field

How long the tray waits for the jobs to be given up when the process or the session ends: the `abandon` and the end of the workers\.

```csharp
public static readonly TimeSpan ShutdownWait;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.SpecificationAge'></a>

## Timing\.SpecificationAge Field

The age from which the machine specification is collected again \(04 §3\.1\)\.

```csharp
public static readonly TimeSpan SpecificationAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.TimerTolerance'></a>

## Timing\.TimerTolerance Field

How early a timer of Windows may end a wait\. A wait with no more than this left is over: otherwise whoever woke up early waits a whole second more\.

```csharp
public static readonly TimeSpan TimerTolerance;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.Turn'></a>

## Timing\.Turn Field

The age of a turn from which a waiting Windows profile is let in \(15 §10\)\.

```csharp
public static readonly TimeSpan Turn;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.TurnWaiting'></a>

## Timing\.TurnWaiting Field

How often a waiting Windows profile says again that it waits \(15 §10\)\.

```csharp
public static readonly TimeSpan TurnWaiting;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UninstallLimit'></a>

## Timing\.UninstallLimit Field

The time by which the question of an uninstall is answered, counted from the start of the uninstall\. The installer ends the program after 60 seconds, and the rest is for deleting\.

```csharp
public static readonly TimeSpan UninstallLimit;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UninstallQuestion'></a>

## Timing\.UninstallQuestion Field

The time after which the question of an uninstall answers itself with "Remove"\.

```csharp
public static readonly TimeSpan UninstallQuestion;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UninstallTell'></a>

## Timing\.UninstallTell Field

The longest time an uninstall tries to tell the server that the machine is gone\.

```csharp
public static readonly TimeSpan UninstallTell;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UpdateCheck'></a>

## Timing\.UpdateCheck Field

The pause between two looks for an update \(09 §5\)\. Up to a tenth is added at random, so that the machines do not all ask at once\.

```csharp
public static readonly TimeSpan UpdateCheck;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UpdateLook'></a>

## Timing\.UpdateLook Field

How often the tray looks whether a ready update can be installed by itself\.

```csharp
public static readonly TimeSpan UpdateLook;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UpdateTell'></a>

## Timing\.UpdateTell Field

The longest time an update waits for the server to hear that this machine updates\.

```csharp
public static readonly TimeSpan UpdateTell;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.UpdateWait'></a>

## Timing\.UpdateWait Field

The longest time a machine takes no jobs for an update that is not ready, such as after a restart without the server\.

```csharp
public static readonly TimeSpan UpdateWait;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.Timing.WindowsUpdateAge'></a>

## Timing\.WindowsUpdateAge Field

The age of the last Windows quality update from which the tray warns \(09 §6\.1\)\.

```csharp
public static readonly TimeSpan WindowsUpdateAge;
```

#### Field Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Constants.WindowsVersion'></a>

## WindowsVersion Class

The Windows versions DiGi Node runs on \(09 §6\.1\)\.

```csharp
public static class WindowsVersion
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsVersion
### Fields

<a name='DiGi.Node.UI.Constants.WindowsVersion.Windows11Build'></a>

## WindowsVersion\.Windows11Build Field

The first build of Windows 11\.

```csharp
public const int Windows11Build = 22000;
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