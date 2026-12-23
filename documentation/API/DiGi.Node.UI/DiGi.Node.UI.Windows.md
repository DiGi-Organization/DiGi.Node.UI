#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Windows Namespace
### Classes

<a name='DiGi.Node.UI.Windows.AboutDataWindow'></a>

## AboutDataWindow Class

"About this machine's data" \(17 §4\.1\): what this machine sends, who can see it and how long it is kept\.

```csharp
public class AboutDataWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → AboutDataWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.AboutDataWindow.AboutDataWindow()'></a>

## AboutDataWindow\(\) Constructor

Initializes a new instance of the [AboutDataWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.AboutDataWindow 'DiGi\.Node\.UI\.Windows\.AboutDataWindow') class\.

```csharp
public AboutDataWindow();
```
### Methods

<a name='DiGi.Node.UI.Windows.AboutDataWindow.InitializeComponent()'></a>

## AboutDataWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.ExitWindow'></a>

## ExitWindow Class

Asks what happens to the running jobs when the user exits DiGi Node \(16 §6\.3\)\.

```csharp
public class ExitWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → ExitWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.ExitWindow.ExitWindow(bool)'></a>

## ExitWindow\(bool\) Constructor

Initializes a new instance of the [ExitWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.ExitWindow 'DiGi\.Node\.UI\.Windows\.ExitWindow') class\.

```csharp
public ExitWindow(bool isAnyLost=false);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.ExitWindow.ExitWindow(bool).isAnyLost'></a>

`isAnyLost` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a running job cannot be started again\.
### Properties

<a name='DiGi.Node.UI.Windows.ExitWindow.NodeExitChoice'></a>

## ExitWindow\.NodeExitChoice Property

Gets what the user chose; Undefined keeps DiGi Node running\.

```csharp
public DiGi.Node.UI.Enums.NodeExitChoice NodeExitChoice { get; private set; }
```

#### Property Value
[NodeExitChoice](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeExitChoice 'DiGi\.Node\.UI\.Enums\.NodeExitChoice')
### Methods

<a name='DiGi.Node.UI.Windows.ExitWindow.InitializeComponent()'></a>

## ExitWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.JobControl'></a>

## JobControl Class

One held job in the window of DiGi Node: its name, whose it is, its sandbox, its progress and what can be done with it \(08 §3\)\.

```csharp
public class JobControl : System.Windows.Controls.UserControl, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Controls\.UserControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.usercontrol 'System\.Windows\.Controls\.UserControl') → JobControl

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.JobControl.JobControl()'></a>

## JobControl\(\) Constructor

Initializes a new instance of the [JobControl](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.JobControl 'DiGi\.Node\.UI\.Windows\.JobControl') class\.

```csharp
public JobControl();
```
### Properties

<a name='DiGi.Node.UI.Windows.JobControl.JobId'></a>

## JobControl\.JobId Property

Gets the job shown\.

```csharp
public System.Guid JobId { get; private set; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')
### Methods

<a name='DiGi.Node.UI.Windows.JobControl.InitializeComponent()'></a>

## JobControl\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.JobControl.SetJob(DiGi.Node.UI.Classes.NodeJobInfo)'></a>

## JobControl\.SetJob\(NodeJobInfo\) Method

Shows a job\. The controls are updated in place, so that the focus and a click stay\.

```csharp
public void SetJob(DiGi.Node.UI.Classes.NodeJobInfo nodeJobInfo);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.JobControl.SetJob(DiGi.Node.UI.Classes.NodeJobInfo).nodeJobInfo'></a>

