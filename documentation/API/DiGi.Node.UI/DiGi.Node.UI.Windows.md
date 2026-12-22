#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Windows Namespace
### Classes

<a name='DiGi.Node.UI.Windows.MainWindow'></a>

## MainWindow Class

The window of DiGi Node: the state of this machine, its name, what keeps it from taking jobs and the settings that need no server\. It owns the settings in use and saves every change at once\.

```csharp
public class MainWindow : System.Windows.Window, System.Windows.Markup.IComponentConnector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Threading\.DispatcherObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.threading.dispatcherobject 'System\.Windows\.Threading\.DispatcherObject') → [System\.Windows\.DependencyObject](https://learn.microsoft.com/en-us/dotnet/api/system.windows.dependencyobject 'System\.Windows\.DependencyObject') → [System\.Windows\.Media\.Visual](https://learn.microsoft.com/en-us/dotnet/api/system.windows.media.visual 'System\.Windows\.Media\.Visual') → [System\.Windows\.UIElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.uielement 'System\.Windows\.UIElement') → [System\.ComponentModel\.ISupportInitialize](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.isupportinitialize 'System\.ComponentModel\.ISupportInitialize') → [System\.Windows\.FrameworkElement](https://learn.microsoft.com/en-us/dotnet/api/system.windows.frameworkelement 'System\.Windows\.FrameworkElement') → [System\.Windows\.Controls\.Control](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.control 'System\.Windows\.Controls\.Control') → [System\.Windows\.Controls\.ContentControl](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.contentcontrol 'System\.Windows\.Controls\.ContentControl') → [System\.Windows\.Window](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window 'System\.Windows\.Window') → MainWindow

Implements [System\.Windows\.Markup\.IComponentConnector](https://learn.microsoft.com/en-us/dotnet/api/system.windows.markup.icomponentconnector 'System\.Windows\.Markup\.IComponentConnector')
### Constructors

<a name='DiGi.Node.UI.Windows.MainWindow.MainWindow()'></a>

## MainWindow\(\) Constructor

Initializes a new instance of the [MainWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.MainWindow 'DiGi\.Node\.UI\.Windows\.MainWindow') class with the default settings and no settings file\.

```csharp
public MainWindow();
```
### Properties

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