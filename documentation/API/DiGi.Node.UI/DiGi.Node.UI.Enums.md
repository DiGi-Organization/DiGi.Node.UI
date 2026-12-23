#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Enums Namespace
### Enums

<a name='DiGi.Node.UI.Enums.NodeExitChoice'></a>

## NodeExitChoice Enum

What the user chose when the tray was asked to exit while a job runs \(16 §6\.3\)\.

```csharp
public enum NodeExitChoice
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeExitChoice.Undefined'></a>

`Undefined` 0

Nothing was chosen: the tray keeps running\.

<a name='DiGi.Node.UI.Enums.NodeExitChoice.HandBack'></a>

`HandBack` 1

The jobs are given back and the tray exits\.

<a name='DiGi.Node.UI.Enums.NodeExitChoice.Cancel'></a>

`Cancel` 2

The jobs are canceled and the tray exits\.

<a name='DiGi.Node.UI.Enums.NodeOutboxKind'></a>

## NodeOutboxKind Enum

How a job ended, which decides the route its end is reported on\.

```csharp
public enum NodeOutboxKind
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeOutboxKind.Undefined'></a>

`Undefined` 0

Not set\.

<a name='DiGi.Node.UI.Enums.NodeOutboxKind.Complete'></a>

`Complete` 1

The job finished and has a result\.

<a name='DiGi.Node.UI.Enums.NodeOutboxKind.Fail'></a>

`Fail` 2

The job failed\.

<a name='DiGi.Node.UI.Enums.NodeOutboxKind.Canceled'></a>

`Canceled` 3

The job was canceled\.

<a name='DiGi.Node.UI.Enums.NodeOutboxKind.Abandon'></a>

`Abandon` 4

The job was handed back at the machine \(`abandon` with `HandedBack`\)\.

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState'></a>

## NodeOutputDeliveryState Enum

How the upload of the outputs of a job stands\.

```csharp
public enum NodeOutputDeliveryState
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState.Undefined'></a>

`Undefined` 0

Not known\.

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState.Sending'></a>

`Sending` 1

The outputs are on their way\.

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState.Delivered'></a>

`Delivered` 2

The server has every output: the end of the job can be posted\.

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState.Refused'></a>

`Refused` 3

The server takes nothing for this claim anymore\.

<a name='DiGi.Node.UI.Enums.NodeOutputDeliveryState.Failed'></a>

`Failed` 4

The server cannot take the outputs, so the job fails\.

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

<a name='DiGi.Node.UI.Enums.NodeUpdateChoice'></a>

## NodeUpdateChoice Enum

What the user chose when an update was asked for while a job runs \(09 §5\)\.

```csharp
public enum NodeUpdateChoice
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeUpdateChoice.Undefined'></a>

`Undefined` 0

Nothing was chosen: there is no update now\.

<a name='DiGi.Node.UI.Enums.NodeUpdateChoice.Cancel'></a>

`Cancel` 1

The jobs are canceled and the update is installed\.

<a name='DiGi.Node.UI.Enums.NodeUpdateChoice.WhenFinished'></a>

`WhenFinished` 2

No new job starts, and the update is installed when the running ones ended\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType'></a>

## NodeWorkerMessageType Enum

What a line of the worker says\.

```csharp
public enum NodeWorkerMessageType
```
### Fields

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Undefined'></a>

`Undefined` 0

Not set\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Started'></a>

`Started` 1

The worker runs\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Progress'></a>

`Progress` 2

The progress of the job\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Log'></a>

`Log` 3

A line for the log of the job\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Checkpoint'></a>

`Checkpoint` 4

A checkpoint\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Result'></a>

`Result` 5

The job finished\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Error'></a>

`Error` 6

The job failed\.

<a name='DiGi.Node.UI.Enums.NodeWorkerMessageType.Output'></a>

`Output` 7

A file of an output of a step is complete\.