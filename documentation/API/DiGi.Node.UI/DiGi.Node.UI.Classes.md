#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Classes Namespace
### Classes

<a name='DiGi.Node.UI.Classes.CngNodeKey'></a>

## CngNodeKey Class

A persisted ECDSA P\-256 key of the Windows key storage \(CNG\), used as a node key\.

```csharp
public sealed class CngNodeKey : DiGi.Node.UI.Interfaces.INodeKey, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CngNodeKey

Implements [INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.CngNodeKey.CngNodeKey(System.Security.Cryptography.CngKey,string,DiGi.Node.Enums.NodeKeyKind,string)'></a>

## CngNodeKey\(CngKey, string, NodeKeyKind, string\) Constructor

Initializes a new instance of the [CngNodeKey](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.CngNodeKey 'DiGi\.Node\.UI\.Classes\.CngNodeKey') class\. The instance owns the handle of the key and disposes it\.

```csharp
public CngNodeKey(System.Security.Cryptography.CngKey cngKey, string name, DiGi.Node.Enums.NodeKeyKind keyKind, string publicKey);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.CngNodeKey.CngNodeKey(System.Security.Cryptography.CngKey,string,DiGi.Node.Enums.NodeKeyKind,string).cngKey'></a>

`cngKey` [System\.Security\.Cryptography\.CngKey](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cngkey 'System\.Security\.Cryptography\.CngKey')

The open key\.

<a name='DiGi.Node.UI.Classes.CngNodeKey.CngNodeKey(System.Security.Cryptography.CngKey,string,DiGi.Node.Enums.NodeKeyKind,string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key in the Windows key storage\.

<a name='DiGi.Node.UI.Classes.CngNodeKey.CngNodeKey(System.Security.Cryptography.CngKey,string,DiGi.Node.Enums.NodeKeyKind,string).keyKind'></a>

`keyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the key is kept\.

<a name='DiGi.Node.UI.Classes.CngNodeKey.CngNodeKey(System.Security.Cryptography.CngKey,string,DiGi.Node.Enums.NodeKeyKind,string).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public key as a Base64 SubjectPublicKeyInfo\.
### Properties

<a name='DiGi.Node.UI.Classes.CngNodeKey.KeyKind'></a>

## CngNodeKey\.KeyKind Property

Gets where the key is kept\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

Implements [KeyKind](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey.KeyKind 'DiGi\.Node\.UI\.Interfaces\.INodeKey\.KeyKind')

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.UI.Classes.CngNodeKey.Name'></a>

## CngNodeKey\.Name Property

Gets the name of the key in the Windows key storage\.

```csharp
public string Name { get; }
```

Implements [Name](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey.Name 'DiGi\.Node\.UI\.Interfaces\.INodeKey\.Name')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.CngNodeKey.PublicKey'></a>

## CngNodeKey\.PublicKey Property

Gets the public key as a Base64 SubjectPublicKeyInfo, the form the server reads\.

```csharp
public string PublicKey { get; }
```

Implements [PublicKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey.PublicKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey\.PublicKey')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.CngNodeKey.Dispose()'></a>

## CngNodeKey\.Dispose\(\) Method

Releases the handle of the key\. The key stays in the Windows key storage\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.CngNodeKey.Sign(byte[])'></a>

## CngNodeKey\.Sign\(byte\[\]\) Method

Signs the bytes with ECDSA P\-256 and SHA\-256 in the IEEE P1363 encoding \(64 bytes\)\.

```csharp
public byte[]? Sign(byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.CngNodeKey.Sign(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bytes to sign\.

Implements [Sign\(byte\[\]\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey.Sign(byte[]) 'DiGi\.Node\.UI\.Interfaces\.INodeKey\.Sign\(byte\[\]\)')

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The signature, or null when the bytes are null or Windows refuses to sign\.

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore'></a>

## CngNodeKeyStore Class

The node keys of the current Windows user in the Windows key storage \(CNG\): created with export disabled, in the TPM \(`Microsoft Platform Crypto Provider`\) when it works, else in the software key storage\.

```csharp
public class CngNodeKeyStore : DiGi.Node.UI.Interfaces.INodeKeyStore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → CngNodeKeyStore

Implements [INodeKeyStore](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore')
### Methods

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Create(string)'></a>

## CngNodeKeyStore\.Create\(string\) Method

Creates a new ECDSA P\-256 key with export disabled, in the TPM when it can create one and sign with it, else in the software key storage\.

```csharp
public DiGi.Node.UI.Interfaces.INodeKey? Create(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Create(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key; a key of this name must not exist yet\.

Implements [Create\(string\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore.Create(string) 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore\.Create\(string\)')

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when the name is empty or taken, or Windows could not create it\.

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Delete(string)'></a>

## CngNodeKeyStore\.Delete\(string\) Method

Deletes a key from whichever storage holds it\.

```csharp
public bool Delete(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Delete(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

Implements [Delete\(string\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore.Delete(string) 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore\.Delete\(string\)')

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when no key of this name is left\.

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Open(string)'></a>

## CngNodeKeyStore\.Open\(string\) Method

Opens an existing key\.

```csharp
public DiGi.Node.UI.Interfaces.INodeKey? Open(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.CngNodeKeyStore.Open(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

Implements [Open\(string\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore.Open(string) 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore\.Open\(string\)')

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when there is none of this name or it cannot be opened\.

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop'></a>

## NodeConnectionLoop Class

The background loop of a paired machine \(08 §6\): about once a minute it keeps the session and rotates the key when due\.

```csharp
public class NodeConnectionLoop
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeConnectionLoop
### Constructors

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.NodeConnectionLoop(DiGi.Node.UI.Classes.NodeSession,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeConnectionLoop\(NodeSession, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeConnectionLoop](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeConnectionLoop 'DiGi\.Node\.UI\.Classes\.NodeConnectionLoop') class\.

```csharp
public NodeConnectionLoop(DiGi.Node.UI.Classes.NodeSession nodeSession, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.NodeConnectionLoop(DiGi.Node.UI.Classes.NodeSession,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session to keep\.

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.NodeConnectionLoop(DiGi.Node.UI.Classes.NodeSession,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.NodeConnectionLoop(DiGi.Node.UI.Classes.NodeSession,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two rounds, or null to wait on the clock\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.RunAsync(System.Threading.CancellationToken)'></a>

## NodeConnectionLoop\.RunAsync\(CancellationToken\) Method

Runs until cancelled\. A failure of one round is logged and the next round follows\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeConnectionLoop.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the loop\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends only with the cancellation\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop'></a>

## NodeHeartbeatLoop Class

The heartbeat of a paired machine \(04 §3\): it reports what the machine is doing, long\-polls while there is room for a job and keeps the last answer\. One request is in flight at a time\.

[Signal\(bool\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop.Signal(bool) 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop\.Signal\(bool\)') and the properties are thread-safe. [HeartbeatChanged](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop.HeartbeatChanged 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop\.HeartbeatChanged') is raised on the thread of the loop.

The delay is used for the pause between two requests and for the look at the local activity while a request is held, so a replacement must not end at once for that look ([ActivityWatch](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.ActivityWatch 'DiGi\.Node\.UI\.Constants\.Timing\.ActivityWatch')).

```csharp
public class NodeHeartbeatLoop
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeHeartbeatLoop
### Constructors

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeHeartbeatLoop\(INodeMachine, NodeSession, NodeWebAPIClient, Func\<NodeSettingOptions\>, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeHeartbeatLoop](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop') class\.

```csharp
public NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine nodeMachine, DiGi.Node.UI.Classes.NodeSession nodeSession, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions> func_NodeSettingOptions, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeMachine'></a>

`nodeMachine` [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')

The computer the heartbeat describes\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session of the machine\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gives the settings in use; it is called on the thread of the loop\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait, or null to wait on the clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.IsDelivered'></a>

## NodeHeartbeatLoop\.IsDelivered Property

Gets whether the last heartbeat got through, or null before the first one ended\.

```csharp
public System.Nullable<bool> IsDelivered { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.IsUpdateRequired'></a>

## NodeHeartbeatLoop\.IsUpdateRequired Property

Gets a value indicating whether the server asks for a newer version of the tray\.

```csharp
public bool IsUpdateRequired { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.MinimumVersion'></a>

## NodeHeartbeatLoop\.MinimumVersion Property

Gets the lowest version the server gives jobs to, when [IsUpdateRequired](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop.IsUpdateRequired 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop\.IsUpdateRequired') is true\.

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeBusyReason'></a>

## NodeHeartbeatLoop\.NodeBusyReason Property

Gets the reason the machine claims nothing, as it was last looked at\.

```csharp
public DiGi.Node.Enums.NodeBusyReason NodeBusyReason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatResult'></a>

## NodeHeartbeatLoop\.NodeHeartbeatResult Property

Gets the last answer of the server, or null before the first one\. A heartbeat that fails keeps it\.

```csharp
public DiGi.Node.Classes.NodeHeartbeatResult? NodeHeartbeatResult { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeHeartbeatResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatresult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeSpecification'></a>

## NodeHeartbeatLoop\.NodeSpecification Property

Gets the specification of the machine as it was last collected, or null\.

```csharp
public DiGi.Node.Classes.NodeSpecification? NodeSpecification { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeState'></a>

## NodeHeartbeatLoop\.NodeState Property

Gets the state of the machine as it was last looked at\.

```csharp
public DiGi.Node.Enums.NodeState NodeState { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestate 'DiGi\.Node\.Enums\.NodeState')
### Methods

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.RunAsync(System.Threading.CancellationToken)'></a>

## NodeHeartbeatLoop\.RunAsync\(CancellationToken\) Method

Runs until cancelled\. A failure of one round is logged and the next round follows\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the loop\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends only with the cancellation\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.Signal(bool)'></a>

## NodeHeartbeatLoop\.Signal\(bool\) Method

Says that something changed on this machine: a held request is cancelled and a fresh heartbeat is sent at once\. A wait the server asked for is not shortened\.

```csharp
public void Signal(bool collectSpecification=false);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.Signal(bool).collectSpecification'></a>

`collectSpecification` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the specification is collected again first, as after a resume from sleep\.
### Events

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.HeartbeatChanged'></a>

## NodeHeartbeatLoop\.HeartbeatChanged Event

Occurs after a heartbeat got an answer or failed, and when the activity or the specification of the machine changed\.

```csharp
public event EventHandler? HeartbeatChanged;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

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

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_)'></a>

## NodeIdentity\(Nullable\<Guid\>, string, NodeKeyKind, string, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity') class\.

```csharp
public NodeIdentity(System.Nullable<System.Guid> nodeId, string? keyName, DiGi.Node.Enums.NodeKeyKind keyKind, string? pendingKeyName, System.Nullable<System.DateTimeOffset> keyCreatedAt);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id the server gave this machine, or null until pairing is approved\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_).keyName'></a>

`keyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the node key in the Windows key storage, or null when no key exists yet\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_).keyKind'></a>

`keyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the node key is kept\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_).pendingKeyName'></a>

`pendingKeyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the new key while a key rotation is not yet confirmed, or null when no rotation is running\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_).keyCreatedAt'></a>

`keyCreatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the current node key was created, used to rotate it in time, or null when unknown\.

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

<a name='DiGi.Node.UI.Classes.NodeIdentity.KeyCreatedAt'></a>

## NodeIdentity\.KeyCreatedAt Property

Gets when the current node key was created, used to rotate it in time, or null when unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> KeyCreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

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

<a name='DiGi.Node.UI.Classes.NodePairingFlow'></a>

## NodePairingFlow Class

The pairing of this machine with a DiGi account \(04 §2\): it creates the node key, names it in identity\.json, asks for a code and polls until the user approved it\. A pairing that fails or is cancelled deletes the key it created and restores the earlier identity\.

```csharp
public class NodePairingFlow
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePairingFlow
### Constructors

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine)'></a>

## NodePairingFlow\(INodeKeyStore, NodeWebAPIClient, string, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>, INodeMachine\) Constructor

Initializes a new instance of the [NodePairingFlow](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePairingFlow 'DiGi\.Node\.UI\.Classes\.NodePairingFlow') class\.

```csharp
public NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore nodeKeyStore, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string identityPath, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null, DiGi.Node.UI.Interfaces.INodeMachine? nodeMachine=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).nodeKeyStore'></a>

`nodeKeyStore` [INodeKeyStore](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore')

The place of the node keys\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).identityPath'></a>

`identityPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of identity\.json\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two polls, or null to wait on the clock\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.NodePairingFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Interfaces.INodeMachine).nodeMachine'></a>

`nodeMachine` [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')

The computer, whose specification is sent as its hardware, or null to send none\.
### Methods

<a name='DiGi.Node.UI.Classes.NodePairingFlow.PairAsync(string,System.Action_DiGi.Node.Classes.NodePairingResult_,System.Threading.CancellationToken)'></a>

## NodePairingFlow\.PairAsync\(string, Action\<NodePairingResult\>, CancellationToken\) Method

Pairs this machine\. On success identity\.json names the machine and its key, and the keys of an earlier pairing are deleted\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodePairingFlowResult> PairAsync(string? machineName, System.Action<DiGi.Node.Classes.NodePairingResult>? started=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePairingFlow.PairAsync(string,System.Action_DiGi.Node.Classes.NodePairingResult_,System.Threading.CancellationToken).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the machine is shown under\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.PairAsync(string,System.Action_DiGi.Node.Classes.NodePairingResult_,System.Threading.CancellationToken).started'></a>

`started` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[DiGi\.Node\.Classes\.NodePairingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingresult 'DiGi\.Node\.Classes\.NodePairingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Called once with the codes to show to the user\.

<a name='DiGi.Node.UI.Classes.NodePairingFlow.PairAsync(string,System.Action_DiGi.Node.Classes.NodePairingResult_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the pairing; a requested cancellation is thrown after the clean\-up\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodePairingFlowResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePairingFlowResult 'DiGi\.Node\.UI\.Classes\.NodePairingFlowResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
How the pairing ended\.

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult'></a>

## NodePairingFlowResult Class

The end of a pairing\.

```csharp
public class NodePairingFlowResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePairingFlowResult
### Constructors

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.NodePairingFlowResult(DiGi.Node.UI.Enums.NodePairingStatus,System.Nullable_System.Guid_,string)'></a>

## NodePairingFlowResult\(NodePairingStatus, Nullable\<Guid\>, string\) Constructor

Initializes a new instance of the [NodePairingFlowResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePairingFlowResult 'DiGi\.Node\.UI\.Classes\.NodePairingFlowResult') class\.

```csharp
public NodePairingFlowResult(DiGi.Node.UI.Enums.NodePairingStatus status, System.Nullable<System.Guid> nodeId, string? message);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.NodePairingFlowResult(DiGi.Node.UI.Enums.NodePairingStatus,System.Nullable_System.Guid_,string).status'></a>

`status` [NodePairingStatus](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodePairingStatus 'DiGi\.Node\.UI\.Enums\.NodePairingStatus')

How the pairing ended\.

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.NodePairingFlowResult(DiGi.Node.UI.Enums.NodePairingStatus,System.Nullable_System.Guid_,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the machine after a successful pairing, else null\.

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.NodePairingFlowResult(DiGi.Node.UI.Enums.NodePairingStatus,System.Nullable_System.Guid_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What to tell the user after a pairing that did not succeed, else null\.
### Properties

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.Message'></a>

## NodePairingFlowResult\.Message Property

Gets what to tell the user after a pairing that did not succeed, else null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.NodeId'></a>

## NodePairingFlowResult\.NodeId Property

Gets the id of the machine after a successful pairing, else null\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodePairingFlowResult.Status'></a>

## NodePairingFlowResult\.Status Property

Gets how the pairing ended\.

```csharp
public DiGi.Node.UI.Enums.NodePairingStatus Status { get; }
```

#### Property Value
[NodePairingStatus](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodePairingStatus 'DiGi\.Node\.UI\.Enums\.NodePairingStatus')

<a name='DiGi.Node.UI.Classes.NodeSession'></a>

## NodeSession Class

The session of a paired machine \(04 §2\.5\) and the two\-phase rotation of its key \(04 §2\.1 rule 6\)\. The token is held in memory only; identity\.json names the keys\.

Thread-safe: one request sequence runs at a time, and callers that wait for it get its outcome. A key is deleted only once the server has accepted the one that stays, so a lost answer or a power cut at any point leaves a key the server accepts.

```csharp
public sealed class NodeSession : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSession

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeSession.NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider)'></a>

## NodeSession\(INodeKeyStore, NodeWebAPIClient, string, TimeProvider\) Constructor

Initializes a new instance of the [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession') class\.

```csharp
public NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore nodeKeyStore, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string identityPath, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSession.NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider).nodeKeyStore'></a>

`nodeKeyStore` [INodeKeyStore](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore')

The place of the node keys\.

<a name='DiGi.Node.UI.Classes.NodeSession.NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodeSession.NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider).identityPath'></a>

`identityPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of identity\.json\.

<a name='DiGi.Node.UI.Classes.NodeSession.NodeSession(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeSession.IsKeyRotationDue'></a>

## NodeSession\.IsKeyRotationDue Property

Gets a value indicating whether the key of this machine is due for rotation: a rotation is not finished, the key is 29 days old or its age is unknown\.

```csharp
public bool IsKeyRotationDue { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSession.IsKeyUnavailable'></a>

## NodeSession\.IsKeyUnavailable Property

Gets a value indicating whether the last refusal came from Windows: it could not open the key of this machine\.

```csharp
public bool IsKeyUnavailable { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeSession.MinimumVersion'></a>

## NodeSession\.MinimumVersion Property

Gets the lowest version of the tray the server accepts, when [State](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession.State 'DiGi\.Node\.UI\.Classes\.NodeSession\.State') is [UpdateRequired](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState.UpdateRequired 'DiGi\.Node\.UI\.Enums\.NodeSessionState\.UpdateRequired')\.

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeSession.NextAttemptAt'></a>

## NodeSession\.NextAttemptAt Property

Gets the time before which no new session is asked for after a failure, or null when the next call may ask at once\.

```csharp
public System.Nullable<System.DateTimeOffset> NextAttemptAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeSession.State'></a>

## NodeSession\.State Property

Gets the state of the connection\. Before the first answer it is [Offline](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState.Offline 'DiGi\.Node\.UI\.Enums\.NodeSessionState\.Offline')\.

```csharp
public DiGi.Node.UI.Enums.NodeSessionState State { get; }
```

#### Property Value
[NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')
### Methods

<a name='DiGi.Node.UI.Classes.NodeSession.Dispose()'></a>

## NodeSession\.Dispose\(\) Method

Releases the lock of the requests\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeSession.GetTokenAsync(System.Threading.CancellationToken)'></a>

## NodeSession\.GetTokenAsync\(CancellationToken\) Method

Gets the session token of this machine\. A new session is opened 12 minutes after the last one, or at once after [Invalidate\(\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession.Invalidate() 'DiGi\.Node\.UI\.Classes\.NodeSession\.Invalidate\(\)'); while the server cannot be reached, the old token is answered as long as it is valid\.

```csharp
public System.Threading.Tasks.Task<string?> GetTokenAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSession.GetTokenAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The token, or null when the machine has no usable session\.

<a name='DiGi.Node.UI.Classes.NodeSession.Invalidate()'></a>

## NodeSession\.Invalidate\(\) Method

Drops the token, because a request with it was answered 401\. The next call of [GetTokenAsync\(CancellationToken\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession.GetTokenAsync(System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Classes\.NodeSession\.GetTokenAsync\(System\.Threading\.CancellationToken\)') opens a new session at once, unless the machine is refused\.

```csharp
public void Invalidate();
```

<a name='DiGi.Node.UI.Classes.NodeSession.Invalidate(string)'></a>

## NodeSession\.Invalidate\(string\) Method

Drops the token only when it is the one that was refused, so that a newer token survives the late 401 of an older request\.

```csharp
public void Invalidate(string? sessionToken);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSession.Invalidate(string).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token the refused request carried\.

<a name='DiGi.Node.UI.Classes.NodeSession.RotateKeyAsync(System.Threading.CancellationToken)'></a>

## NodeSession\.RotateKeyAsync\(CancellationToken\) Method

Rotates the node key when it is due \(04 §2\.1 rule 6\): the new key is named in identity\.json, registered as pending with the signatures of both keys, confirmed with a session of its own, and only then is the old key deleted\. An unfinished rotation is repeated with the same pending key\.

```csharp
public System.Threading.Tasks.Task<bool> RotateKeyAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSession.RotateKeyAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
true when this call ended a rotation; false when none was due or it could not be finished now\.
### Events

<a name='DiGi.Node.UI.Classes.NodeSession.StateChanged'></a>

## NodeSession\.StateChanged Event

Occurs when [State](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession.State 'DiGi\.Node\.UI\.Classes\.NodeSession\.State') changes, after the first answer and after the first one of another machine\. It is raised on the thread that did the request\.

```csharp
public event EventHandler? StateChanged;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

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

Initializes a new instance of the [NodeTrayApplicationContext](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayApplicationContext 'DiGi\.Node\.UI\.Classes\.NodeTrayApplicationContext') class: it reads the data folder, builds the tray, applies Start with Windows and, for a paired machine, starts the connection to the server and the heartbeat\. A second start and a blocked start do none of this\.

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

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.Stop()'></a>

## NodeTrayApplicationContext\.Stop\(\) Method

Ends the connection, the heartbeat and a running pairing and waits a moment for them, so that a cancelled pairing cleans up before the process ends\.

```csharp
public void Stop();
```

<a name='DiGi.Node.UI.Classes.NodeTrayData'></a>

## NodeTrayData Class

The content of state\.json: what the tray remembers between starts and the user does not set\. It holds no secret\.

```csharp
public class NodeTrayData : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeTrayData

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string)'></a>

## NodeTrayData\(bool, string\) Constructor

Initializes a new instance of the [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData') class\.

```csharp
public NodeTrayData(bool isBudgetNoticeClosed, string? problemReportAddress);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string).isBudgetNoticeClosed'></a>

`isBudgetNoticeClosed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user closed the notice that says what the machine gives\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string).problemReportAddress'></a>

`problemReportAddress` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where problems are reported, as the server last said, or null\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(DiGi.Node.UI.Classes.NodeTrayData)'></a>

## NodeTrayData\(NodeTrayData\) Constructor

Initializes a new instance of the [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData') class as a copy of another instance\.

```csharp
public NodeTrayData(DiGi.Node.UI.Classes.NodeTrayData? nodeTrayData);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(DiGi.Node.UI.Classes.NodeTrayData).nodeTrayData'></a>

`nodeTrayData` [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(System.Text.Json.Nodes.JsonObject)'></a>

## NodeTrayData\(JsonObject\) Constructor

Initializes a new instance of the [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData') class from its JSON representation\.

```csharp
public NodeTrayData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeTrayData.IsBudgetNoticeClosed'></a>

## NodeTrayData\.IsBudgetNoticeClosed Property

Gets a value indicating whether the user closed the notice that says what the machine gives\.

```csharp
public bool IsBudgetNoticeClosed { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeTrayData.ProblemReportAddress'></a>

## NodeTrayData\.ProblemReportAddress Property

Gets where problems are reported, as the server last said, or null\.

```csharp
public string? ProblemReportAddress { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient'></a>

## NodeWebAPIClient Class

The calls of the tray to the node web API \(04 §2\)\. A network error or a timeout is an answer of status 0, never an exception; only a requested cancellation is thrown\.

```csharp
public class NodeWebAPIClient
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWebAPIClient
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.NodeWebAPIClient(System.Net.Http.HttpClient,string,System.Nullable_System.TimeSpan_)'></a>

## NodeWebAPIClient\(HttpClient, string, Nullable\<TimeSpan\>\) Constructor

Initializes a new instance of the [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient') class\.

```csharp
public NodeWebAPIClient(System.Net.Http.HttpClient httpClient, string? applicationVersion, System.Nullable<System.TimeSpan> timeout=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.NodeWebAPIClient(System.Net.Http.HttpClient,string,System.Nullable_System.TimeSpan_).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client to send with; its base address is the address of the server\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.NodeWebAPIClient(System.Net.Http.HttpClient,string,System.Nullable_System.TimeSpan_).applicationVersion'></a>

`applicationVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the tray, sent with every request\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.NodeWebAPIClient(System.Net.Http.HttpClient,string,System.Nullable_System.TimeSpan_).timeout'></a>

`timeout` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The longest time one request may take, or null for [Request](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.Request 'DiGi\.Node\.UI\.Constants\.Timing\.Request')\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ApplicationVersion'></a>

## NodeWebAPIClient\.ApplicationVersion Property

Gets the version of the tray, sent with every request\.

```csharp
public string? ApplicationVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ConfirmKeyRotationAsync(string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.ConfirmKeyRotationAsync\(string, CancellationToken\) Method

Confirms the pending node key \(`node/key/rotate/confirm`\), with a session opened by that key\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeIdResult>> ConfirmKeyRotationAsync(string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ConfirmKeyRotationAsync(string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session of the pending key\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ConfirmKeyRotationAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest,string,int,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.HeartbeatAsync\(NodeHeartbeatRequest, string, int, CancellationToken\) Method

Reports the state of the machine \(`node/heartbeat?wait=`\)\. The server may hold the answer up to the asked seconds, so the time limit of the request is that much longer\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeHeartbeatResult>> HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest? nodeHeartbeatRequest, string? sessionToken, int waitSeconds=0, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest,string,int,System.Threading.CancellationToken).nodeHeartbeatRequest'></a>

`nodeHeartbeatRequest` [DiGi\.Node\.Classes\.NodeHeartbeatRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatrequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest')

What the machine reports\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest,string,int,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest,string,int,System.Threading.CancellationToken).waitSeconds'></a>

`waitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The longest time the server may hold the answer, in seconds; 0 asks for an answer at once\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.HeartbeatAsync(DiGi.Node.Classes.NodeHeartbeatRequest,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeHeartbeatResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatresult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PairingTokenAsync(DiGi.Node.Classes.NodePairingTokenRequest,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.PairingTokenAsync\(NodePairingTokenRequest, CancellationToken\) Method

Polls for the result of a pairing \(`node/pairings/token`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeIdResult>> PairingTokenAsync(DiGi.Node.Classes.NodePairingTokenRequest? nodePairingTokenRequest, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PairingTokenAsync(DiGi.Node.Classes.NodePairingTokenRequest,System.Threading.CancellationToken).nodePairingTokenRequest'></a>

`nodePairingTokenRequest` [DiGi\.Node\.Classes\.NodePairingTokenRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingtokenrequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest')

The device code and its signature\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PairingTokenAsync(DiGi.Node.Classes.NodePairingTokenRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.RotateKeyAsync(DiGi.Node.Classes.NodeKeyRotateRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.RotateKeyAsync\(NodeKeyRotateRequest, string, CancellationToken\) Method

Registers a new node key as pending \(`node/key/rotate`\), with a session of the current key\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeIdResult>> RotateKeyAsync(DiGi.Node.Classes.NodeKeyRotateRequest? nodeKeyRotateRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.RotateKeyAsync(DiGi.Node.Classes.NodeKeyRotateRequest,string,System.Threading.CancellationToken).nodeKeyRotateRequest'></a>

`nodeKeyRotateRequest` [DiGi\.Node\.Classes\.NodeKeyRotateRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodekeyrotaterequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest')

The new key and the signatures of both keys\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.RotateKeyAsync(DiGi.Node.Classes.NodeKeyRotateRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.RotateKeyAsync(DiGi.Node.Classes.NodeKeyRotateRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionAsync(DiGi.Node.Classes.NodeSessionRequest,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.SessionAsync\(NodeSessionRequest, CancellationToken\) Method

Opens a session with a signed challenge \(`node/session`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeSessionResult>> SessionAsync(DiGi.Node.Classes.NodeSessionRequest? nodeSessionRequest, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionAsync(DiGi.Node.Classes.NodeSessionRequest,System.Threading.CancellationToken).nodeSessionRequest'></a>

`nodeSessionRequest` [DiGi\.Node\.Classes\.NodeSessionRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionrequest 'DiGi\.Node\.Classes\.NodeSessionRequest')

The machine, the challenge and the signature\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionAsync(DiGi.Node.Classes.NodeSessionRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeSessionResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionresult 'DiGi\.Node\.Classes\.NodeSessionResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionChallengeAsync(DiGi.Node.Classes.NodeSessionChallengeRequest,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.SessionChallengeAsync\(NodeSessionChallengeRequest, CancellationToken\) Method

Asks for a challenge to sign \(`node/session/challenge`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeSessionChallengeResult>> SessionChallengeAsync(DiGi.Node.Classes.NodeSessionChallengeRequest? nodeSessionChallengeRequest, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionChallengeAsync(DiGi.Node.Classes.NodeSessionChallengeRequest,System.Threading.CancellationToken).nodeSessionChallengeRequest'></a>

`nodeSessionChallengeRequest` [DiGi\.Node\.Classes\.NodeSessionChallengeRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionchallengerequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest')

The machine that asks\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SessionChallengeAsync(DiGi.Node.Classes.NodeSessionChallengeRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeSessionChallengeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesessionchallengeresult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartPairingAsync(DiGi.Node.Classes.NodePairingRequest,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.StartPairingAsync\(NodePairingRequest, CancellationToken\) Method

Starts a pairing \(`node/pairings`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodePairingResult>> StartPairingAsync(DiGi.Node.Classes.NodePairingRequest? nodePairingRequest, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartPairingAsync(DiGi.Node.Classes.NodePairingRequest,System.Threading.CancellationToken).nodePairingRequest'></a>

`nodePairingRequest` [DiGi\.Node\.Classes\.NodePairingRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingrequest 'DiGi\.Node\.Classes\.NodePairingRequest')

The machine and its public key\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartPairingAsync(DiGi.Node.Classes.NodePairingRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodePairingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairingresult 'DiGi\.Node\.Classes\.NodePairingResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_'></a>

## NodeWebAPIResult\<T\> Class

The answer of one call of an HTTP client\.

```csharp
public class NodeWebAPIResult<T>
    where T : class
```
#### Type parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.T'></a>

`T`

The type of the parsed body of a successful answer

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWebAPIResult\<T\>
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string)'></a>

## NodeWebAPIResult\(int, T, string, string, Nullable\<TimeSpan\>, string\) Constructor

Creates a new [NodeWebAPIResult&lt;T&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>') from the pieces of one answer\.

```csharp
public NodeWebAPIResult(int statusCode, T? value, string? code, string? message, System.Nullable<System.TimeSpan> retryAfter, string? minimumVersion=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).statusCode'></a>

`statusCode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The HTTP status; 0 when no answer arrived

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).value'></a>

`value` [T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_.T 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\.T')

The parsed body of a successful answer

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).code'></a>

`code` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The refusal code of the server

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The refusal text

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).retryAfter'></a>

`retryAfter` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long the server asks to wait

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.NodeWebAPIResult(int,T,string,string,System.Nullable_System.TimeSpan_,string).minimumVersion'></a>

`minimumVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The lowest version of the tray the server accepts, from a 426 answer
### Properties

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.Code'></a>

## NodeWebAPIResult\<T\>\.Code Property

The refusal code of the server

```csharp
public string? Code { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.IsNetworkFailure'></a>

## NodeWebAPIResult\<T\>\.IsNetworkFailure Property

True when [StatusCode](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_.StatusCode 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\.StatusCode') is 0

```csharp
public bool IsNetworkFailure { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.IsSuccess'></a>

## NodeWebAPIResult\<T\>\.IsSuccess Property

True when [StatusCode](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_.StatusCode 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\.StatusCode') is from 200 to 299 and [Value](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_.Value 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\.Value') is not null

```csharp
public bool IsSuccess { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.Message'></a>

## NodeWebAPIResult\<T\>\.Message Property

The refusal text

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.MinimumVersion'></a>

## NodeWebAPIResult\<T\>\.MinimumVersion Property

The lowest version of the tray the server accepts, from a 426 answer

```csharp
public string? MinimumVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.RetryAfter'></a>

## NodeWebAPIResult\<T\>\.RetryAfter Property

How long the server asks to wait

```csharp
public System.Nullable<System.TimeSpan> RetryAfter { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.StatusCode'></a>

## NodeWebAPIResult\<T\>\.StatusCode Property

The HTTP status; 0 when no answer arrived

```csharp
public int StatusCode { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeWebAPIResult_T_.Value'></a>

## NodeWebAPIResult\<T\>\.Value Property

The parsed body of a successful answer

```csharp
public T? Value { get; }
```

#### Property Value
[T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_.T 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\.T')

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine'></a>

## WindowsNodeMachine Class

What Windows says about this computer \(04 §3\.1\), read without administrator rights and without WMI\. A value that cannot be read is null\.

```csharp
public class WindowsNodeMachine : DiGi.Node.UI.Interfaces.INodeMachine
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsNodeMachine

Implements [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')
### Constructors

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.WindowsNodeMachine(string)'></a>

## WindowsNodeMachine\(string\) Constructor

Initializes a new instance of the [WindowsNodeMachine](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeMachine 'DiGi\.Node\.UI\.Classes\.WindowsNodeMachine') class and takes the first processor sample\.

```csharp
public WindowsNodeMachine(string? dataDirectory);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.WindowsNodeMachine(string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray, whose volume's free space is reported; null gives no free space\.
### Methods

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.AvailableMemoryMiB()'></a>

## WindowsNodeMachine\.AvailableMemoryMiB\(\) Method

Gets the physical memory that is free now\.

```csharp
public System.Nullable<int> AvailableMemoryMiB();
```

Implements [AvailableMemoryMiB\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.AvailableMemoryMiB() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.AvailableMemoryMiB\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The memory in MiB, or null when Windows does not say\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.CpuPercent()'></a>

## WindowsNodeMachine\.CpuPercent\(\) Method

Gets the processor use of the whole machine, all programs together, averaged since the last value\. A call less than 5 seconds after the last sample answers the last value\.

```csharp
public System.Nullable<int> CpuPercent();
```

Implements [CpuPercent\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.CpuPercent() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.CpuPercent\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The use from 0 to 100, or null when it cannot be read or nothing was averaged yet\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.IdleTime()'></a>

## WindowsNodeMachine\.IdleTime\(\) Method

Gets the time since the last keyboard or mouse input of the user in this Windows session\.

```csharp
public System.Nullable<System.TimeSpan> IdleTime();
```

Implements [IdleTime\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.IdleTime() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.IdleTime\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time, or null when Windows does not say\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.IsOnBattery()'></a>

## WindowsNodeMachine\.IsOnBattery\(\) Method

Gets whether the computer runs on battery\.

```csharp
public System.Nullable<bool> IsOnBattery();
```

Implements [IsOnBattery\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.IsOnBattery() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.IsOnBattery\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
true on battery, false on mains power and for a computer without a battery, or null when Windows does not say\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.OsBuild()'></a>

## WindowsNodeMachine\.OsBuild\(\) Method

Gets the build number of Windows\.

```csharp
public System.Nullable<int> OsBuild();
```

Implements [OsBuild\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.OsBuild() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.OsBuild\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The build, or null when it cannot be read\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.OsUpdatedAt()'></a>

## WindowsNodeMachine\.OsUpdatedAt\(\) Method

Gets the time of the last installed Windows quality update\.

```csharp
public System.Nullable<System.DateTimeOffset> OsUpdatedAt();
```

Implements [OsUpdatedAt\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.OsUpdatedAt() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.OsUpdatedAt\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time of the installation, or null when it cannot be read\.

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.Specification()'></a>

## WindowsNodeMachine\.Specification\(\) Method

Gets the description of the computer\. It reads the hardware, so it can take a second\.

```csharp
public DiGi.Node.Classes.NodeSpecification? Specification();
```

Implements [Specification\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.Specification() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.Specification\(\)')

#### Returns
[DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')  
The description, or null when neither the processor, the memory nor the Windows build can be read\.