`nodeJobInfo` [NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')

The job\.
### Events

<a name='DiGi.Node.UI.Windows.JobControl.CancelRequested'></a>

## JobControl\.CancelRequested Event

Occurs when the user cancels the job\.

```csharp
public event EventHandler<Guid>? CancelRequested;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Windows.JobControl.HandBackRequested'></a>

## JobControl\.HandBackRequested Event

Occurs when the user wants the job handed back\.

```csharp
public event EventHandler<Guid>? HandBackRequested;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Windows.MainWindow'></a>

## MainWindow Class

The window of DiGi Node: the state of this machine, its name, what keeps it from taking jobs and the settings that need no server\. It owns the settings in use and saves every change at once\.

```csharp
public class MainWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → MainWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.MainWindow.MainWindow()'></a>

## MainWindow\(\) Constructor

Initializes a new instance of the [MainWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.MainWindow 'DiGi\.Node\.UI\.Windows\.MainWindow') class with the default settings and no settings file\.

```csharp
public MainWindow();
```
### Properties

<a name='DiGi.Node.UI.Windows.MainWindow.IsSandboxFailed'></a>

## MainWindow\.IsSandboxFailed Property

Gets whether the check of the sandbox failed, so no job runs on this machine\.

```csharp
public bool IsSandboxFailed { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Windows.MainWindow.NodeSessionState'></a>

## MainWindow\.NodeSessionState Property

Gets the state of the connection the window shows, from the session and the heartbeats\.

```csharp
public DiGi.Node.UI.Enums.NodeSessionState NodeSessionState { get; }
```

#### Property Value
[NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

<a name='DiGi.Node.UI.Windows.MainWindow.NodeSettingOptions'></a>

## MainWindow\.NodeSettingOptions Property

Gets a copy of the settings in use\.

```csharp
public DiGi.Node.UI.Classes.NodeSettingOptions NodeSettingOptions { get; }
```

#### Property Value
[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

<a name='DiGi.Node.UI.Windows.MainWindow.StateText'></a>

## MainWindow\.StateText Property

Gets the text of the state of this machine, as the window and the hover text show it\.

```csharp
public string StateText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Windows.MainWindow.TrayState'></a>

## MainWindow\.TrayState Property

Gets the state of this machine as the tray icon shows it\.

```csharp
public DiGi.Node.UI.Enums.NodeTrayState TrayState { get; }
```

#### Property Value
[NodeTrayState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeTrayState 'DiGi\.Node\.UI\.Enums\.NodeTrayState')
### Methods

<a name='DiGi.Node.UI.Windows.MainWindow.Apply(System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_)'></a>

## MainWindow\.Apply\(Action\<NodeSettingOptions\>\) Method

Makes a change to the settings and saves it at once\. A refused change is shown in the window and is not saved\.

```csharp
public bool Apply(System.Action<DiGi.Node.UI.Classes.NodeSettingOptions>? action);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.Apply(System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_).action'></a>

`action` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The change to make\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the changed settings were saved\.

<a name='DiGi.Node.UI.Windows.MainWindow.CreateSettingsWindow()'></a>

## MainWindow\.CreateSettingsWindow\(\) Method

Creates the window of "More settings…", which saves through this window\.

```csharp
public DiGi.Node.UI.Windows.SettingsWindow CreateSettingsWindow();
```

#### Returns
[SettingsWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.SettingsWindow 'DiGi\.Node\.UI\.Windows\.SettingsWindow')  
The window, not yet shown\.

<a name='DiGi.Node.UI.Windows.MainWindow.EndPairing(string)'></a>

## MainWindow\.EndPairing\(string\) Method

Ends the view of the pairing\.

```csharp
public void EndPairing(string? message);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.EndPairing(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What to tell the user when the pairing did not succeed, or null\.

<a name='DiGi.Node.UI.Windows.MainWindow.InitializeComponent()'></a>

## MainWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.MainWindow.LoadNodeEventsAsync(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent___)'></a>

## MainWindow\.LoadNodeEventsAsync\(Func\<CancellationToken,Task\<List\<NodeEvent\>\>\>\) Method

Reads the events in the background with a progress bar at the bottom left and shows them\. A read that answers null or fails is shown as unknown; closing the window cancels the read\.

```csharp
public System.Threading.Tasks.Task LoadNodeEventsAsync(System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent>?>>? func);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.LoadNodeEventsAsync(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent___).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

The read, or null for none\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the events are shown, or nothing is to be shown\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetBudgetNoticeClosed(bool)'></a>

## MainWindow\.SetBudgetNoticeClosed\(bool\) Method

Says whether the user closed the notice that says what the machine gives\.

```csharp
public void SetBudgetNoticeClosed(bool isBudgetNoticeClosed);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetBudgetNoticeClosed(bool).isBudgetNoticeClosed'></a>

`isBudgetNoticeClosed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the notice stays away\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetData(DiGi.Node.UI.Classes.NodeSettingOptions,string,bool)'></a>

## MainWindow\.SetData\(NodeSettingOptions, string, bool\) Method

Takes the settings to show and where to save them\.

```csharp
public void SetData(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, string? path, bool paired);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetData(DiGi.Node.UI.Classes.NodeSettingOptions,string,bool).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings in use, or null for the default values\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetData(DiGi.Node.UI.Classes.NodeSettingOptions,string,bool).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of the settings file\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetData(DiGi.Node.UI.Classes.NodeSettingOptions,string,bool).paired'></a>

`paired` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the machine is connected to a DiGi account\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason)'></a>

## MainWindow\.SetHeartbeat\(Nullable\<bool\>, bool, string, Nullable\<int\>, NodeBusyReason\) Method

Shows what the heartbeat reported\.

```csharp
public void SetHeartbeat(System.Nullable<bool> isDelivered, bool isUpdateRequired, string? minimumVersion, System.Nullable<int> minimumWindowsBuild, DiGi.Node.Enums.NodeBusyReason nodeBusyReason);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason).isDelivered'></a>

`isDelivered` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Whether the last heartbeat got through, or null before the first one\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason).isUpdateRequired'></a>

`isUpdateRequired` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the server asks for a newer version\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest version the server gives jobs to, when an update is required\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The lowest Windows build the server gives jobs to, or null before it said one\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetHeartbeat(System.Nullable_bool_,bool,string,System.Nullable_int_,DiGi.Node.Enums.NodeBusyReason).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason the machine claims nothing, or Undefined\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_,bool,bool)'></a>

## MainWindow\.SetJobs\(IReadOnlyList\<NodeJobInfo\>, bool, bool\) Method

Shows the held jobs\. A job already shown is updated in place\.

```csharp
public void SetJobs(System.Collections.Generic.IReadOnlyList<DiGi.Node.UI.Classes.NodeJobInfo>? nodeJobInfos, bool isRunning, bool isSending=false);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_,bool,bool).nodeJobInfos'></a>

`nodeJobInfos` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The jobs, or null for none\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_,bool,bool).isRunning'></a>

`isRunning` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a job runs now, which shows the machine as busy\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.UI.Classes.NodeJobInfo_,bool,bool).isSending'></a>

`isSending` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether outputs of finished jobs are on their way to the server\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetMeasuring(bool,bool)'></a>

## MainWindow\.SetMeasuring\(bool, bool\) Method

Says whether the speed of the computer is measured now, or waits to be\.

```csharp
public void SetMeasuring(bool isMeasuring, bool isRequested);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetMeasuring(bool,bool).isMeasuring'></a>

`isMeasuring` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is measured now\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetMeasuring(bool,bool).isRequested'></a>

`isRequested` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user asked for it and it did not end yet\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetNextMinimumVersion(string,System.Nullable_System.DateTimeOffset_)'></a>

## MainWindow\.SetNextMinimumVersion\(string, Nullable\<DateTimeOffset\>\) Method

Shows the day from which the server gives this version no more jobs \(D91\)\.

```csharp
public void SetNextMinimumVersion(string? version_Next, System.Nullable<System.DateTimeOffset> nextAt);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetNextMinimumVersion(string,System.Nullable_System.DateTimeOffset_).version_Next'></a>

`version_Next` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The next lowest version, or null\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetNextMinimumVersion(string,System.Nullable_System.DateTimeOffset_).nextAt'></a>

`nextAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The moment from which it counts, or null\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetNodeEvents(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,bool)'></a>

## MainWindow\.SetNodeEvents\(IEnumerable\<NodeEvent\>, bool\) Method

Shows the events about this machine, newest first\.

```csharp
public void SetNodeEvents(System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeEvent>? nodeEvents, bool isStale=false);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetNodeEvents(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,bool).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events, or null when they are unknown, which is said and never shown as an empty list\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetNodeEvents(System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_,bool).isStale'></a>

`isStale` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the last read failed, so that newer events may be missing\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetSessionState(DiGi.Node.UI.Enums.NodeSessionState,string,bool)'></a>

## MainWindow\.SetSessionState\(NodeSessionState, string, bool\) Method

Shows the state the connection reported\.

```csharp
public void SetSessionState(DiGi.Node.UI.Enums.NodeSessionState nodeSessionState, string? minimumVersion=null, bool keyUnavailable=false);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetSessionState(DiGi.Node.UI.Enums.NodeSessionState,string,bool).nodeSessionState'></a>

`nodeSessionState` [NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

The state of the connection\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetSessionState(DiGi.Node.UI.Enums.NodeSessionState,string,bool).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest version the server accepts, when an update is required\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetSessionState(DiGi.Node.UI.Enums.NodeSessionState,string,bool).keyUnavailable'></a>

`keyUnavailable` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether Windows could not open the key of this machine\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetSpecification(DiGi.Node.Classes.NodeSpecification)'></a>

## MainWindow\.SetSpecification\(NodeSpecification\) Method

Takes the description of this computer: the Windows build and update date it warns about, and what the budget notice counts from\.

```csharp
public void SetSpecification(DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetSpecification(DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The specification, or null when it is unknown\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetUpdate(string,bool,bool)'></a>

## MainWindow\.SetUpdate\(string, bool, bool\) Method

Shows an update that is ready, waits for the jobs or is being installed \(09 §5\)\.

```csharp
public void SetUpdate(string? version, bool isWaiting, bool isInstalling);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetUpdate(string,bool,bool).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version that is ready, or null\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetUpdate(string,bool,bool).isWaiting'></a>

`isWaiting` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the update waits for the running jobs to end\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetUpdate(string,bool,bool).isInstalling'></a>

`isInstalling` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the update is being installed\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetVersion(string)'></a>

## MainWindow\.SetVersion\(string\) Method

Takes the version of the tray to show\.

```csharp
public void SetVersion(string? version);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetVersion(string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version, or null when unknown\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetWorkerHost(bool,System.Nullable_bool_)'></a>

## MainWindow\.SetWorkerHost\(bool, Nullable\<bool\>\) Method

Says whether this version can run jobs at all, and whether this computer passed the sandbox check\.

```csharp
public void SetWorkerHost(bool hasWorkerHost, System.Nullable<bool> sandboxOk);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.SetWorkerHost(bool,System.Nullable_bool_).hasWorkerHost'></a>

`hasWorkerHost` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether this version has a part that runs packages\.

<a name='DiGi.Node.UI.Windows.MainWindow.SetWorkerHost(bool,System.Nullable_bool_).sandboxOk'></a>

`sandboxOk` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The result of the sandbox check, or null before one\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowError(string)'></a>

## MainWindow\.ShowError\(string\) Method

Shows an error under the settings, or removes it\.

```csharp
public void ShowError(string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.ShowError(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text of the error, or null to remove the one shown\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowNodeEvent(System.Guid)'></a>

## MainWindow\.ShowNodeEvent\(Guid\) Method

Marks one event in the Activity list and scrolls to it\. An event that is not there yet is marked when it arrives\.

```csharp
public void ShowNodeEvent(System.Guid id);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.ShowNodeEvent(System.Guid).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the event\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowNotice(string)'></a>

## MainWindow\.ShowNotice\(string\) Method

Shows a sentence about something done, or removes it\.

```csharp
public void ShowNotice(string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.ShowNotice(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The sentence, or null to remove the one shown\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowPairing()'></a>

## MainWindow\.ShowPairing\(\) Method

Shows that a pairing is being started\.

```csharp
public void ShowPairing();
```

<a name='DiGi.Node.UI.Windows.MainWindow.ShowPairingCode(string,string)'></a>

## MainWindow\.ShowPairingCode\(string, string\) Method

Shows the code of the running pairing and the address of the page that approves it\.

```csharp
public void ShowPairingCode(string? userCode, string? address);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.ShowPairingCode(string,string).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The code the user approves\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowPairingCode(string,string).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address of the page, or null when there is none that can be opened\.

<a name='DiGi.Node.UI.Windows.MainWindow.ShowResumed(string)'></a>

## MainWindow\.ShowResumed\(string\) Method

Says for a few seconds that a job was taken up again\.

```csharp
public void ShowResumed(string? text);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.ShowResumed(string).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The sentence to show\.

<a name='DiGi.Node.UI.Windows.MainWindow.TryApply(System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,System.Collections.Generic.List_string_)'></a>

## MainWindow\.TryApply\(Action\<NodeSettingOptions\>, List\<string\>\) Method

Makes a change to the settings and saves it at once, without showing anything about a refused one\.

```csharp
public bool TryApply(System.Action<DiGi.Node.UI.Classes.NodeSettingOptions>? action, out System.Collections.Generic.List<string> errors);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.MainWindow.TryApply(System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,System.Collections.Generic.List_string_).action'></a>

`action` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The change to make\.

<a name='DiGi.Node.UI.Windows.MainWindow.TryApply(System.Action_DiGi.Node.UI.Classes.NodeSettingOptions_,System.Collections.Generic.List_string_).errors'></a>

`errors` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The English sentences that say why nothing was saved; empty on success\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the changed settings were saved\.
### Events

<a name='DiGi.Node.UI.Windows.MainWindow.BudgetNoticeClosed'></a>

## MainWindow\.BudgetNoticeClosed Event

Occurs when the user closes the notice that says what the machine gives\.

```csharp
public event EventHandler? BudgetNoticeClosed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.ConnectRequested'></a>

## MainWindow\.ConnectRequested Event

Occurs when the user wants to connect this machine to a DiGi account\.

```csharp
public event EventHandler? ConnectRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.CopyDiagnosticsRequested'></a>

## MainWindow\.CopyDiagnosticsRequested Event

Occurs when the user wants the diagnostics copied\.

```csharp
public event EventHandler? CopyDiagnosticsRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.JobCancelRequested'></a>

## MainWindow\.JobCancelRequested Event

Occurs when the user cancels a job in the window\.

```csharp
public event EventHandler<Guid>? JobCancelRequested;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Windows.MainWindow.JobHandBackRequested'></a>

## MainWindow\.JobHandBackRequested Event

Occurs when the user wants a job handed back\.

```csharp
public event EventHandler<Guid>? JobHandBackRequested;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Windows.MainWindow.LogsFolderRequested'></a>

## MainWindow\.LogsFolderRequested Event

Occurs when the user wants the folder of the logs opened\.

```csharp
public event EventHandler? LogsFolderRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.MeasureRequested'></a>

## MainWindow\.MeasureRequested Event

Occurs when the user wants the speed of the computer measured\.

```csharp
public event EventHandler? MeasureRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.NodeSettingOptionsChanged'></a>

## MainWindow\.NodeSettingOptionsChanged Event

Occurs when changed settings were saved\.

```csharp
public event EventHandler? NodeSettingOptionsChanged;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.PairingCancelRequested'></a>

## MainWindow\.PairingCancelRequested Event

Occurs when the user cancels the pairing that runs\.

```csharp
public event EventHandler? PairingCancelRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.PairingPageRequested'></a>

## MainWindow\.PairingPageRequested Event

Occurs when the user wants the pairing page opened again\.

```csharp
public event EventHandler? PairingPageRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.RemoveRequested'></a>

## MainWindow\.RemoveRequested Event

Occurs when the user asks to remove this machine from the account\.

```csharp
public event EventHandler? RemoveRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.ReportProblemRequested'></a>

## MainWindow\.ReportProblemRequested Event

Occurs when the user wants to report a problem, or to see the diagnostics\.

```csharp
public event EventHandler? ReportProblemRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.UpdateRequested'></a>

## MainWindow\.UpdateRequested Event

Occurs when the user wants the ready update installed\.

```csharp
public event EventHandler? UpdateRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.MainWindow.UpdateWaitEndRequested'></a>

## MainWindow\.UpdateWaitEndRequested Event

Occurs when the user no longer wants to wait for the jobs with the update\.

```csharp
public event EventHandler? UpdateWaitEndRequested;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Windows.ProblemReportWindow'></a>

## ProblemReportWindow Class

The window of "Report problem" \(08 §7\.1\): the user reads and trims the diagnostics, then the text is copied and the user's own e\-mail program opens\. Nothing is sent by the tray\.

```csharp
public class ProblemReportWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → ProblemReportWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_)'></a>

## ProblemReportWindow\(string, string, string, Func\<string,bool\>, Func\<Uri,bool\>\) Constructor

Initializes a new instance of the [ProblemReportWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.ProblemReportWindow 'DiGi\.Node\.UI\.Windows\.ProblemReportWindow') class\.

```csharp
public ProblemReportWindow(string? text, string? address, string? subject, System.Func<string,bool>? func_Copy=null, System.Func<System.Uri,bool>? func_Open=null);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The diagnostics, already redacted\.

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_).address'></a>

`address` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The problem report address the server last said, or null\.

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_).subject'></a>

