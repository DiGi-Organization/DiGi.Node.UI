#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Enums Namespace
### Enums

<a name='DiGi.Node.UI.Enums.NodeTrayState'></a>

## NodeTrayState Enum

The state of this machine as the tray icon, the hover text and the main window show it\.

```csharp
public enum NodeTrayState
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeTrayState.NotPaired'></a>

`NotPaired` 0

The machine is not connected to a DiGi account\.

<a name='DiGi.Node.UI.Enums.NodeTrayState.Available'></a>

`Available` 1

The machine is connected and ready for a job\.

<a name='DiGi.Node.UI.Enums.NodeTrayState.Busy'></a>

`Busy` 2

A job is running\.

<a name='DiGi.Node.UI.Enums.NodeTrayState.Paused'></a>

`Paused` 3

The user paused the machine; it makes no claims\.

<a name='DiGi.Node.UI.Enums.NodeTrayState.Disconnected'></a>

`Disconnected` 4

The server cannot be reached\.

<a name='DiGi.Node.UI.Enums.NodeTrayState.UpdateAvailable'></a>

`UpdateAvailable` 5

A downloaded update waits to be installed\.