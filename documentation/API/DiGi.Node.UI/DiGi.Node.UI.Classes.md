#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Classes Namespace
### Classes

<a name='DiGi.Node.UI.Classes.NodeIdentity'></a>

## NodeIdentity Class

The content of identity\.json of a tray application; it holds no secret\.

```csharp
public class NodeIdentity : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeIdentity

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(DiGi.Node.UI.Classes.NodeIdentity)'></a>

## NodeIdentity\(NodeIdentity\) Constructor

Initializes a new instance of the [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity') class as a copy of another instance\.

```csharp
public NodeIdentity(DiGi.Node.UI.Classes.NodeIdentity? nodeIdentity);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(DiGi.Node.UI.Classes.NodeIdentity).nodeIdentity'></a>

`nodeIdentity` [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string)'></a>

## NodeIdentity\(Nullable\<Guid\>, string, NodeKeyKind, string\) Constructor

Initializes a new instance of the [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity') class\.

```csharp
public NodeIdentity(System.Nullable<System.Guid> nodeId, string? keyName, DiGi.Node.Enums.NodeKeyKind keyKind, string? pendingKeyName);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id the server gave this machine, or null until pairing is approved\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string).keyName'></a>

`keyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the node key in the Windows key storage, or null when no key exists yet\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string).keyKind'></a>

`keyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the node key is kept\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string).pendingKeyName'></a>

`pendingKeyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the new key while a key rotation is not yet confirmed, or null when no rotation is running\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Text.Json.Nodes.JsonObject)'></a>

## NodeIdentity\(JsonObject\) Constructor