`subject` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The subject of the e\-mail\.

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_).func_Copy'></a>

`func_Copy` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Puts a text on the clipboard and says whether it worked, or null for the clipboard of Windows\.

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.ProblemReportWindow(string,string,string,System.Func_string,bool_,System.Func_System.Uri,bool_).func_Open'></a>

`func_Open` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Opens the mail address and says whether it worked, or null for the shell of Windows\.
### Methods

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.CopyAndOpen()'></a>

## ProblemReportWindow\.CopyAndOpen\(\) Method

Copies the text exactly as it stands in the window and, with an address, opens the e\-mail program\. The result is said in the window\.

```csharp
public bool CopyAndOpen();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the text was copied and, with an address, the e\-mail program was opened\.

<a name='DiGi.Node.UI.Windows.ProblemReportWindow.InitializeComponent()'></a>

## ProblemReportWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.SettingsWindow'></a>

## SettingsWindow Class

The window behind "More settings…": every setting of this machine with its range, its default and "Reset to default"\. Nothing is written until Save, and Save writes only what the user changed\.

The rows are built in code from [DiGi\.Node\.Create\.NodeSettingDefinitions](https://learn.microsoft.com/en-us/dotnet/api/digi.node.create.nodesettingdefinitions 'DiGi\.Node\.Create\.NodeSettingDefinitions'). A row of the setting X has the names `Panel_X`, `TextBox_X` or `CheckBox_X`, and `Button_Reset_X`.

```csharp
public class SettingsWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → SettingsWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.SettingsWindow.SettingsWindow(DiGi.Node.UI.Classes.NodeSettingOptions,bool,System.Func_System.Collections.Generic.IReadOnlyDictionary_string,string_,System.Collections.Generic.List_string__)'></a>

