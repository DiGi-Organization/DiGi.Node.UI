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

Starts the tray: points the log at the data folder, creates the tray context and shuts down when this start is not the first one of this Windows user\.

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

<a name='DiGi.Node.UI.Modify'></a>

## Modify Class

```csharp
public static class Modify
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Modify
### Methods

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

<a name='DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string)'></a>

## Modify\.WriteAllTextAtomically\(string, string\) Method

Writes the text to the file atomically, so that a power cut at any moment leaves either the old file or the new one, never a broken one\.

The text is written as UTF-8 without a byte order mark to the temporary file [path](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.path') + ".tmp", flushed to the disk and closed; the temporary file then replaces the target file when it exists, or takes its place when it does not. The parent directory of [path](DiGi.Node.UI.md#DiGi.Node.UI.Modify.WriteAllTextAtomically(string,string).path 'DiGi\.Node\.UI\.Modify\.WriteAllTextAtomically\(string, string\)\.path') is created when missing.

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

<a name='DiGi.Node.UI.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.UI.Query.DataDirectory()'></a>

## Query\.DataDirectory\(\) Method

Gets the data folder of the tray application, under the local application data of the current Windows user\. The folder is not created\.

```csharp
public static string DataDirectory();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The full path of the data folder\.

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