Initializes a new instance of the [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity') class from its JSON representation\.

```csharp
public NodeIdentity(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeIdentity.KeyKind'></a>

## NodeIdentity\.KeyKind Property

Gets where the node key is kept\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.UI.Classes.NodeIdentity.KeyName'></a>

## NodeIdentity\.KeyName Property

Gets the name of the node key in the Windows key storage, or null when no key exists yet\.

```csharp
public string? KeyName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeId'></a>

## NodeIdentity\.NodeId Property

Gets the id the server gave this machine, or null until pairing is approved\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeIdentity.PendingKeyName'></a>

## NodeIdentity\.PendingKeyName Property

Gets the name of the new key while a key rotation is not yet confirmed, or null when no rotation is running\.

```csharp
public string? PendingKeyName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions'></a>

## NodeSettingOptions Class

The settings of the tray application, written to settings\.json\. The defaults are the agreed ones\.

```csharp
public class NodeSettingOptions : DiGi.Core.Classes.SerializableOptions, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → [DiGi\.Core\.Classes\.SerializableOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableoptions 'DiGi\.Core\.Classes\.SerializableOptions') → NodeSettingOptions

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.NodeSettingOptions()'></a>

## NodeSettingOptions\(\) Constructor

Initializes a new instance of the [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions') class with the default values\.

```csharp
public NodeSettingOptions();
```

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.NodeSettingOptions(DiGi.Node.UI.Classes.NodeSettingOptions)'></a>

## NodeSettingOptions\(NodeSettingOptions\) Constructor

Initializes a new instance of the [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions') class as a copy of another instance\.

```csharp
public NodeSettingOptions(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.NodeSettingOptions(DiGi.Node.UI.Classes.NodeSettingOptions).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The instance to copy, or null for the default values\.

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.NodeSettingOptions(System.Text.Json.Nodes.JsonObject)'></a>

## NodeSettingOptions\(JsonObject\) Constructor

Initializes a new instance of the [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions') class from its JSON representation\.

```csharp
public NodeSettingOptions(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.NodeSettingOptions(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.AcceptSharedJobs'></a>

## NodeSettingOptions\.AcceptSharedJobs Property

Gets or sets whether jobs of other approved accounts are claimed\. The default is false\.

```csharp
public bool AcceptSharedJobs { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.ArtifactCacheGiB'></a>

## NodeSettingOptions\.ArtifactCacheGiB Property

Gets or sets the part of MaxDataDiskGiB in GiB kept for input files used again; 1 to 500\. The default is 5\.

```csharp
public int ArtifactCacheGiB { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.AutoApproveOwnScripts'></a>

## NodeSettingOptions\.AutoApproveOwnScripts Property

Gets or sets whether the first\-run confirmation is skipped for the owner's own packages\. The default is false\.

```csharp
public bool AutoApproveOwnScripts { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.DisplayName'></a>

## NodeSettingOptions\.DisplayName Property

Gets or sets the name this machine is shown under; 1 to 100 characters without control characters\. The default is null, which uses the Windows computer name\.

```csharp
public string? DisplayName { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.IdleMinutes'></a>

## NodeSettingOptions\.IdleMinutes Property

Gets or sets the number of minutes without input after which the computer counts as unused; 1 to 60\. The default is 5\.

```csharp
public int IdleMinutes { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.InUseCpuPercent'></a>

## NodeSettingOptions\.InUseCpuPercent Property

Gets or sets the processor share in percent that remains while somebody uses the computer; 5 to 50\. The default is 10\.

```csharp
public int InUseCpuPercent { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.KeepAwakeWhileRunning'></a>

## NodeSettingOptions\.KeepAwakeWhileRunning Property

Gets or sets whether idle sleep is stopped while a job runs on mains power\. The default is true\.

```csharp
public bool KeepAwakeWhileRunning { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.LogDays'></a>

## NodeSettingOptions\.LogDays Property

Gets or sets the number of days the log files are kept; 7 to 90\. The default is 14\.

```csharp
public int LogDays { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MaxConcurrentJobs'></a>

## NodeSettingOptions\.MaxConcurrentJobs Property

Gets or sets the number of jobs run at once; 0 to 64, where 0 means as many as the budget fits\. The default is 0\.

```csharp
public int MaxConcurrentJobs { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MaxCpuPercent'></a>

## NodeSettingOptions\.MaxCpuPercent Property

Gets or sets the processor share all jobs together may use, in percent; 10 to 90\. The default is 75\.

```csharp
public int MaxCpuPercent { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MaxDataDiskGiB'></a>

## NodeSettingOptions\.MaxDataDiskGiB Property

Gets or sets the disk space in GiB reserved for caches and job folders; 10 to 2000\. The default is 50\.

```csharp
public int MaxDataDiskGiB { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MaxMemoryPercent'></a>

## NodeSettingOptions\.MaxMemoryPercent Property

Gets or sets the memory share all jobs together may use, in percent; 10 to 80\. The default is 60\.

```csharp
public int MaxMemoryPercent { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MinFreeDiskGiB'></a>

## NodeSettingOptions\.MinFreeDiskGiB Property

Gets or sets the disk space in GiB that is always left free; 20 to 500\. The default is 20\.

```csharp
public int MinFreeDiskGiB { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.MinFreeMemoryGiB'></a>

## NodeSettingOptions\.MinFreeMemoryGiB Property

Gets or sets the free memory in GiB below which no new job is claimed; 2 to 64\. The default is 4\.

```csharp
public int MinFreeMemoryGiB { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.OnlyWhenIdle'></a>

## NodeSettingOptions\.OnlyWhenIdle Property

Gets or sets whether jobs are claimed only when the computer is not used\. The default is false\.

```csharp
public bool OnlyWhenIdle { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.OwnerJobsFirst'></a>

## NodeSettingOptions\.OwnerJobsFirst Property

Gets or sets whether the owners' queued jobs are claimed first\. The default is true\.

```csharp
public bool OwnerJobsFirst { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.PackageCacheGiB'></a>

## NodeSettingOptions\.PackageCacheGiB Property

Gets or sets the part of MaxDataDiskGiB in GiB kept for packages and tools; 1 to 50\. The default is 2\.

```csharp
public int PackageCacheGiB { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.Paused'></a>

## NodeSettingOptions\.Paused Property

Gets or sets whether the machine makes no claims\. The default is false\.

```csharp
public bool Paused { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.QuietWhileWorking'></a>

## NodeSettingOptions\.QuietWhileWorking Property

Gets or sets whether notifications are suppressed except security events and decisions\. The default is false\.

```csharp
public bool QuietWhileWorking { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.RunOnBattery'></a>

## NodeSettingOptions\.RunOnBattery Property

Gets or sets whether jobs run on battery\. The default is false\.

```csharp
public bool RunOnBattery { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.StartWithWindows'></a>

## NodeSettingOptions\.StartWithWindows Property

Gets or sets whether the application starts with Windows through an HKCU Run entry\. The default is true\.

```csharp
public bool StartWithWindows { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.StopOnBatteryPercent'></a>

## NodeSettingOptions\.StopOnBatteryPercent Property

Gets or sets the battery level in percent at which a running job is interrupted; 20 to 80\. The default is 30\.

```csharp
public int StopOnBatteryPercent { get; set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeSettingOptions.UpdateWhenIdle'></a>

## NodeSettingOptions\.UpdateWhenIdle Property

Gets or sets whether a downloaded update is installed by itself when idle\. The default is false\.

```csharp
public bool UpdateWhenIdle { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext'></a>

## NodeTrayApplicationContext Class

The tray application of DiGi Node: one per Windows user, with its icon, its menu and its window\.

```csharp
public class NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<DiGi.Node.UI.Windows.MainWindow>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Forms\.ApplicationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.applicationcontext 'System\.Windows\.Forms\.ApplicationContext') → [DiGi\.UI\.Windows\.Classes\.TrayApplicationContext&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.classes.trayapplicationcontext-1 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\`1')[MainWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.MainWindow 'DiGi\.Node\.UI\.Windows\.MainWindow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.classes.trayapplicationcontext-1 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\`1') → NodeTrayApplicationContext
### Constructors

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool)'></a>

## NodeTrayApplicationContext\(string, bool\) Constructor

Initializes a new instance of the [NodeTrayApplicationContext](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayApplicationContext 'DiGi\.Node\.UI\.Classes\.NodeTrayApplicationContext') class: it reads the data folder, builds the tray and applies Start with Windows\. A second start and a blocked start do none of this\.

```csharp
public NodeTrayApplicationContext(string dataDirectory, bool showWindowOnStartup);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder that holds the settings and the identity\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool).showWindowOnStartup'></a>

`showWindowOnStartup` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the window is shown: true for a start by the user, false for a start by Windows\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.GetHoverText()'></a>

## NodeTrayApplicationContext\.GetHoverText\(\) Method

Returns the text shown while the pointer rests on the tray icon: the name of the machine and its state\.

```csharp
protected override string? GetHoverText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text, or null when there is no window\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.GetWindow()'></a>

## NodeTrayApplicationContext\.GetWindow\(\) Method

Creates the window of this application\.

```csharp
protected override DiGi.Node.UI.Windows.MainWindow GetWindow();
```

#### Returns
[MainWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.MainWindow 'DiGi\.Node\.UI\.Windows\.MainWindow')  
The window\.