## SettingsWindow\(NodeSettingOptions, bool, Func\<IReadOnlyDictionary\<string,string\>,List\<string\>\>\) Constructor

Initializes a new instance of the [SettingsWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.SettingsWindow 'DiGi\.Node\.UI\.Windows\.SettingsWindow') class\.

```csharp
public SettingsWindow(DiGi.Node.UI.Classes.NodeSettingOptions? nodeSettingOptions, bool hasBattery, System.Func<System.Collections.Generic.IReadOnlyDictionary<string,string?>,System.Collections.Generic.List<string>>? func_Save);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.SettingsWindow.SettingsWindow(DiGi.Node.UI.Classes.NodeSettingOptions,bool,System.Func_System.Collections.Generic.IReadOnlyDictionary_string,string_,System.Collections.Generic.List_string__).nodeSettingOptions'></a>

`nodeSettingOptions` [NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')

The settings in use, or null for the default values\.

<a name='DiGi.Node.UI.Windows.SettingsWindow.SettingsWindow(DiGi.Node.UI.Classes.NodeSettingOptions,bool,System.Func_System.Collections.Generic.IReadOnlyDictionary_string,string_,System.Collections.Generic.List_string__).hasBattery'></a>

`hasBattery` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether this machine has a battery, which shows the two settings about it\.

<a name='DiGi.Node.UI.Windows.SettingsWindow.SettingsWindow(DiGi.Node.UI.Classes.NodeSettingOptions,bool,System.Func_System.Collections.Generic.IReadOnlyDictionary_string,string_,System.Collections.Generic.List_string__).func_Save'></a>

`func_Save` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Saves the changed values, by property name, and answers the English sentences that say why nothing was saved; empty on success\.
### Methods

<a name='DiGi.Node.UI.Windows.SettingsWindow.InitializeComponent()'></a>

## SettingsWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.SettingsWindow.Save()'></a>

## SettingsWindow\.Save\(\) Method

Saves what was changed\. A refused change is shown in the window in words, nothing is written and the window stays\.

```csharp
public bool Save();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the changes were saved, or there were none\.

