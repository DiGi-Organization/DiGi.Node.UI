#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Enums Namespace
### Enums

<a name='DiGi.Node.UI.Enums.NodePairingStatus'></a>

## NodePairingStatus Enum

How a pairing ended\.

```csharp
public enum NodePairingStatus
```
### Fields

<a name='DiGi.Node.UI.Enums.NodePairingStatus.Paired'></a>

`Paired` 0

The machine is connected to the account\.

<a name='DiGi.Node.UI.Enums.NodePairingStatus.Expired'></a>

`Expired` 1

The code was not approved in time\.

<a name='DiGi.Node.UI.Enums.NodePairingStatus.Failed'></a>

`Failed` 2

The pairing could not be started or finished\.

<a name='DiGi.Node.UI.Enums.NodeSessionState'></a>

## NodeSessionState Enum

The state of the connection of this machine to the server\.

```csharp
public enum NodeSessionState
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeSessionState.NotPaired'></a>

`NotPaired` 0

The machine is not connected to a DiGi account\.

<a name='DiGi.Node.UI.Enums.NodeSessionState.Connected'></a>

`Connected` 1

The last session request succeeded\.

<a name='DiGi.Node.UI.Enums.NodeSessionState.Offline'></a>

`Offline` 2

The server cannot be reached or cannot serve now; also before the first answer\.

<a name='DiGi.Node.UI.Enums.NodeSessionState.UpdateRequired'></a>

`UpdateRequired` 3

The server asks for a newer version of the tray\.

<a name='DiGi.Node.UI.Enums.NodeSessionState.Refused'></a>

`Refused` 4

The server refused the key of this machine several times in a row: the machine was removed from the account\.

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

<a name='DiGi.Node.UI.Enums.NodeTrayState.WindowsTooOld'></a>

`WindowsTooOld` 6

The Windows build is below the one the server needs for jobs\.