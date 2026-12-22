#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Windows Namespace
### Classes

<a name='DiGi.Node.UI.Windows.MainWindow'></a>

## MainWindow Class

The window of DiGi Node: the state of this machine, its name and the settings that need no server\. It owns the settings in use and saves every change at once\.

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

Gets the state of the connection the window shows\.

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