<a name='DiGi.Node.UI.Windows.UninstallWindow'></a>

## UninstallWindow Class

Asks at an uninstall whether the downloaded scripts and tools stay for a later install \(09 §7\)\. It answers itself with "Remove", because the installer does not wait for long\.

```csharp
public class UninstallWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → UninstallWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.UninstallWindow.UninstallWindow(long,System.TimeSpan)'></a>

## UninstallWindow\(long, TimeSpan\) Constructor

Initializes a new instance of the [UninstallWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.UninstallWindow 'DiGi\.Node\.UI\.Windows\.UninstallWindow') class\. The time to answer starts now\.

```csharp
public UninstallWindow(long size, System.TimeSpan timeout);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.UninstallWindow.UninstallWindow(long,System.TimeSpan).size'></a>

`size` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the downloads in bytes\.

<a name='DiGi.Node.UI.Windows.UninstallWindow.UninstallWindow(long,System.TimeSpan).timeout'></a>

`timeout` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The time after which the window closes with "Remove"\.
### Properties

<a name='DiGi.Node.UI.Windows.UninstallWindow.IsKept'></a>

## UninstallWindow\.IsKept Property

Gets whether the user chose to keep the downloads\.

```csharp
public bool IsKept { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Windows.UninstallWindow.InitializeComponent()'></a>

## UninstallWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')

<a name='DiGi.Node.UI.Windows.UpdateWindow'></a>

## UpdateWindow Class

Asks what happens to the running jobs when the user wants an update \(09 §5\)\.

```csharp
public class UpdateWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → UpdateWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.UpdateWindow.UpdateWindow(string)'></a>

## UpdateWindow\(string\) Constructor

Initializes a new instance of the [UpdateWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.UpdateWindow 'DiGi\.Node\.UI\.Windows\.UpdateWindow') class\.

```csharp
public UpdateWindow(string? version);
```
#### Parameters

<a name='DiGi.Node.UI.Windows.UpdateWindow.UpdateWindow(string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the update\.
### Properties

<a name='DiGi.Node.UI.Windows.UpdateWindow.NodeUpdateChoice'></a>

## UpdateWindow\.NodeUpdateChoice Property

Gets what the user chose; Undefined means not now\.

```csharp
public DiGi.Node.UI.Enums.NodeUpdateChoice NodeUpdateChoice { get; private set; }
```

#### Property Value
[NodeUpdateChoice](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeUpdateChoice 'DiGi\.Node\.UI\.Enums\.NodeUpdateChoice')
### Methods

<a name='DiGi.Node.UI.Windows.UpdateWindow.InitializeComponent()'></a>

## UpdateWindow\.InitializeComponent\(\) Method

InitializeComponent

```csharp
public void InitializeComponent();
```

Implements [InitializeComponent\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector.initializecomponent 'System\.Windows\.Markup\.IComponentConnector\.InitializeComponent')