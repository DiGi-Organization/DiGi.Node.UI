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

<a name='DiGi.Node.UI.Classes.NativeMethods'></a>

## NativeMethods Class

The Windows functions and structures the launcher of the worker needs\. No logic here\.

```csharp
internal static class NativeMethods
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NativeMethods

<a name='DiGi.Node.UI.Classes.NodeArtifactCache'></a>

## NodeArtifactCache Class

The input files on this computer \(18 §4\.2\), each a gzip file named by its id\. A file is downloaded once, whichever jobs need it, continued after an interruption, and gets its name only when its content has that id\.

The folder `artifacts` stays closed to sandboxes. The inputs of somebody else's job never get into it: they are downloaded into the folder of that job.

```csharp
internal sealed class NodeArtifactCache : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactCache

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeArtifactCache\(string, NodeWebAPIClient, Func\<NodeSettingOptions\>, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeArtifactCache](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeArtifactCache 'DiGi\.Node\.UI\.Classes\.NodeArtifactCache') class\.

```csharp
public NodeArtifactCache(string dataDirectory, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions?> func_NodeSettingOptions, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\. It is not the client of the control requests, so a download never holds up a lease \(16 §8\.1\)\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gets the current settings\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the one of the system\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.NodeArtifactCache(string,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two tries, or null for the real wait\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.DiscardDamagedAsync(string,DiGi.Node.Enums.NodeArtifactKind,string,System.Threading.CancellationToken)'></a>

## NodeArtifactCache\.DiscardDamagedAsync\(string, NodeArtifactKind, string, CancellationToken\) Method

Deletes a stored file whose content is damaged, so that the next look downloads it again\. One that is in order, because another job fetched it again already, stays\.

```csharp
public System.Threading.Tasks.Task DiscardDamagedAsync(string sha256, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, string? directory_Private, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.DiscardDamagedAsync(string,DiGi.Node.Enums.NodeArtifactKind,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.DiscardDamagedAsync(string,DiGi.Node.Enums.NodeArtifactKind,string,System.Threading.CancellationToken).nodeArtifactKind'></a>

`nodeArtifactKind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifact holds\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.DiscardDamagedAsync(string,DiGi.Node.Enums.NodeArtifactKind,string,System.Threading.CancellationToken).directory_Private'></a>

`directory_Private` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of a job that may leave nothing in the cache, or null for the cache\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.DiscardDamagedAsync(string,DiGi.Node.Enums.NodeArtifactKind,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the check\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.Dispose()'></a>

## NodeArtifactCache\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken)'></a>

## NodeArtifactCache\.OpenAsync\(Guid, string, NodeArtifactKind, string, NodeJobToken, CancellationToken\) Method

Opens the gzip file of an input, downloaded first when it is not there\. While it is open, nothing changes it, and a sweep takes only its name\. Jobs that need the same file share the download\.

```csharp
public System.Threading.Tasks.Task<(System.IO.FileStream? FileStream,DiGi.Node.UI.Classes.NodeWorkerOutcome? NodeWorkerOutcome)> OpenAsync(System.Guid jobId, string? sha256, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, string? directory_Private, DiGi.Node.UI.Classes.NodeJobToken nodeJobToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job, whose token opens the file on the server\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeArtifactKind'></a>

`nodeArtifactKind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifact holds, which is a part of its id\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).directory_Private'></a>

`directory_Private` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of a job that may leave nothing in the cache, or null for the cache\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobToken'></a>

`nodeJobToken` [NodeJobToken](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobToken 'DiGi\.Node\.UI\.Classes\.NodeJobToken')

The newest token of the job\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.OpenAsync(System.Guid,string,DiGi.Node.Enums.NodeArtifactKind,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work; what was downloaded so far is kept\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.IO\.FileStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.filestream 'System\.IO\.FileStream')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The open file, which the caller disposes, or how the job ends without it\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.Sweep(long)'></a>

## NodeArtifactCache\.Sweep\(long\) Method

Deletes cached files nobody used for a long time, then those used longest ago until the cache fits into its share, everything of the tray into its disk space, and the disk keeps its free space \(08 §8\)\. A job that reads one of them now goes on\.

```csharp
public void Sweep(long bytes_Needed=0L);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.Sweep(long).bytes_Needed'></a>

`bytes_Needed` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The space that is about to be needed\.

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.TryMakeSpace(long)'></a>

## NodeArtifactCache\.TryMakeSpace\(long\) Method

Makes room on the disk, at the cost of cached files and then of the refused outputs, which are kept only for a look into them\.

```csharp
public bool TryMakeSpace(long bytes_Needed=0L);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeArtifactCache.TryMakeSpace(long).bytes_Needed'></a>

`bytes_Needed` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The space that is about to be needed\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when that much can be written within the settings of the user\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState'></a>

## NodeBenchmarkState Class

The last benchmark of this computer and what it was measured on\.

```csharp
public class NodeBenchmarkState : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeBenchmarkState

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int)'></a>

## NodeBenchmarkState\(BenchmarkSpecification, string, Nullable\<int\>, Nullable\<int\>, int\) Constructor

Initializes a new instance of the [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState') class\.

```csharp
public NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification? benchmarkSpecification, string? cpuModel, System.Nullable<int> logicalProcessors, System.Nullable<int> memoryMiB, int maxCpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int).benchmarkSpecification'></a>

`benchmarkSpecification` [DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')

The scores\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int).cpuModel'></a>

`cpuModel` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The model of the processor\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int).logicalProcessors'></a>

`logicalProcessors` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of logical processors\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The physical memory in MiB\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.Classes.BenchmarkSpecification,string,System.Nullable_int_,System.Nullable_int_,int).maxCpuPercent'></a>

`maxCpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share jobs could use\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.UI.Classes.NodeBenchmarkState)'></a>

## NodeBenchmarkState\(NodeBenchmarkState\) Constructor

Initializes a new instance of the [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState') class as a copy of another instance\.

```csharp
public NodeBenchmarkState(DiGi.Node.UI.Classes.NodeBenchmarkState? nodeBenchmarkState);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(DiGi.Node.UI.Classes.NodeBenchmarkState).nodeBenchmarkState'></a>

`nodeBenchmarkState` [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(System.Text.Json.Nodes.JsonObject)'></a>

## NodeBenchmarkState\(JsonObject\) Constructor

Initializes a new instance of the [NodeBenchmarkState](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeBenchmarkState 'DiGi\.Node\.UI\.Classes\.NodeBenchmarkState') class from its JSON representation\.

```csharp
public NodeBenchmarkState(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.NodeBenchmarkState(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.BenchmarkSpecification'></a>

## NodeBenchmarkState\.BenchmarkSpecification Property

Gets the scores\.

```csharp
public DiGi.Node.Classes.BenchmarkSpecification? BenchmarkSpecification { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.CpuModel'></a>

## NodeBenchmarkState\.CpuModel Property

Gets the model of the processor\.

```csharp
public string? CpuModel { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.LogicalProcessors'></a>

## NodeBenchmarkState\.LogicalProcessors Property

Gets the number of logical processors\.

```csharp
public System.Nullable<int> LogicalProcessors { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.MaxCpuPercent'></a>

## NodeBenchmarkState\.MaxCpuPercent Property

Gets the processor share jobs could use\.

```csharp
public int MaxCpuPercent { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeBenchmarkState.MemoryMiB'></a>

## NodeBenchmarkState\.MemoryMiB Property

Gets the physical memory in MiB\.

```csharp
public System.Nullable<int> MemoryMiB { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeCanary'></a>

## NodeCanary Class

The self\-check of the sandbox \(07 §4\.3\), and the benchmark that uses its package \(04 §3\.2\)\. It runs a package of its own in both sandboxes, lets it try what a job must not be able to do, and tries the same outside to see that it would work there\.

```csharp
internal sealed class NodeCanary
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCanary
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string)'></a>

## NodeCanary\(Func\<NodeWorkerStart,CancellationToken,WindowsNodeWorker\>, string, string, Uri, string\) Constructor

Initializes a new instance of the [NodeCanary](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCanary 'DiGi\.Node\.UI\.Classes\.NodeCanary') class\.

```csharp
public NodeCanary(System.Func<DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker?> func_Start, string dataDirectory, string workerDirectory, System.Uri uri, string profilePrefix="DiGi.Node.Worker.");
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string).func_Start'></a>

`func_Start` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[NodeWorkerStart](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerStart 'DiGi\.Node\.UI\.Classes\.NodeWorkerStart')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[WindowsNodeWorker](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorker 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorker')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Starts a worker the way jobs are started\.

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string).workerDirectory'></a>

`workerDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the worker\.

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string).uri'></a>

`uri` [System\.Uri](https://learn.microsoft.com/en-us/dotnet/api/system.uri 'System\.Uri')

The server a job must not reach\.

<a name='DiGi.Node.UI.Classes.NodeCanary.NodeCanary(System.Func_DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken,DiGi.Node.UI.Classes.WindowsNodeWorker_,string,string,System.Uri,string).profilePrefix'></a>

`profilePrefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The start of the names of the sandbox profiles\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeCanary.MeasureAsync(string,int,System.Nullable_int_,System.Threading.CancellationToken)'></a>

## NodeCanary\.MeasureAsync\(string, int, Nullable\<int\>, CancellationToken\) Method

Measures the speed of the computer with the same package, in LPAC\. It does not run beside the self\-check, which clears the folder they share\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.BenchmarkSpecification?> MeasureAsync(string path, int threads, System.Nullable<int> runMilliseconds=null, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCanary.MeasureAsync(string,int,System.Nullable_int_,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package of the self\-check in the package cache\.

<a name='DiGi.Node.UI.Classes.NodeCanary.MeasureAsync(string,int,System.Nullable_int_,System.Threading.CancellationToken).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads jobs may use\.

<a name='DiGi.Node.UI.Classes.NodeCanary.MeasureAsync(string,int,System.Nullable_int_,System.Threading.CancellationToken).runMilliseconds'></a>

`runMilliseconds` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The length of one of the six runs, or null for the length every score is made with\.

<a name='DiGi.Node.UI.Classes.NodeCanary.MeasureAsync(string,int,System.Nullable_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the measurement at once\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The scores without a time, or null when there is no valid score or it was cancelled\. The processors are free again by then\.

<a name='DiGi.Node.UI.Classes.NodeCanary.RunAsync(string,System.Threading.CancellationToken)'></a>

## NodeCanary\.RunAsync\(string, CancellationToken\) Method

Runs the self\-check\. It takes a few seconds and leaves nothing behind\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeCanaryResult> RunAsync(string path, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCanary.RunAsync(string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package of the self\-check in the package cache\.

<a name='DiGi.Node.UI.Classes.NodeCanary.RunAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels it\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeCanaryResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCanaryResult 'DiGi\.Node\.UI\.Classes\.NodeCanaryResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result\.

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe'></a>

## NodeCanaryProbe Class

One thing the self\-check tries in a sandbox, and what has to come out\.

```csharp
internal sealed class NodeCanaryProbe
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCanaryProbe
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.NodeCanaryProbe(string,bool,string,string[])'></a>

## NodeCanaryProbe\(string, bool, string, string\[\]\) Constructor

Initializes a new instance of the [NodeCanaryProbe](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCanaryProbe 'DiGi\.Node\.UI\.Classes\.NodeCanaryProbe') class\.

```csharp
public NodeCanaryProbe(string name, bool isAllowed, string kind, params string[] arguments);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.NodeCanaryProbe(string,bool,string,string[]).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name in the log\.

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.NodeCanaryProbe(string,bool,string,string[]).isAllowed'></a>

`isAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it has to work; otherwise the sandbox has to stop it\.

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.NodeCanaryProbe(string,bool,string,string[]).kind'></a>

`kind` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The kind, one of the constants of the probe class\.

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.NodeCanaryProbe(string,bool,string,string[]).arguments'></a>

`arguments` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

What to try it with\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.Arguments'></a>

## NodeCanaryProbe\.Arguments Property

Gets what to try it with\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Arguments { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.IsAllowed'></a>

## NodeCanaryProbe\.IsAllowed Property

Gets a value indicating whether it has to work; otherwise the sandbox has to stop it\.

```csharp
public bool IsAllowed { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.Kind'></a>

## NodeCanaryProbe\.Kind Property

Gets the kind\.

```csharp
public string Kind { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeCanaryProbe.Name'></a>

## NodeCanaryProbe\.Name Property

Gets the name in the log\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeCanaryResult'></a>

## NodeCanaryResult Class

The result of the sandbox self\-check\.

```csharp
internal sealed class NodeCanaryResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCanaryResult
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.NodeCanaryResult(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_)'></a>

## NodeCanaryResult\(IEnumerable\<string\>, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [NodeCanaryResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCanaryResult 'DiGi\.Node\.UI\.Classes\.NodeCanaryResult') class\.

```csharp
public NodeCanaryResult(System.Collections.Generic.IEnumerable<string> failures, System.Collections.Generic.IEnumerable<string> unproven);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.NodeCanaryResult(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).failures'></a>

`failures` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

What the sandbox did not do as expected\.

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.NodeCanaryResult(System.Collections.Generic.IEnumerable_string_,System.Collections.Generic.IEnumerable_string_).unproven'></a>

`unproven` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

What could not be judged now, for example the network block without a network\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.Failures'></a>

## NodeCanaryResult\.Failures Property

Gets what the sandbox did not do as expected\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Failures { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.IsOk'></a>

## NodeCanaryResult\.IsOk Property

Gets the answer: true only when everything was tried and came out right, null when nothing failed and something could not be judged\.

```csharp
public System.Nullable<bool> IsOk { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeCanaryResult.Unproven'></a>

## NodeCanaryResult\.Unproven Property

Gets what could not be judged now\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Unproven { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.UI.Classes.NodeCapability'></a>

## NodeCapability Class

The capability that opens the package cache to a sandbox: every worker gets this one and no other \(07 §4\.1\)\.

```csharp
internal sealed class NodeCapability
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCapability
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCapability.NodeCapability(byte[],string)'></a>

## NodeCapability\(byte\[\], string\) Constructor

Initializes a new instance of the [NodeCapability](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCapability 'DiGi\.Node\.UI\.Classes\.NodeCapability') class\.

```csharp
public NodeCapability(byte[] bytes, string sidText);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCapability.NodeCapability(byte[],string).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The security identifier in its binary form\.

<a name='DiGi.Node.UI.Classes.NodeCapability.NodeCapability(byte[],string).sidText'></a>

`sidText` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The same identifier as text\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeCapability.Bytes'></a>

## NodeCapability\.Bytes Property

Gets the security identifier in its binary form\.

```csharp
public byte[] Bytes { get; }
```

#### Property Value
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

<a name='DiGi.Node.UI.Classes.NodeCapability.SidText'></a>

## NodeCapability\.SidText Property

Gets the security identifier as text\.

```csharp
public string SidText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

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

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator'></a>

## NodeCoreAllocator Class

Shares the logical processors among the running jobs so that no two jobs use the same one \(06 §3\.2\)\. Whole physical cores go first, so jobs share a core only when nothing else is left\.

A job stays inside one processor group: on a computer with several groups it gets at most the size of one.

```csharp
public class NodeCoreAllocator
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCoreAllocator
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.NodeCoreAllocator(System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_)'></a>

## NodeCoreAllocator\(IEnumerable\<NodeProcessorCore\>\) Constructor

Initializes a new instance of the [NodeCoreAllocator](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCoreAllocator 'DiGi\.Node\.UI\.Classes\.NodeCoreAllocator') class\.

```csharp
public NodeCoreAllocator(System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeProcessorCore>? nodeProcessorCores);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.NodeCoreAllocator(System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_).nodeProcessorCores'></a>

`nodeProcessorCores` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeProcessorCore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeProcessorCore 'DiGi\.Node\.UI\.Classes\.NodeProcessorCore')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The physical cores of the computer\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.Release(System.Guid)'></a>

## NodeCoreAllocator\.Release\(Guid\) Method

Gives the logical processors of a job back\. An unknown job changes nothing\.

```csharp
public void Release(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.Release(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.TryTake(System.Guid,int,int,DiGi.Node.UI.Classes.NodeCoreGrant)'></a>

## NodeCoreAllocator\.TryTake\(Guid, int, int, NodeCoreGrant\) Method

Takes logical processors for a job\. When fewer are free than asked for, the job gets what is free, but never less than its minimum\.

```csharp
public bool TryTake(System.Guid jobId, int threads, int minThreads, out DiGi.Node.UI.Classes.NodeCoreGrant? nodeCoreGrant);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.TryTake(System.Guid,int,int,DiGi.Node.UI.Classes.NodeCoreGrant).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\. One that already has a grant gets no second one\.

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.TryTake(System.Guid,int,int,DiGi.Node.UI.Classes.NodeCoreGrant).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads the server granted\.

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.TryTake(System.Guid,int,int,DiGi.Node.UI.Classes.NodeCoreGrant).minThreads'></a>

`minThreads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The lowest number of threads the package runs with\.

<a name='DiGi.Node.UI.Classes.NodeCoreAllocator.TryTake(System.Guid,int,int,DiGi.Node.UI.Classes.NodeCoreGrant).nodeCoreGrant'></a>

`nodeCoreGrant` [NodeCoreGrant](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCoreGrant 'DiGi\.Node\.UI\.Classes\.NodeCoreGrant')

The logical processors of the job, or null without success\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the job can start\.

<a name='DiGi.Node.UI.Classes.NodeCoreGrant'></a>

## NodeCoreGrant Class

The logical processors one job runs on\. No other job runs on them\.

```csharp
public class NodeCoreGrant
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeCoreGrant
### Constructors

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.NodeCoreGrant(ushort,ulong)'></a>

## NodeCoreGrant\(ushort, ulong\) Constructor

Initializes a new instance of the [NodeCoreGrant](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCoreGrant 'DiGi\.Node\.UI\.Classes\.NodeCoreGrant') class\.

```csharp
public NodeCoreGrant(ushort group, ulong mask);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.NodeCoreGrant(ushort,ulong).group'></a>

`group` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The processor group\.

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.NodeCoreGrant(ushort,ulong).mask'></a>

`mask` [System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

The logical processors in that group, one bit each\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.Group'></a>

## NodeCoreGrant\.Group Property

Gets the processor group\.

```csharp
public ushort Group { get; }
```

#### Property Value
[System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.Mask'></a>

## NodeCoreGrant\.Mask Property

Gets the logical processors in the group, one bit each\.

```csharp
public ulong Mask { get; }
```

#### Property Value
[System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

<a name='DiGi.Node.UI.Classes.NodeCoreGrant.Threads'></a>

## NodeCoreGrant\.Threads Property

Gets the number of threads the job may use\.

```csharp
public int Threads { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeDataRow'></a>

## NodeDataRow Class

One row of the table "About this machine's data" \(17 §4\.1\)\.

```csharp
public class NodeDataRow
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeDataRow
### Constructors

<a name='DiGi.Node.UI.Classes.NodeDataRow.NodeDataRow(string,string,string,string)'></a>

## NodeDataRow\(string, string, string, string\) Constructor

Initializes a new instance of the [NodeDataRow](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDataRow 'DiGi\.Node\.UI\.Classes\.NodeDataRow') class\.

```csharp
public NodeDataRow(string information, string source, string visibility, string retention);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeDataRow.NodeDataRow(string,string,string,string).information'></a>

`information` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What is kept\.

<a name='DiGi.Node.UI.Classes.NodeDataRow.NodeDataRow(string,string,string,string).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where it is collected from, or a dash\.

<a name='DiGi.Node.UI.Classes.NodeDataRow.NodeDataRow(string,string,string,string).visibility'></a>

`visibility` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Who can see it, or a dash\.

<a name='DiGi.Node.UI.Classes.NodeDataRow.NodeDataRow(string,string,string,string).retention'></a>

`retention` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

How long it is kept, or a dash\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeDataRow.Information'></a>

## NodeDataRow\.Information Property

Gets what is kept\.

```csharp
public string Information { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDataRow.Retention'></a>

## NodeDataRow\.Retention Property

Gets how long it is kept\.

```csharp
public string Retention { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDataRow.Source'></a>

## NodeDataRow\.Source Property

Gets where it is collected from\.

```csharp
public string Source { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDataRow.Visibility'></a>

## NodeDataRow\.Visibility Property

Gets who can see it\.

```csharp
public string Visibility { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics'></a>

## NodeDiagnostics Class

What the diagnostics of the tray say\. It holds no input, result or token; the text made of it is redacted as well\.

```csharp
public class NodeDiagnostics
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeDiagnostics
### Properties

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.ApplicationVersion'></a>

## NodeDiagnostics\.ApplicationVersion Property

Gets the version of the tray, or null\.

```csharp
public string? ApplicationVersion { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.CreatedAt'></a>

## NodeDiagnostics\.CreatedAt Property

Gets the time the diagnostics were collected, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> CreatedAt { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.HasWorkerHost'></a>

## NodeDiagnostics\.HasWorkerHost Property

Gets a value indicating whether this version has a part that runs packages\.

```csharp
public bool HasWorkerHost { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.IsDelivered'></a>

## NodeDiagnostics\.IsDelivered Property

Gets whether the last heartbeat got through, or null before the first one\.

```csharp
public System.Nullable<bool> IsDelivered { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.IsPaused'></a>

## NodeDiagnostics\.IsPaused Property

Gets a value indicating whether the user paused the machine\.

```csharp
public bool IsPaused { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.LogLines'></a>

## NodeDiagnostics\.LogLines Property

Gets the last lines of the log of the tray, or null when the log could not be read\.

```csharp
public System.Collections.Generic.List<string>? LogLines { get; init; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.NodeBusyReason'></a>

## NodeDiagnostics\.NodeBusyReason Property

Gets the reason the machine claims nothing\.

```csharp
public DiGi.Node.Enums.NodeBusyReason NodeBusyReason { get; init; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.NodeJobInfos'></a>

## NodeDiagnostics\.NodeJobInfos Property

Gets the held jobs, of which only the id and the state are written\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeJobInfo>? NodeJobInfos { get; init; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.NodeSessionState'></a>

## NodeDiagnostics\.NodeSessionState Property

Gets the state of the connection\.

```csharp
public DiGi.Node.UI.Enums.NodeSessionState NodeSessionState { get; init; }
```

#### Property Value
[NodeSessionState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeSessionState 'DiGi\.Node\.UI\.Enums\.NodeSessionState')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.OsVersion'></a>

## NodeDiagnostics\.OsVersion Property

Gets the version of Windows, or null\.

```csharp
public string? OsVersion { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.RuntimeApi'></a>

## NodeDiagnostics\.RuntimeApi Property

Gets the version of the runtime contract, or null\.

```csharp
public System.Nullable<int> RuntimeApi { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.SandboxOk'></a>

## NodeDiagnostics\.SandboxOk Property

Gets the result of the sandbox check, or null before one\.

```csharp
public System.Nullable<bool> SandboxOk { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeDiagnostics.WorkerVersion'></a>

## NodeDiagnostics\.WorkerVersion Property

Gets the version of the worker, or null\.

```csharp
public string? WorkerVersion { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeDownloader'></a>

## NodeDownloader Class

Repeats downloads until the server gives what was asked for or refuses it for good, a few at once \(16 §8\.2\)\. Without an answer it waits on: the lease of the job decides then\.

```csharp
internal sealed class NodeDownloader : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeDownloader

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeDownloader.NodeDownloader(System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeDownloader\(Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeDownloader](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDownloader 'DiGi\.Node\.UI\.Classes\.NodeDownloader') class\.

```csharp
public NodeDownloader(System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeDownloader.NodeDownloader(System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two tries, or null for the real wait\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeDownloader.Dispose()'></a>

## NodeDownloader\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken)'></a>

## NodeDownloader\.SendAsync\<T\>\(Func\<CancellationToken,Task\<NodeWebAPIResult\<T\>\>\>, Func\<long\>, bool, CancellationToken\) Method

Sends until the answer is a success or a refusal that stays\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<T>> SendAsync<T>(System.Func<System.Threading.CancellationToken,System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<T>>> func, System.Func<long>? func_Length=null, bool endsOnUnauthorized=false, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).T'></a>

`T`

The answer of the route\.
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).T 'DiGi\.Node\.UI\.Classes\.NodeDownloader\.SendAsync\<T\>\(System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\>\>, System\.Func\<long\>, bool, System\.Threading\.CancellationToken\)\.T')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Sends once\.

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).func_Length'></a>

`func_Length` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Tells how much arrived so far, or null; a try that got further starts the count again\.

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).endsOnUnauthorized'></a>

`endsOnUnauthorized` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether a 401 ends the download at once, because the caller waits for another token\.

<a name='DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeDownloader.SendAsync_T_(System.Func_System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Func_long_,bool,System.Threading.CancellationToken).T 'DiGi\.Node\.UI\.Classes\.NodeDownloader\.SendAsync\<T\>\(System\.Func\<System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\>\>, System\.Func\<long\>, bool, System\.Threading\.CancellationToken\)\.T')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The success, or the refusal the download ended with\.

<a name='DiGi.Node.UI.Classes.NodeEventData'></a>

## NodeEventData Class

The content of events\.json: the events about this machine the tray has read, and how far it has read\. It holds no secret\.

```csharp
public class NodeEventData : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeEventData

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(DiGi.Node.UI.Classes.NodeEventData)'></a>

## NodeEventData\(NodeEventData\) Constructor

Initializes a new instance of the [NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData') class as a copy of another instance\.

```csharp
public NodeEventData(DiGi.Node.UI.Classes.NodeEventData? nodeEventData);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(DiGi.Node.UI.Classes.NodeEventData).nodeEventData'></a>

`nodeEventData` [NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Guid,System.Nullable_long_,long,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_)'></a>

## NodeEventData\(Guid, Nullable\<long\>, long, IEnumerable\<NodeEvent\>\) Constructor

Initializes a new instance of the [NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData') class\.

```csharp
public NodeEventData(System.Guid nodeId, System.Nullable<long> cursor, long historySerial, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeEvent>? nodeEvents);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Guid,System.Nullable_long_,long,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the events are about\.

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Guid,System.Nullable_long_,long,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_).cursor'></a>

`cursor` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial to ask for the events after, or null before the first successful read\.

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Guid,System.Nullable_long_,long,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_).historySerial'></a>

`historySerial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The newest serial at the time of the first read: events up to it are history and are never told again\.

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Guid,System.Nullable_long_,long,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeEvent_).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events\.

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Text.Json.Nodes.JsonObject)'></a>

## NodeEventData\(JsonObject\) Constructor

Initializes a new instance of the [NodeEventData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventData 'DiGi\.Node\.UI\.Classes\.NodeEventData') class from its JSON representation\.

```csharp
public NodeEventData(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEventData(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeEventData.Cursor'></a>

## NodeEventData\.Cursor Property

Gets the serial to ask for the events after, or null before the first successful read\.

```csharp
public System.Nullable<long> Cursor { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeEventData.HistorySerial'></a>

## NodeEventData\.HistorySerial Property

Gets the newest serial at the time of the first read: events up to it are history and are never told again\.

```csharp
public long HistorySerial { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeEvents'></a>

## NodeEventData\.NodeEvents Property

Gets the events\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent>? NodeEvents { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeEventData.NodeId'></a>

## NodeEventData\.NodeId Property

Gets the machine the events are about\.

```csharp
public System.Guid NodeId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeEventFeed'></a>

## NodeEventFeed Class

The events about this machine \(08 §2\): it asks the server for what is new when the heartbeat's `eventSerial` is above what it has read, keeps the events of the last 30 days in events\.json and tells which of the new ones deserve a toast\.

The first read starts 30 days back; what existed then is history and is never told. Events of another machine, from an earlier pairing, are forgotten. Thread-safe: one update runs at a time.

```csharp
public sealed class NodeEventFeed : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeEventFeed

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider)'></a>

## NodeEventFeed\(NodeSession, NodeWebAPIClient, string, Guid, TimeProvider\) Constructor

Initializes a new instance of the [NodeEventFeed](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventFeed 'DiGi\.Node\.UI\.Classes\.NodeEventFeed') class and reads what was stored before\.

```csharp
public NodeEventFeed(DiGi.Node.UI.Classes.NodeSession nodeSession, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string dataDirectory, System.Guid nodeId, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session of the machine\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the tray is paired as\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEventFeed(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Guid,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeEventFeed.Cursor'></a>

## NodeEventFeed\.Cursor Property

Gets the serial the events are read up to, or null before the first successful read\.

```csharp
public System.Nullable<long> Cursor { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeEventFeed.IsRead'></a>

## NodeEventFeed\.IsRead Property

Gets whether the last update reached the end of the events: null before the first one, false when it failed\.

```csharp
public System.Nullable<bool> IsRead { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')
### Methods

<a name='DiGi.Node.UI.Classes.NodeEventFeed.Dispose()'></a>

## NodeEventFeed\.Dispose\(\) Method

Releases the lock of the updates\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeEventFeed.IsBehind(long)'></a>

## NodeEventFeed\.IsBehind\(long\) Method

Says whether the server has events the feed has not read\.

```csharp
public bool IsBehind(long eventSerial);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventFeed.IsBehind(long).eventSerial'></a>

`eventSerial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The `eventSerial` of the heartbeat\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when nothing was read yet or the serial is above the cursor\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.NodeEvents()'></a>

## NodeEventFeed\.NodeEvents\(\) Method

Gets the events of the last 30 days, newest first\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent>? NodeEvents();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The events, empty when there are none, or null when they are unknown: nothing was read yet\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.UpdateAsync(long,bool,System.Threading.CancellationToken)'></a>

## NodeEventFeed\.UpdateAsync\(long, bool, CancellationToken\) Method

Reads what is new, page by page, and stores it\. Nothing is asked when the serial is not above the cursor\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent>> UpdateAsync(long eventSerial, bool quietWhileWorking, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeEventFeed.UpdateAsync(long,bool,System.Threading.CancellationToken).eventSerial'></a>

`eventSerial` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The `eventSerial` of the heartbeat\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.UpdateAsync(long,bool,System.Threading.CancellationToken).quietWhileWorking'></a>

`quietWhileWorking` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether only decisions and security events are toasted\.

<a name='DiGi.Node.UI.Classes.NodeEventFeed.UpdateAsync(long,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The new events to toast, oldest first; never the history of the first read\. A read that failed is told by [IsRead](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeEventFeed.IsRead 'DiGi\.Node\.UI\.Classes\.NodeEventFeed\.IsRead')\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop'></a>

## NodeHeartbeatLoop Class

The heartbeat of a paired machine \(04 §3\): it reports what the machine is doing, long\-polls while there is room for a job and keeps the last answer\. One request is in flight at a time\.

With a [NodeJobManager](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobManager 'DiGi\.Node\.UI\.Classes\.NodeJobManager') it also reports the sandbox check, the runtime and the held jobs, and hands every answer to the manager.

[Signal\(bool\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop.Signal(bool) 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop\.Signal\(bool\)') and the properties are thread-safe. [HeartbeatChanged](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop.HeartbeatChanged 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop\.HeartbeatChanged') is raised on the thread of the loop.

The delay is used for the pause between two requests and for the look at the local activity while a request is held, so a replacement must not end at once for that look ([ActivityWatch](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.ActivityWatch 'DiGi\.Node\.UI\.Constants\.Timing\.ActivityWatch')).

```csharp
public class NodeHeartbeatLoop
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeHeartbeatLoop
### Constructors

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager)'></a>

## NodeHeartbeatLoop\(INodeMachine, NodeSession, NodeWebAPIClient, Func\<NodeSettingOptions\>, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>, NodeJobManager\) Constructor

Initializes a new instance of the [NodeHeartbeatLoop](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeHeartbeatLoop 'DiGi\.Node\.UI\.Classes\.NodeHeartbeatLoop') class\.

```csharp
public NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine nodeMachine, DiGi.Node.UI.Classes.NodeSession nodeSession, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions> func_NodeSettingOptions, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null, DiGi.Node.UI.Classes.NodeJobManager? nodeJobManager=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).nodeMachine'></a>

`nodeMachine` [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')

The computer the heartbeat describes\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session of the machine\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gives the settings in use; it is called on the thread of the loop\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait, or null to wait on the clock\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.NodeHeartbeatLoop(DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_,DiGi.Node.UI.Classes.NodeJobManager).nodeJobManager'></a>

`nodeJobManager` [NodeJobManager](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobManager 'DiGi\.Node\.UI\.Classes\.NodeJobManager')

The jobs of this machine, or null when this version runs none\.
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

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.TellUpdatingAsync(System.TimeSpan,System.Threading.CancellationToken)'></a>

## NodeHeartbeatLoop\.TellUpdatingAsync\(TimeSpan, CancellationToken\) Method

Tells the server that this machine installs an update, so that it shows as busy and is offered nothing\.

```csharp
public System.Threading.Tasks.Task<bool> TellUpdatingAsync(System.TimeSpan timeout, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.TellUpdatingAsync(System.TimeSpan,System.Threading.CancellationToken).timeout'></a>

`timeout` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The longest time to wait for the answer; the update goes on without it\.

<a name='DiGi.Node.UI.Classes.NodeHeartbeatLoop.TellUpdatingAsync(System.TimeSpan,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the wait\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the server answered\.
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

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string)'></a>

## NodeIdentity\(Nullable\<Guid\>, string, NodeKeyKind, string, Nullable\<DateTimeOffset\>, string\) Constructor

Initializes a new instance of the [NodeIdentity](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeIdentity 'DiGi\.Node\.UI\.Classes\.NodeIdentity') class\.

```csharp
public NodeIdentity(System.Nullable<System.Guid> nodeId, string? keyName, DiGi.Node.Enums.NodeKeyKind keyKind, string? pendingKeyName, System.Nullable<System.DateTimeOffset> keyCreatedAt, string? pairingKeyName=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id the server gave this machine, or null until pairing is approved\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).keyName'></a>

`keyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the node key in the Windows key storage, or null when no key exists yet\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).keyKind'></a>

`keyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the node key is kept\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).pendingKeyName'></a>

`pendingKeyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the new key while a key rotation is not yet confirmed, or null when no rotation is running\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).keyCreatedAt'></a>

`keyCreatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the current node key was created, used to rotate it in time, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeIdentity.NodeIdentity(System.Nullable_System.Guid_,string,DiGi.Node.Enums.NodeKeyKind,string,System.Nullable_System.DateTimeOffset_,string).pairingKeyName'></a>

`pairingKeyName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key of a pairing that is not yet approved, while the identity of the earlier pairing is kept, or null\.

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

<a name='DiGi.Node.UI.Classes.NodeIdentity.PairingKeyName'></a>

## NodeIdentity\.PairingKeyName Property

Gets the name of the key of a pairing that is not yet approved, while the identity of the earlier pairing is kept, or null\.

```csharp
public string? PairingKeyName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeIdentity.PendingKeyName'></a>

## NodeIdentity\.PendingKeyName Property

Gets the name of the new key while a key rotation is not yet confirmed, or null when no rotation is running\.

```csharp
public string? PendingKeyName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobChannel'></a>

## NodeJobChannel Class

Sends the requests of the job routes with the session of the machine\. A 401 drops the refused token and sends once more with a new one\.

```csharp
public class NodeJobChannel
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobChannel
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobChannel.NodeJobChannel(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient)'></a>

## NodeJobChannel\(NodeSession, NodeWebAPIClient\) Constructor

Initializes a new instance of the [NodeJobChannel](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel 'DiGi\.Node\.UI\.Classes\.NodeJobChannel') class\.

```csharp
public NodeJobChannel(DiGi.Node.UI.Classes.NodeSession nodeSession, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobChannel.NodeJobChannel(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session of the machine\.

<a name='DiGi.Node.UI.Classes.NodeJobChannel.NodeJobChannel(DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJobChannel.IsJobHeld'></a>

## NodeJobChannel\.IsJobHeld Property

Sets whether this machine holds a job, so that its session retries quickly \([IsJobHeld](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession.IsJobHeld 'DiGi\.Node\.UI\.Classes\.NodeSession\.IsJobHeld')\)\.

```csharp
public bool IsJobHeld { set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobChannel.NodeWebAPIClient'></a>

## NodeJobChannel\.NodeWebAPIClient Property

Gets the client itself, for the requests that carry a token of a job\.

```csharp
public DiGi.Node.UI.Classes.NodeWebAPIClient NodeWebAPIClient { get; }
```

#### Property Value
[NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken)'></a>

## NodeJobChannel\.SendAsync\<T\>\(Func\<NodeWebAPIClient,string,CancellationToken,Task\<NodeWebAPIResult\<T\>\>\>, CancellationToken\) Method

Sends one request\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<T>> SendAsync<T>(System.Func<DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<T>>> func, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken))
    where T : class;
```
#### Type parameters

<a name='DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken).T'></a>

`T`

The answer of the route\.
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken).func'></a>

`func` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken).T 'DiGi\.Node\.UI\.Classes\.NodeJobChannel\.SendAsync\<T\>\(System\.Func\<DiGi\.Node\.UI\.Classes\.NodeWebAPIClient,string,System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\>\>, System\.Threading\.CancellationToken\)\.T')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-4 'System\.Func\`4')

Makes the call with the client and the token\.

<a name='DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[T](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel.SendAsync_T_(System.Func_DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Threading.CancellationToken,System.Threading.Tasks.Task_DiGi.Node.UI.Classes.NodeWebAPIResult_T___,System.Threading.CancellationToken).T 'DiGi\.Node\.UI\.Classes\.NodeJobChannel\.SendAsync\<T\>\(System\.Func\<DiGi\.Node\.UI\.Classes\.NodeWebAPIClient,string,System\.Threading\.CancellationToken,System\.Threading\.Tasks\.Task\<DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>\>\>, System\.Threading\.CancellationToken\)\.T')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer; status 0 when there is no session\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo'></a>

## NodeJobInfo Class

One held job as the window and the tray show it at one moment\.

```csharp
public class NodeJobInfo
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobInfo
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool)'></a>

## NodeJobInfo\(Guid, string, Nullable\<long\>, Nullable\<long\>, string, string, bool, bool, bool, bool\) Constructor

Initializes a new instance of the [NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo') class\.

```csharp
public NodeJobInfo(System.Guid jobId, string name, System.Nullable<long> current, System.Nullable<long> total, string? message, string? maskedEmail, bool isShared, bool canHandBack, bool isOffline, bool isStopping);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the job\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).current'></a>

`current` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items are done, or null when the job does not count them\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items there are, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last message of the job, or null\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).maskedEmail'></a>

`maskedEmail` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The account of the job, masked, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).isShared'></a>

`isShared` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the job belongs to an account other than the owner of this machine\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).canHandBack'></a>

`canHandBack` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the job can be given back to the queue\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).isOffline'></a>

`isOffline` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the last report of the job did not get through\.

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeJobInfo(System.Guid,string,System.Nullable_long_,System.Nullable_long_,string,string,bool,bool,bool,bool).isStopping'></a>

`isStopping` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the job is being stopped\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJobInfo.CanHandBack'></a>

## NodeJobInfo\.CanHandBack Property

Gets whether the job can be given back to the queue: its package may be restarted and it is not being stopped\.

```csharp
public bool CanHandBack { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.Current'></a>

## NodeJobInfo\.Current Property

Gets how many items are done, or null when the job does not count them\.

```csharp
public System.Nullable<long> Current { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.IsIndeterminate'></a>

## NodeJobInfo\.IsIndeterminate Property

Gets a value indicating whether the share of the work done is unknown\.

```csharp
public bool IsIndeterminate { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.IsInterrupted'></a>

## NodeJobInfo\.IsInterrupted Property

Gets a value indicating whether the job is held but has no worker now: it was interrupted and continues later\.

```csharp
public bool IsInterrupted { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.IsOffline'></a>

## NodeJobInfo\.IsOffline Property

Gets a value indicating whether the last report of the job did not get through\.

```csharp
public bool IsOffline { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.IsShared'></a>

## NodeJobInfo\.IsShared Property

Gets a value indicating whether the job belongs to an account other than the owner of this machine\.

```csharp
public bool IsShared { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.IsStopping'></a>

## NodeJobInfo\.IsStopping Property

Gets a value indicating whether the job is being stopped\.

```csharp
public bool IsStopping { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.JobId'></a>

## NodeJobInfo\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.MaskedEmail'></a>

## NodeJobInfo\.MaskedEmail Property

Gets the account of the job, masked, or null when unknown\.

```csharp
public string? MaskedEmail { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.Message'></a>

## NodeJobInfo\.Message Property

Gets the last message of the job, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.Name'></a>

## NodeJobInfo\.Name Property

Gets the name of the job\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.NodeSandboxMode'></a>

## NodeJobInfo\.NodeSandboxMode Property

Gets the sandbox the job runs in, or Undefined before its worker started\.

```csharp
public DiGi.Node.Enums.NodeSandboxMode NodeSandboxMode { get; init; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.OwnerText'></a>

## NodeJobInfo\.OwnerText Property

Gets the account line of a job of another account, or null for a job of the owner\.

```csharp
public string? OwnerText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.Percent'></a>

## NodeJobInfo\.Percent Property

Gets the share of the work done from 0 to 100, or null when unknown\.

```csharp
public System.Nullable<int> Percent { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.PercentValue'></a>

## NodeJobInfo\.PercentValue Property

Gets the share of the work done for a progress bar; 0 when unknown\.

```csharp
public double PercentValue { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.ProgressText'></a>

## NodeJobInfo\.ProgressText Property

Gets the counted progress as text, empty when the job does not count\.

```csharp
public string ProgressText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.StatusText'></a>

## NodeJobInfo\.StatusText Property

Gets what to say under the progress bar, or null\.

```csharp
public string? StatusText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.TimeLeft'></a>

## NodeJobInfo\.TimeLeft Property

Gets how long an offline job goes on before the server can no longer take it back, or null while it is not offline\.

```csharp
public System.Nullable<System.TimeSpan> TimeLeft { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobInfo.Total'></a>

## NodeJobInfo\.Total Property

Gets the total number of items, or null when unknown\.

```csharp
public System.Nullable<long> Total { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobManager'></a>

## NodeJobManager Class

The jobs of this machine: it claims them, supervises several at once, keeps their journal and outbox, takes them back after a restart and interrupts them when the machine asks for it\.

[RunAsync\(CancellationToken\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobManager.RunAsync(System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Classes\.NodeJobManager\.RunAsync\(System\.Threading\.CancellationToken\)') calls [TickAsync\(CancellationToken\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobManager.TickAsync(System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Classes\.NodeJobManager\.TickAsync\(System\.Threading\.CancellationToken\)') about every second. The methods are thread-safe and the events are raised on any thread. The delay is used between two looks, so a replacement must not end at once.

Without a host of workers it claims nothing and runs nothing.

```csharp
public class NodeJobManager : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobManager

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeJobManager\(INodeWorkerHost, INodeRunTurn, INodeMachine, NodeSession, NodeWebAPIClient, string, Func\<NodeSettingOptions\>, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeJobManager](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobManager 'DiGi\.Node\.UI\.Classes\.NodeJobManager') class\.

```csharp
public NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost? nodeWorkerHost, DiGi.Node.UI.Interfaces.INodeRunTurn nodeRunTurn, DiGi.Node.UI.Interfaces.INodeMachine nodeMachine, DiGi.Node.UI.Classes.NodeSession nodeSession, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string dataDirectory, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions> func_NodeSettingOptions, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeWorkerHost'></a>

`nodeWorkerHost` [INodeWorkerHost](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost')

The part that runs packages, or null when this version has none\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeRunTurn'></a>

`nodeRunTurn` [INodeRunTurn](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn')

The turn of the Windows profiles; it is not disposed by the manager\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeMachine'></a>

`nodeMachine` [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')

The computer\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeSession'></a>

`nodeSession` [NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')

The session of the machine\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The calls to the server\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gives the settings in use; it is called on any thread\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.NodeJobManager(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Interfaces.INodeRunTurn,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeSession,DiGi.Node.UI.Classes.NodeWebAPIClient,string,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait, or null to wait on the clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJobManager.HasUnrestartableJob'></a>

## NodeJobManager\.HasUnrestartableJob Property

Gets a value indicating whether a running job cannot be started again, so that ending its worker loses it\.

```csharp
public bool HasUnrestartableJob { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsBenchmarkRequested'></a>

## NodeJobManager\.IsBenchmarkRequested Property

Gets a value indicating whether the user asked for a measurement that did not end yet; it waits for the jobs and for mains power\.

```csharp
public bool IsBenchmarkRequested { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsDraining'></a>

## NodeJobManager\.IsDraining Property

Gets or sets a value indicating whether an update waits for the running jobs \(09 §5\): they run to their end, and nothing is claimed, resumed or measured meanwhile\. An interrupted job goes on after the update\.

```csharp
public bool IsDraining { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsKeepAwakeWanted'></a>

## NodeJobManager\.IsKeepAwakeWanted Property

Gets a value indicating whether idle sleep must be held off: a job runs on mains power and the setting asks for it \(16 §6\.3\)\.

```csharp
public bool IsKeepAwakeWanted { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsMeasuring'></a>

## NodeJobManager\.IsMeasuring Property

Gets a value indicating whether the speed of the computer is measured now \(04 §3\.2\)\.

```csharp
public bool IsMeasuring { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsResultWaiting'></a>

## NodeJobManager\.IsResultWaiting Property

Gets a value indicating whether the end of a job still waits to be delivered\. One with outputs does not count: its upload goes on after a restart\.

```csharp
public bool IsResultWaiting { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsRunning'></a>

## NodeJobManager\.IsRunning Property

Gets a value indicating whether a job runs now\.

```csharp
public bool IsRunning { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsSending'></a>

## NodeJobManager\.IsSending Property

Gets a value indicating whether outputs of finished jobs are on their way to the server\.

```csharp
public bool IsSending { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsSlowed'></a>

## NodeJobManager\.IsSlowed Property

Gets a value indicating whether the running jobs are held to the processor share of a computer in use \(D46\)\.

```csharp
public bool IsSlowed { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.IsWaitingForTurn'></a>

## NodeJobManager\.IsWaitingForTurn Property

Gets a value indicating whether another Windows profile runs jobs, so this one claims nothing \(15 §10\)\.

```csharp
public bool IsWaitingForTurn { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobManager.RuntimeApi'></a>

## NodeJobManager\.RuntimeApi Property

Gets the version of the runtime contract of the host, or null\.

```csharp
public System.Nullable<int> RuntimeApi { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobManager.SandboxOk'></a>

## NodeJobManager\.SandboxOk Property

Gets the result of the sandbox self\-check, or null without a host or before a check\.

```csharp
public System.Nullable<bool> SandboxOk { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJobManager.WorkerVersion'></a>

## NodeJobManager\.WorkerVersion Property

Gets the version of the worker, or null\.

```csharp
public string? WorkerVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobManager.Accept(DiGi.Node.Classes.NodeHeartbeatResult,DiGi.Node.Classes.NodeBudget)'></a>

## NodeJobManager\.Accept\(NodeHeartbeatResult, NodeBudget\) Method

Takes what a heartbeat answered: whether a job waits and which held jobs are canceled\.

```csharp
public void Accept(DiGi.Node.Classes.NodeHeartbeatResult? nodeHeartbeatResult, DiGi.Node.Classes.NodeBudget? nodeBudget);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.Accept(DiGi.Node.Classes.NodeHeartbeatResult,DiGi.Node.Classes.NodeBudget).nodeHeartbeatResult'></a>

`nodeHeartbeatResult` [DiGi\.Node\.Classes\.NodeHeartbeatResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheartbeatresult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')

The answer of the server, or null\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Accept(DiGi.Node.Classes.NodeHeartbeatResult,DiGi.Node.Classes.NodeBudget).nodeBudget'></a>

`nodeBudget` [DiGi\.Node\.Classes\.NodeBudget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodebudget 'DiGi\.Node\.Classes\.NodeBudget')

The budget the heartbeat was sent with, or null\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Activity(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason)'></a>

## NodeJobManager\.Activity\(NodeState, NodeBusyReason\) Method

Adds what the jobs know to the activity of the machine: an idle machine that waits for its turn or has no room is busy\.

```csharp
public (DiGi.Node.Enums.NodeState NodeState,DiGi.Node.Enums.NodeBusyReason NodeBusyReason) Activity(DiGi.Node.Enums.NodeState nodeState, DiGi.Node.Enums.NodeBusyReason nodeBusyReason);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.Activity(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason).nodeState'></a>

`nodeState` [DiGi\.Node\.Enums\.NodeState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestate 'DiGi\.Node\.Enums\.NodeState')

The state from the settings and the computer\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Activity(DiGi.Node.Enums.NodeState,DiGi.Node.Enums.NodeBusyReason).nodeBusyReason'></a>

`nodeBusyReason` [DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')

The reason from the settings and the computer\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeState](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodestate 'DiGi\.Node\.Enums\.NodeState')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeBusyReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodebusyreason 'DiGi\.Node\.Enums\.NodeBusyReason')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
The state and the reason to report\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Cancel(System.Guid)'></a>

## NodeJobManager\.Cancel\(Guid\) Method

Cancels a held job at the machine \(04 §5\): the server reads [DiGi\.Node\.Enums\.NodeJobReason\.AtMachine](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason.atmachine 'DiGi\.Node\.Enums\.NodeJobReason\.AtMachine')\.

```csharp
public bool Cancel(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.Cancel(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the job is held\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.CancelAllAsync(System.Threading.CancellationToken)'></a>

## NodeJobManager\.CancelAllAsync\(CancellationToken\) Method

Cancels every held job at the machine, waits for the workers to stop and posts the ends once\. Nothing is claimed afterwards: it is what happens before an exit\.

```csharp
public System.Threading.Tasks.Task CancelAllAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.CancelAllAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the wait; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the jobs ended, or the time to wait ran out\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Dispose()'></a>

## NodeJobManager\.Dispose\(\) Method

Releases the lock and ends what still runs\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeJobManager.Drop()'></a>

## NodeJobManager\.Drop\(\) Method

Ends every job without a report, because this machine was removed from the account \(04 §5\)\. The outbox stays\.

```csharp
public void Drop();
```

<a name='DiGi.Node.UI.Classes.NodeJobManager.HandBack(System.Guid)'></a>

## NodeJobManager\.HandBack\(Guid\) Method

Gives a running job back to the queue at the machine \(D54\)\. The window offers it only for a job that may be restarted\.

```csharp
public bool HandBack(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.HandBack(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when the job runs\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.HeldJobs()'></a>

## NodeJobManager\.HeldJobs\(\) Method

Gets the jobs the heartbeat reports as held: every job of the journal\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeHeldJob> HeldJobs();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeHeldJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheldjob 'DiGi\.Node\.Classes\.NodeHeldJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The jobs and their claims\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Jobs()'></a>

## NodeJobManager\.Jobs\(\) Method

Gets the held jobs as the window shows them: the running ones in the order they started, then the interrupted ones\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeJobInfo> Jobs();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The descriptions\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.RequestBenchmark()'></a>

## NodeJobManager\.RequestBenchmark\(\) Method

Asks for a measurement of the speed, for the button Measure again\. It does not wait for other programs to be quiet, but for jobs and mains power as always\.

```csharp
public void RequestBenchmark();
```

<a name='DiGi.Node.UI.Classes.NodeJobManager.RunAsync(System.Threading.CancellationToken)'></a>

## NodeJobManager\.RunAsync\(CancellationToken\) Method

Runs until cancelled\. A failure of one look is logged and the next look follows\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the loop and the workers\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends only with the cancellation\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.ShutdownAsync(DiGi.Node.Enums.NodeJobReason,System.Threading.CancellationToken)'></a>

## NodeJobManager\.ShutdownAsync\(NodeJobReason, CancellationToken\) Method

Gives every running job up before the process or the Windows session ends \(16 §6\.3\): `abandon` with at most 2 seconds, then the worker is killed\. The journal keeps the jobs for the next start; nothing is claimed afterwards\.

```csharp
public System.Threading.Tasks.Task ShutdownAsync(DiGi.Node.Enums.NodeJobReason nodeJobReason, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.ShutdownAsync(DiGi.Node.Enums.NodeJobReason,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the jobs are given up, such as [DiGi\.Node\.Enums\.NodeJobReason\.Shutdown](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason.shutdown 'DiGi\.Node\.Enums\.NodeJobReason\.Shutdown')\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.ShutdownAsync(DiGi.Node.Enums.NodeJobReason,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the workers are killed\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.SuspendAsync(System.Threading.CancellationToken)'></a>

## NodeJobManager\.SuspendAsync\(CancellationToken\) Method

Gives every running job up before sleep \(16 §6\.3\): `abandon` with a live worker, waited for at most 2 seconds\.

```csharp
public System.Threading.Tasks.Task SuspendAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.SuspendAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the answers arrived or the time ran out\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.TickAsync(System.Threading.CancellationToken)'></a>

## NodeJobManager\.TickAsync\(CancellationToken\) Method

Takes one look: the outbox first, then the conditions of the machine, the turn, the interrupted jobs and the claim\.

```csharp
public System.Threading.Tasks.Task TickAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.TickAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the look\.

<a name='DiGi.Node.UI.Classes.NodeJobManager.Wake()'></a>

## NodeJobManager\.Wake\(\) Method

Says that the computer woke up, the connection is back or a setting changed: interrupted jobs are resumed at once\.

```csharp
public void Wake();
```

<a name='DiGi.Node.UI.Classes.NodeJobManager.WithBenchmark(DiGi.Node.Classes.NodeSpecification)'></a>

## NodeJobManager\.WithBenchmark\(NodeSpecification\) Method

Takes the computer as Windows describes it and adds its score\. The benchmark follows a change of what is given here\.

```csharp
public DiGi.Node.Classes.NodeSpecification? WithBenchmark(DiGi.Node.Classes.NodeSpecification? nodeSpecification);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobManager.WithBenchmark(DiGi.Node.Classes.NodeSpecification).nodeSpecification'></a>

`nodeSpecification` [DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')

The computer, or null when it is unknown\.

#### Returns
[DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')  
The computer with its score, or null\.
### Events

<a name='DiGi.Node.UI.Classes.NodeJobManager.ActivityChanged'></a>

## NodeJobManager\.ActivityChanged Event

Occurs when what the heartbeat says about this machine changed: the held jobs, or why it claims nothing\.

```csharp
public event EventHandler? ActivityChanged;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodeJobManager.Changed'></a>

## NodeJobManager\.Changed Event

Occurs when what the window and the tray show changed\.

```csharp
public event EventHandler? Changed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodeJobManager.Resumed'></a>

## NodeJobManager\.Resumed Event

Occurs when a job was taken up again, with the text that says so\.

```csharp
public event EventHandler<string>? Resumed;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Classes.NodeJobObject'></a>

## NodeJobObject Class

A Windows Job Object\. Every process in it ends when this object is disposed or the tray ends, however that happens\.

```csharp
internal sealed class NodeJobObject : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobObject

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobObject.NodeJobObject(DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle)'></a>

## NodeJobObject\(SafeNativeHandle, SafeNativeHandle\) Constructor

Initializes a new instance of the [NodeJobObject](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobObject 'DiGi\.Node\.UI\.Classes\.NodeJobObject') class\.

```csharp
public NodeJobObject(DiGi.Node.UI.Classes.SafeNativeHandle safeNativeHandle, DiGi.Node.UI.Classes.SafeNativeHandle? safeNativeHandle_Port);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobObject.NodeJobObject(DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle).safeNativeHandle'></a>

`safeNativeHandle` [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

The job\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.NodeJobObject(DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle).safeNativeHandle_Port'></a>

`safeNativeHandle_Port` [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

The completion port the job reports to, or null\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJobObject.ActiveProcesses'></a>

## NodeJobObject\.ActiveProcesses Property

Gets the number of processes that run in the job now\. When Windows does not say, it counts as many: nobody may take the job for ended then\.

```csharp
public int ActiveProcesses { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeJobObject.CpuSeconds'></a>

## NodeJobObject\.CpuSeconds Property

Gets the processor time of all processes of the job so far, in seconds\.

```csharp
public double CpuSeconds { get; }
```

#### Property Value
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

<a name='DiGi.Node.UI.Classes.NodeJobObject.PeakMemoryMiB'></a>

## NodeJobObject\.PeakMemoryMiB Property

Gets the highest memory of the whole job so far in MiB\.

```csharp
public int PeakMemoryMiB { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobObject.Dispose()'></a>

## NodeJobObject\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeJobObject.IsMemoryLimitHit()'></a>

## NodeJobObject\.IsMemoryLimitHit\(\) Method

Gets whether Windows reported so far that the job reached its memory limit\. It takes the waiting messages, so it is asked regularly by one caller\.

```csharp
public bool IsMemoryLimitHit();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True once the limit was reached\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.Terminate()'></a>

## NodeJobObject\.Terminate\(\) Method

Ends every process of the job\.

```csharp
public void Terminate();
```

<a name='DiGi.Node.UI.Classes.NodeJobObject.TryAssign(DiGi.Node.UI.Classes.SafeNativeHandle)'></a>

## NodeJobObject\.TryAssign\(SafeNativeHandle\) Method

Puts a process into the job\.

```csharp
public bool TryAssign(DiGi.Node.UI.Classes.SafeNativeHandle safeNativeHandle_Process);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobObject.TryAssign(DiGi.Node.UI.Classes.SafeNativeHandle).safeNativeHandle_Process'></a>

`safeNativeHandle_Process` [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

The process\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True on success\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetCpuPercent(int)'></a>

## NodeJobObject\.TrySetCpuPercent\(int\) Method

Sets the hard limit of the processor share\. It counts at once, also for running processes\.

```csharp
public bool TrySetCpuPercent(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetCpuPercent(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The share of the whole machine, 1 to 100\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True on success\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetLimits(System.Nullable_long_,System.Nullable_int_,System.Nullable_uint_)'></a>

## NodeJobObject\.TrySetLimits\(Nullable\<long\>, Nullable\<int\>, Nullable\<uint\>\) Method

Sets the limits that Windows keeps in one structure; each call replaces all of them\.

```csharp
public bool TrySetLimits(System.Nullable<long> memoryMiB, System.Nullable<int> processes, System.Nullable<uint> priorityClass);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetLimits(System.Nullable_long_,System.Nullable_int_,System.Nullable_uint_).memoryMiB'></a>

`memoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The memory of the whole job in MiB, or null for no limit\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetLimits(System.Nullable_long_,System.Nullable_int_,System.Nullable_uint_).processes'></a>

`processes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The highest number of processes at once, or null for no limit\.

<a name='DiGi.Node.UI.Classes.NodeJobObject.TrySetLimits(System.Nullable_long_,System.Nullable_int_,System.Nullable_uint_).priorityClass'></a>

`priorityClass` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The priority class of every process, or null for no limit\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True on success\.

<a name='DiGi.Node.UI.Classes.NodeJobStore'></a>

## NodeJobStore Class

What the data folder keeps of the held jobs \(16 §6\.1\): journal\.json, the claim of each job and its job folder\. Every file is written atomically\. Thread\-safe; one instance per data folder\.

The claim is kept without its job token and outside the job folder, which the job can write: a restarted tray starts the worker again from it.

```csharp
public class NodeJobStore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobStore
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobStore.NodeJobStore(string)'></a>

## NodeJobStore\(string\) Constructor

Initializes a new instance of the [NodeJobStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobStore 'DiGi\.Node\.UI\.Classes\.NodeJobStore') class\.

```csharp
public NodeJobStore(string dataDirectory);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.NodeJobStore(string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobStore.Claim(System.Guid)'></a>

## NodeJobStore\.Claim\(Guid\) Method

Gets the claim of a held job, without its job token\.

```csharp
public DiGi.Node.Classes.NodeJobClaimResult? Claim(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.Claim(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')  
The claim, or null when it cannot be read\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Clean()'></a>

## NodeJobStore\.Clean\(\) Method

Deletes what an interrupted write or an earlier job left behind \(16 §6\.2\): `*.tmp` and `*.partial` files, and the job folders and claims the journal does not name\. A damaged journal names nothing reliably, so then no job folder is deleted\.

Directly in the data folder only the temporary file of the journal goes: the identity and the settings are written beside this call, and a write replaces its own leftover.

```csharp
public void Clean();
```

<a name='DiGi.Node.UI.Classes.NodeJobStore.DeleteReleased(System.Guid)'></a>

## NodeJobStore\.DeleteReleased\(Guid\) Method

Deletes the folder of a job that is not held anymore, for whatever kept a file in it open when the job was released\. The folder of a held job stays\.

```csharp
public void DeleteReleased(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.DeleteReleased(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Entries()'></a>

## NodeJobStore\.Entries\(\) Method

Gets the held jobs of the journal\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeJournalEntry> Entries();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The entries\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Entry(System.Guid)'></a>

## NodeJobStore\.Entry\(Guid\) Method

Gets the journal entry of a job\.

```csharp
public DiGi.Node.UI.Classes.NodeJournalEntry? Entry(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.Entry(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry')  
The entry, or null when the job is not held\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.JobDirectory(System.Guid)'></a>

## NodeJobStore\.JobDirectory\(Guid\) Method

Gets the folder of a job\.

```csharp
public string JobDirectory(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.JobDirectory(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path of the folder\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Release(System.Guid,System.Nullable_System.Guid_)'></a>

## NodeJobStore\.Release\(Guid, Nullable\<Guid\>\) Method

Forgets a job: its journal entry, its claim and its job folder\.

```csharp
public void Release(System.Guid jobId, System.Nullable<System.Guid> claimId=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.Release(System.Guid,System.Nullable_System.Guid_).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Release(System.Guid,System.Nullable_System.Guid_).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim that ended, so that a newer claim of the same job stays; null forgets the job whatever its claim\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Write(DiGi.Node.UI.Classes.NodeJournalEntry,DiGi.Node.Classes.NodeJobClaimResult)'></a>

## NodeJobStore\.Write\(NodeJournalEntry, NodeJobClaimResult\) Method

Writes the claim of a job and then its journal entry, and creates the job folder: at a claim and at every resume\.

```csharp
public bool Write(DiGi.Node.UI.Classes.NodeJournalEntry nodeJournalEntry, DiGi.Node.Classes.NodeJobClaimResult? nodeJobClaimResult=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobStore.Write(DiGi.Node.UI.Classes.NodeJournalEntry,DiGi.Node.Classes.NodeJobClaimResult).nodeJournalEntry'></a>

`nodeJournalEntry` [NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry')

The entry of the job\.

<a name='DiGi.Node.UI.Classes.NodeJobStore.Write(DiGi.Node.UI.Classes.NodeJournalEntry,DiGi.Node.Classes.NodeJobClaimResult).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claim to keep, or null to keep the one on disk\. Its job token is not written\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when both were written\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor'></a>

## NodeJobSupervisor Class

Runs one held job from its claim to its end \(04 §4\): it prepares the package, says the worker starts, starts it, reports its progress, renews its lease, stops it when asked and writes how it ended to the outbox\.

Lease and resume-limit arithmetic is done on the monotonic clock only (16 §7): the worker is kept while the server cannot be reached, until the server can no longer take the job back.

The methods are thread-safe. One request of the job is in flight at a time, apart from an `abandon`, which never waits behind another one.

```csharp
public class NodeJobSupervisor : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobSupervisor

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeJobSupervisor\(INodeWorkerHost, NodeJobChannel, INodeMachine, NodeJobStore, NodeOutboxStore, NodeJobClaimResult, long, bool, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeJobSupervisor](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobSupervisor 'DiGi\.Node\.UI\.Classes\.NodeJobSupervisor') class\.

```csharp
public NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost nodeWorkerHost, DiGi.Node.UI.Classes.NodeJobChannel nodeJobChannel, DiGi.Node.UI.Interfaces.INodeMachine nodeMachine, DiGi.Node.UI.Classes.NodeJobStore nodeJobStore, DiGi.Node.UI.Classes.NodeOutboxStore nodeOutboxStore, DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, long leaseTimestamp, bool isResumed, System.TimeProvider timeProvider, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task> delayAsync);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeWorkerHost'></a>

`nodeWorkerHost` [INodeWorkerHost](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost')

The part that runs packages\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobChannel'></a>

`nodeJobChannel` [NodeJobChannel](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel 'DiGi\.Node\.UI\.Classes\.NodeJobChannel')

The requests to the server\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeMachine'></a>

`nodeMachine` [INodeMachine](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine 'DiGi\.Node\.UI\.Interfaces\.INodeMachine')

The computer, for the live load of the reports\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobStore'></a>

`nodeJobStore` [NodeJobStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobStore 'DiGi\.Node\.UI\.Classes\.NodeJobStore')

The journal of the held jobs\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeOutboxStore'></a>

`nodeOutboxStore` [NodeOutboxStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxStore 'DiGi\.Node\.UI\.Classes\.NodeOutboxStore')

The waiting final transitions\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).leaseTimestamp'></a>

`leaseTimestamp` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The timestamp of the clock at which the claim or the resume was sent\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).isResumed'></a>

`isResumed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the worker continues a job that was interrupted, which is said at its first report\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobSupervisor(DiGi.Node.UI.Interfaces.INodeWorkerHost,DiGi.Node.UI.Classes.NodeJobChannel,DiGi.Node.UI.Interfaces.INodeMachine,DiGi.Node.UI.Classes.NodeJobStore,DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.Classes.NodeJobClaimResult,long,bool,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two looks\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.AllowOnBattery'></a>

## NodeJobSupervisor\.AllowOnBattery Property

Gets whether the package lets the job run on battery\. A job whose worker did not start yet says true\.

```csharp
public bool AllowOnBattery { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.ClaimId'></a>

## NodeJobSupervisor\.ClaimId Property

Gets the claim that holds the job now\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.IsCollecting'></a>

## NodeJobSupervisor\.IsCollecting Property

Gets whether the job has given its result and only its outputs are still taken\.

```csharp
public bool IsCollecting { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.JobId'></a>

## NodeJobSupervisor\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.NodeJobClaimResult'></a>

## NodeJobSupervisor\.NodeJobClaimResult Property

Gets the claimed job\.

```csharp
public DiGi.Node.Classes.NodeJobClaimResult NodeJobClaimResult { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.UsesGpu'></a>

## NodeJobSupervisor\.UsesGpu Property

Gets a value indicating whether the running worker uses the graphics processor\.

```csharp
public bool UsesGpu { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Cancel(DiGi.Node.Enums.NodeJobReason)'></a>

## NodeJobSupervisor\.Cancel\(NodeJobReason\) Method

Stops the job because it was canceled: the worker gets 10 seconds to stop by itself, then it is killed; an operator's stop kills at once\.

```csharp
public void Cancel(DiGi.Node.Enums.NodeJobReason nodeJobReason);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Cancel(DiGi.Node.Enums.NodeJobReason).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job is canceled\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Dispose()'></a>

## NodeJobSupervisor\.Dispose\(\) Method

Releases what the supervisor holds, after [RunAsync\(CancellationToken\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobSupervisor.RunAsync(System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Classes\.NodeJobSupervisor\.RunAsync\(System\.Threading\.CancellationToken\)') ended\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Drop()'></a>

## NodeJobSupervisor\.Drop\(\) Method

Ends the job without a report, because this machine was removed: the worker is killed and the job forgotten\.

```csharp
public void Drop();
```

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.HandBack()'></a>

## NodeJobSupervisor\.HandBack\(\) Method

Gives the job back to the queue at the machine: the worker is stopped, its newest checkpoint is reported and the job is abandoned with [DiGi\.Node\.Enums\.NodeJobReason\.HandedBack](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason.handedback 'DiGi\.Node\.Enums\.NodeJobReason\.HandedBack')\.

```csharp
public void HandBack();
```

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Info()'></a>

## NodeJobSupervisor\.Info\(\) Method

Gets the job as the window and the tray show it now\.

```csharp
public DiGi.Node.UI.Classes.NodeJobInfo Info();
```

#### Returns
[NodeJobInfo](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobInfo 'DiGi\.Node\.UI\.Classes\.NodeJobInfo')  
The description\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.InterruptAsync(DiGi.Node.Enums.NodeJobReason,bool,System.Threading.CancellationToken)'></a>

## NodeJobSupervisor\.InterruptAsync\(NodeJobReason, bool, CancellationToken\) Method

Gives the job up for now with `abandon`, which is waited for at most 2 seconds\. Without a live worker the worker is killed, the job stays in the journal and this supervisor ends; with one it stays frozen until [Wake\(\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobSupervisor.Wake() 'DiGi\.Node\.UI\.Classes\.NodeJobSupervisor\.Wake\(\)') or the next renewal\.

```csharp
public System.Threading.Tasks.Task InterruptAsync(DiGi.Node.Enums.NodeJobReason nodeJobReason, bool workerAlive, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.InterruptAsync(DiGi.Node.Enums.NodeJobReason,bool,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job is given up\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.InterruptAsync(DiGi.Node.Enums.NodeJobReason,bool,System.Threading.CancellationToken).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the worker is kept, as before sleep\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.InterruptAsync(DiGi.Node.Enums.NodeJobReason,bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends when the worker is killed or the answer arrived\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.RunAsync(System.Threading.CancellationToken)'></a>

## NodeJobSupervisor\.RunAsync\(CancellationToken\) Method

Runs the job until it ends, is given up or the token is cancelled\. The worker is disposed at the end\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the job with the tray\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the job\.

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Wake()'></a>

## NodeJobSupervisor\.Wake\(\) Method

Says that the computer woke up or the connection is back: an interrupted job is resumed at once\.

```csharp
public void Wake();
```
### Events

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Changed'></a>

## NodeJobSupervisor\.Changed Event

Occurs when what the window shows about the job changed\. It is raised on any thread\.

```csharp
public event EventHandler? Changed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodeJobSupervisor.Resumed'></a>

## NodeJobSupervisor\.Resumed Event

Occurs when the job was taken up again after a restart, a sleep or a lost connection, with the text that says so\. It is raised on any thread\.

```csharp
public event EventHandler<string>? Resumed;
```

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Classes.NodeJobToken'></a>

## NodeJobToken Class

The newest token of one job\. Every renewal of the lease replaces the token on the server, so a download that is refused with an older one waits here for the next\. Thread\-safe\.

```csharp
public class NodeJobToken
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobToken
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJobToken.NodeJobToken(string)'></a>

## NodeJobToken\(string\) Constructor

Initializes a new instance of the [NodeJobToken](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobToken 'DiGi\.Node\.UI\.Classes\.NodeJobToken') class\.

```csharp
public NodeJobToken(string? token);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobToken.NodeJobToken(string).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the claim, or null when there is none yet\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeJobToken.Get(string)'></a>

## NodeJobToken\.Get\(string\) Method

Gets the newest token without waiting\.

```csharp
public string? Get(string? token_Refused);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobToken.Get(string).token_Refused'></a>

`token_Refused` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token the server did not take, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The token, or null when there is none or only the refused one\.

<a name='DiGi.Node.UI.Classes.NodeJobToken.GetAsync(string,System.Threading.CancellationToken)'></a>

## NodeJobToken\.GetAsync\(string, CancellationToken\) Method

Gets the newest token that is not the refused one, and waits for it when there is none\. Whether it still comes is decided by the lease of the job, which ends the wait with the cancellation\.

```csharp
public System.Threading.Tasks.Task<string> GetAsync(string? token_Refused, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobToken.GetAsync(string,System.Threading.CancellationToken).token_Refused'></a>

`token_Refused` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token the server did not take, or null\.

<a name='DiGi.Node.UI.Classes.NodeJobToken.GetAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the wait\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The token\.

<a name='DiGi.Node.UI.Classes.NodeJobToken.Set(string)'></a>

## NodeJobToken\.Set\(string\) Method

Keeps the token of a renewal or a resume\. An answer without one changes nothing\.

```csharp
public void Set(string? token);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJobToken.Set(string).token'></a>

`token` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new token, or null\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry'></a>

## NodeJournalEntry Class

The record of one job this computer holds, as kept in journal\.json\.

```csharp
public class NodeJournalEntry : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeJournalEntry

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(DiGi.Node.UI.Classes.NodeJournalEntry)'></a>

## NodeJournalEntry\(NodeJournalEntry\) Constructor

Initializes a new instance of the [NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry') class as a copy of another instance\.

```csharp
public NodeJournalEntry(DiGi.Node.UI.Classes.NodeJournalEntry? nodeJournalEntry);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(DiGi.Node.UI.Classes.NodeJournalEntry).nodeJournalEntry'></a>

`nodeJournalEntry` [NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int)'></a>

## NodeJournalEntry\(Guid, Guid, string, string, Nullable\<DateTimeOffset\>, int, int\) Constructor

Initializes a new instance of the [NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry') class\.

```csharp
public NodeJournalEntry(System.Guid jobId, System.Guid claimId, string? packageSha256, string? jobDirectory, System.Nullable<System.DateTimeOffset> renewedAt, int leaseSeconds, int resumeLimitSeconds);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job this computer holds\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim that holds the job\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).packageSha256'></a>

`packageSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the package of the job, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory of the job on this computer, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).renewedAt'></a>

`renewedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the lease was last renewed, or null when unknown\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).leaseSeconds'></a>

`leaseSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The length of the lease in seconds\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Guid,System.Guid,string,string,System.Nullable_System.DateTimeOffset_,int,int).resumeLimitSeconds'></a>

`resumeLimitSeconds` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The time in seconds after which the job is no longer resumed\.

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Text.Json.Nodes.JsonObject)'></a>

## NodeJournalEntry\(JsonObject\) Constructor

Initializes a new instance of the [NodeJournalEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJournalEntry 'DiGi\.Node\.UI\.Classes\.NodeJournalEntry') class from its JSON representation\.

```csharp
public NodeJournalEntry(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.NodeJournalEntry(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.ClaimId'></a>

## NodeJournalEntry\.ClaimId Property

Gets the id of the claim that holds the job\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.JobDirectory'></a>

## NodeJournalEntry\.JobDirectory Property

Gets the directory of the job on this computer, or null when unknown\.

```csharp
public string? JobDirectory { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.JobId'></a>

## NodeJournalEntry\.JobId Property

Gets the id of the job this computer holds\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.LeaseSeconds'></a>

## NodeJournalEntry\.LeaseSeconds Property

Gets the length of the lease in seconds\.

```csharp
public int LeaseSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.PackageSha256'></a>

## NodeJournalEntry\.PackageSha256 Property

Gets the SHA\-256 hash of the package of the job, or null when unknown\.

```csharp
public string? PackageSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.RenewedAt'></a>

## NodeJournalEntry\.RenewedAt Property

Gets when the lease was last renewed, or null when unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> RenewedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeJournalEntry.ResumeLimitSeconds'></a>

## NodeJournalEntry\.ResumeLimitSeconds Property

Gets the time in seconds after which the job is no longer resumed\.

```csharp
public int ResumeLimitSeconds { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater'></a>

## NodeKeyListUpdater Class

Keeps the newest list of server keys \(07 §5\): fetched at the start and when the server names a higher serial, checked against the release keys, and stored outside the program folder\.

A list with a lower serial than the stored one is refused, whatever the server says, so that a revoked key does not come back.

```csharp
public sealed class NodeKeyListUpdater : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeKeyListUpdater

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeKeyListUpdater\(HttpClient, IEnumerable\<PackageKey\>, string, TimeProvider, Nullable\<TimeSpan\>, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeKeyListUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeKeyListUpdater 'DiGi\.Node\.UI\.Classes\.NodeKeyListUpdater') class\.

```csharp
public NodeKeyListUpdater(System.Net.Http.HttpClient httpClient, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey> packageKeys, string path, System.TimeProvider? timeProvider=null, System.Nullable<System.TimeSpan> stall=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of the release files, whose base address is the folder with them\. It must not follow redirects and is disposed with this object\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys compiled into the application\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file the list is kept in\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the one of the system\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).stall'></a>

`stall` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long an answer may take, or null for the usual time\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.NodeKeyListUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,string,System.TimeProvider,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait, or null for the real wait\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.PackageKeyList'></a>

## NodeKeyListUpdater\.PackageKeyList Property

Gets the list to check user packages with, or null when there is none or its time is over\. It is looked at anew for every use, because a list expires while the tray runs\.

```csharp
public DiGi.Node.Classes.PackageKeyList? PackageKeyList { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageKeyList](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekeylist 'DiGi\.Node\.Classes\.PackageKeyList')

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.Serial'></a>

## NodeKeyListUpdater\.Serial Property

Gets the serial of the stored list, or 0 without one\. An expired list keeps its serial: no older one is taken after it\.

```csharp
public int Serial { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.CheckAsync(System.Threading.CancellationToken)'></a>

## NodeKeyListUpdater\.CheckAsync\(CancellationToken\) Method

Reads the stored list at its first call, then fetches the one of the server once\.

```csharp
public System.Threading.Tasks.Task<bool> CheckAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.CheckAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when there is nothing more to do now; false when it should be tried again soon\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.Dispose()'></a>

## NodeKeyListUpdater\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.Request(int)'></a>

## NodeKeyListUpdater\.Request\(int\) Method

Fetches the list soon, because the heartbeat names a higher serial\. Each serial is asked for once; the pause after a failure stays as it is\.

```csharp
public void Request(int serial);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.Request(int).serial'></a>

`serial` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The serial\. One that is not higher than the stored one is ignored\.

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.RunAsync(System.Threading.CancellationToken)'></a>

## NodeKeyListUpdater\.RunAsync\(CancellationToken\) Method

Keeps the list until it is cancelled: it is fetched now and when [Request\(int\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeKeyListUpdater.Request(int) 'DiGi\.Node\.UI\.Classes\.NodeKeyListUpdater\.Request\(int\)') asks for it\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeKeyListUpdater.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends it\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the cancellation, or at once in a version without a release key\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry'></a>

## NodeOutboxEntry Class

The final transition of one job that the server has not confirmed yet; it waits in the outbox of the node\.

```csharp
public class NodeOutboxEntry : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeOutboxEntry

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(DiGi.Node.UI.Classes.NodeOutboxEntry)'></a>

## NodeOutboxEntry\(NodeOutboxEntry\) Constructor

Initializes a new instance of the [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry') class as a copy of another instance\.

```csharp
public NodeOutboxEntry(DiGi.Node.UI.Classes.NodeOutboxEntry? nodeOutboxEntry);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(DiGi.Node.UI.Classes.NodeOutboxEntry).nodeOutboxEntry'></a>

`nodeOutboxEntry` [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_)'></a>

## NodeOutboxEntry\(Guid, Guid, NodeOutboxKind, NodeJobReason, string, string, string, NodeJobMeasures, DateTimeOffset, IEnumerable\<NodeOutboxOutput\>\) Constructor

Initializes a new instance of the [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry') class\.

```csharp
public NodeOutboxEntry(System.Guid jobId, System.Guid claimId, DiGi.Node.UI.Enums.NodeOutboxKind kind, DiGi.Node.Enums.NodeJobReason reason, string? resultJson, string? errorType, string? message, DiGi.Node.Classes.NodeJobMeasures? measures, System.DateTimeOffset createdAt, System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeOutboxOutput>? nodeOutboxOutputs=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the job this transition belongs to\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the claim that owns this transition\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).kind'></a>

`kind` [NodeOutboxKind](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutboxKind 'DiGi\.Node\.UI\.Enums\.NodeOutboxKind')

What kind of outbox entry this is\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).reason'></a>

`reason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job reached this transition\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The result of the job as JSON, or null when the job carries no result\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error that stopped the job, or null when no error occurred\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message that describes the transition, or null when nothing is reported\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).measures'></a>

`measures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

The measures of the job, or null when the job carries no measures\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).createdAt'></a>

`createdAt` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When this entry was written to the outbox\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Guid,System.Guid,DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.DateTimeOffset,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).nodeOutboxOutputs'></a>

`nodeOutboxOutputs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs of a finished step in the order of their files, or null when there are none\.

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOutboxEntry\(JsonObject\) Constructor

Initializes a new instance of the [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry') class from its JSON representation\.

```csharp
public NodeOutboxEntry(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.NodeOutboxEntry(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.ClaimId'></a>

## NodeOutboxEntry\.ClaimId Property

Gets the id of the claim that owns this transition\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.CreatedAt'></a>

## NodeOutboxEntry\.CreatedAt Property

Gets when this entry was written to the outbox\.

```csharp
public System.DateTimeOffset CreatedAt { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.ErrorType'></a>

## NodeOutboxEntry\.ErrorType Property

Gets the type of the error that stopped the job, or null when no error occurred\.

```csharp
public string? ErrorType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.JobId'></a>

## NodeOutboxEntry\.JobId Property

Gets the id of the job this transition belongs to\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.Kind'></a>

## NodeOutboxEntry\.Kind Property

Gets what kind of outbox entry this is\.

```csharp
public DiGi.Node.UI.Enums.NodeOutboxKind Kind { get; }
```

#### Property Value
[NodeOutboxKind](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutboxKind 'DiGi\.Node\.UI\.Enums\.NodeOutboxKind')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.Measures'></a>

## NodeOutboxEntry\.Measures Property

Gets the measures of the job, or null when the job carries no measures\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.Message'></a>

## NodeOutboxEntry\.Message Property

Gets the message that describes the transition, or null when nothing is reported\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.Outputs'></a>

## NodeOutboxEntry\.Outputs Property

Gets the outputs of a finished step in the order of their files, or null when there are none\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeOutboxOutput>? Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.Reason'></a>

## NodeOutboxEntry\.Reason Property

Gets why the job reached this transition\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.UI.Classes.NodeOutboxEntry.ResultJson'></a>

## NodeOutboxEntry\.ResultJson Property

Gets the result of the job as JSON, or null when the job carries no result\.

```csharp
public string? ResultJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput'></a>

## NodeOutboxOutput Class

One output of a finished step that waits in the outbox for its upload\. Its parts lie beside the entry, at [OutputPartPath\(string, int, int\)](DiGi.Node.UI.md#DiGi.Node.UI.Query.OutputPartPath(string,int,int) 'DiGi\.Node\.UI\.Query\.OutputPartPath\(string, int, int\)')\.

```csharp
public class NodeOutboxOutput : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeOutboxOutput

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(DiGi.Node.UI.Classes.NodeOutboxOutput)'></a>

## NodeOutboxOutput\(NodeOutboxOutput\) Constructor

Initializes a new instance of the [NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput') class as a copy of another instance\.

```csharp
public NodeOutboxOutput(DiGi.Node.UI.Classes.NodeOutboxOutput? nodeOutboxOutput);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(DiGi.Node.UI.Classes.NodeOutboxOutput).nodeOutboxOutput'></a>

`nodeOutboxOutput` [NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int)'></a>

## NodeOutboxOutput\(string, NodeArtifactKind, string, string, string, int\) Constructor

Initializes a new instance of the [NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput') class\.

```csharp
public NodeOutboxOutput(string? name, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, string? sha256, string? mediaType, string? fileName, int partCount);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the output in the manifest\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).nodeArtifactKind'></a>

`nodeArtifactKind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

Whether the output holds objects or is a file\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the content\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type of a file, or null for objects\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the package gave the file, or null for objects\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(string,DiGi.Node.Enums.NodeArtifactKind,string,string,string,int).partCount'></a>

`partCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of parts it was packed into\.

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOutboxOutput\(JsonObject\) Constructor

Initializes a new instance of the [NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput') class from its JSON representation\.

```csharp
public NodeOutboxOutput(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.NodeOutboxOutput(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.FileName'></a>

## NodeOutboxOutput\.FileName Property

Gets the name the package gave the file, or null for objects\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.Kind'></a>

## NodeOutboxOutput\.Kind Property

Gets whether the output holds objects or is a file\.

```csharp
public DiGi.Node.Enums.NodeArtifactKind Kind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.MediaType'></a>

## NodeOutboxOutput\.MediaType Property

Gets the media type of a file, or null for objects\.

```csharp
public string? MediaType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.Name'></a>

## NodeOutboxOutput\.Name Property

Gets the name of the output in the manifest\.

```csharp
public string? Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.PartCount'></a>

## NodeOutboxOutput\.PartCount Property

Gets the number of parts it was packed into\.

```csharp
public int PartCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeOutboxOutput.Sha256'></a>

## NodeOutboxOutput\.Sha256 Property

Gets the id of the content\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutboxSender'></a>

## NodeOutboxSender Class

Posts the waiting final transitions \(16 §6\.1\): retried with backoff until 200, or until a definitive refusal \(400, 404, 409 or 413\), which moves it aside\. The outputs of a step go first, beside the loop, so a long upload holds nothing up\. One delivery runs at a time\.

```csharp
public class NodeOutboxSender : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeOutboxSender

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeOutboxSender\(NodeOutboxStore, NodeJobChannel, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeOutboxSender](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxSender 'DiGi\.Node\.UI\.Classes\.NodeOutboxSender') class\.

```csharp
public NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore nodeOutboxStore, DiGi.Node.UI.Classes.NodeJobChannel nodeJobChannel, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeOutboxStore'></a>

`nodeOutboxStore` [NodeOutboxStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxStore 'DiGi\.Node\.UI\.Classes\.NodeOutboxStore')

The waiting transitions\.

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobChannel'></a>

`nodeJobChannel` [NodeJobChannel](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel 'DiGi\.Node\.UI\.Classes\.NodeJobChannel')

The requests to the server\.

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.NodeOutboxSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

The wait between two tries of an upload, or null for one on the clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.IsAdvancing'></a>

## NodeOutboxSender\.IsAdvancing Property

Gets whether outputs are on their way and came further lately\.

```csharp
public bool IsAdvancing { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.IsSending'></a>

## NodeOutboxSender\.IsSending Property

Gets whether outputs are on their way\.

```csharp
public bool IsSending { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.DeliverAsync(bool,System.Threading.CancellationToken)'></a>

## NodeOutboxSender\.DeliverAsync\(bool, CancellationToken\) Method

Posts the transitions that are due\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeOutboxEntry>> DeliverAsync(bool all=false, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.DeliverAsync(bool,System.Threading.CancellationToken).all'></a>

`all` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether every transition is posted now, due or not\.

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.DeliverAsync(bool,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the requests; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The transitions that left the outbox, accepted or refused\.

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.Dispose()'></a>

## NodeOutboxSender\.Dispose\(\) Method

Ends the uploads and releases the lock of the deliveries\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')
### Events

<a name='DiGi.Node.UI.Classes.NodeOutboxSender.Changed'></a>

## NodeOutboxSender\.Changed Event

Occurs when the uploads of a job have ended, so that its end can be posted\. It is raised on any thread\.

```csharp
public event EventHandler? Changed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodeOutboxStore'></a>

## NodeOutboxStore Class

The final transitions the server has not confirmed \(16 §6\.1\): `outbox\<jobId>.json`, written atomically, and the refused ones in `outbox\rejected`\. The outputs of a finished step lie beside its entry in `outbox\<jobId>`\. They are written first, so a folder without an entry belongs to nothing\.

```csharp
public class NodeOutboxStore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeOutboxStore
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.NodeOutboxStore(string,System.TimeProvider)'></a>

## NodeOutboxStore\(string, TimeProvider\) Constructor

Initializes a new instance of the [NodeOutboxStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxStore 'DiGi\.Node\.UI\.Classes\.NodeOutboxStore') class\.

```csharp
public NodeOutboxStore(string dataDirectory, System.TimeProvider? timeProvider=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.NodeOutboxStore(string,System.TimeProvider).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.NodeOutboxStore(string,System.TimeProvider).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Clean()'></a>

## NodeOutboxStore\.Clean\(\) Method

Deletes the outputs no entry names: the tray ended while it collected them, and the job runs again\. Only for the start, before any job runs\.

```csharp
public void Clean();
```

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Contains(System.Guid)'></a>

## NodeOutboxStore\.Contains\(Guid\) Method

Gets whether a transition of a job waits\.

```csharp
public bool Contains(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Contains(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when one waits\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.DiscardOutputs(System.Guid)'></a>

## NodeOutboxStore\.DiscardOutputs\(Guid\) Method

Deletes the outputs of a job whose result nobody wants\.

```csharp
public void DiscardOutputs(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.DiscardOutputs(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Entries()'></a>

## NodeOutboxStore\.Entries\(\) Method

Gets the waiting transitions, the oldest first\. A file that cannot be read is moved to the refused ones\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeOutboxEntry> Entries();
```

#### Returns
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')  
The entries\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.OutputBytes()'></a>

## NodeOutboxStore\.OutputBytes\(\) Method

Gets the size of the outputs that wait for their upload\. Refused ones and those without an entry are not counted: they only wait to be deleted\.

```csharp
public long OutputBytes();
```

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The bytes on the disk\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.OutputDirectory(System.Guid)'></a>

## NodeOutboxStore\.OutputDirectory\(Guid\) Method

Gets the folder with the outputs of a job\.

```csharp
public string OutputDirectory(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.OutputDirectory(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The path; the folder exists only for a step with outputs\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Reject(System.Guid)'></a>

## NodeOutboxStore\.Reject\(Guid\) Method

Keeps a refused transition and its outputs for diagnostics, away from the waiting ones\.

```csharp
public void Reject(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Reject(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Remove(System.Guid)'></a>

## NodeOutboxStore\.Remove\(Guid\) Method

Removes a transition the server accepted, and its outputs\.

```csharp
public void Remove(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Remove(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Sweep()'></a>

## NodeOutboxStore\.Sweep\(\) Method

Deletes the refused transitions and their outputs older than 7 days\.

```csharp
public void Sweep();
```

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Write(DiGi.Node.UI.Classes.NodeOutboxEntry)'></a>

## NodeOutboxStore\.Write\(NodeOutboxEntry\) Method

Writes a transition, before its first post\. One without outputs takes the place of those collected before, which are deleted\.

```csharp
public bool Write(DiGi.Node.UI.Classes.NodeOutboxEntry nodeOutboxEntry);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxStore.Write(DiGi.Node.UI.Classes.NodeOutboxEntry).nodeOutboxEntry'></a>

`nodeOutboxEntry` [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')

The transition\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when it is on disk\.

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer'></a>

## NodeOutboxTransfer Class

How far the upload of one waiting output has come\.

```csharp
public class NodeOutboxTransfer : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeOutboxTransfer

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(DiGi.Node.UI.Classes.NodeOutboxTransfer)'></a>

## NodeOutboxTransfer\(NodeOutboxTransfer\) Constructor

Initializes a new instance of the [NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer') class as a copy of another instance\.

```csharp
public NodeOutboxTransfer(DiGi.Node.UI.Classes.NodeOutboxTransfer? nodeOutboxTransfer);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(DiGi.Node.UI.Classes.NodeOutboxTransfer).nodeOutboxTransfer'></a>

`nodeOutboxTransfer` [NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Guid,int,bool)'></a>

## NodeOutboxTransfer\(Guid, int, bool\) Constructor

Initializes a new instance of the [NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer') class\.

```csharp
public NodeOutboxTransfer(System.Guid uploadId, int partCount, bool isCommitted);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Guid,int,bool).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload on the server, or an empty id when none was started\.

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Guid,int,bool).partCount'></a>

`partCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of parts the server has, counted from the first\.

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Guid,int,bool).isCommitted'></a>

`isCommitted` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the server took the whole output\.

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOutboxTransfer\(JsonObject\) Constructor

Initializes a new instance of the [NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer') class from its JSON representation\.

```csharp
public NodeOutboxTransfer(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.NodeOutboxTransfer(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.IsCommitted'></a>

## NodeOutboxTransfer\.IsCommitted Property

Gets whether the server took the whole output\.

```csharp
public bool IsCommitted { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.PartCount'></a>

## NodeOutboxTransfer\.PartCount Property

Gets the number of parts the server has, counted from the first\.

```csharp
public int PartCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeOutboxTransfer.UploadId'></a>

## NodeOutboxTransfer\.UploadId Property

Gets the upload on the server, or an empty id when none was started\.

```csharp
public System.Guid UploadId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload'></a>

## NodeOutboxUpload Class

How far the uploads of one waiting job have come\. It lies beside the parts, so that a tray that starts again goes on where it was\.

```csharp
public class NodeOutboxUpload : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeOutboxUpload

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(DiGi.Node.UI.Classes.NodeOutboxUpload)'></a>

## NodeOutboxUpload\(NodeOutboxUpload\) Constructor

Initializes a new instance of the [NodeOutboxUpload](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxUpload 'DiGi\.Node\.UI\.Classes\.NodeOutboxUpload') class as a copy of another instance\.

```csharp
public NodeOutboxUpload(DiGi.Node.UI.Classes.NodeOutboxUpload? nodeOutboxUpload);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(DiGi.Node.UI.Classes.NodeOutboxUpload).nodeOutboxUpload'></a>

`nodeOutboxUpload` [NodeOutboxUpload](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxUpload 'DiGi\.Node\.UI\.Classes\.NodeOutboxUpload')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxTransfer_,System.Nullable_System.DateTimeOffset_)'></a>

## NodeOutboxUpload\(IEnumerable\<NodeOutboxTransfer\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeOutboxUpload](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxUpload 'DiGi\.Node\.UI\.Classes\.NodeOutboxUpload') class\.

```csharp
public NodeOutboxUpload(System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeOutboxTransfer>? nodeOutboxTransfers, System.Nullable<System.DateTimeOffset> committedAt);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxTransfer_,System.Nullable_System.DateTimeOffset_).nodeOutboxTransfers'></a>

`nodeOutboxTransfers` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs, in the order of the outbox entry\.

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxTransfer_,System.Nullable_System.DateTimeOffset_).committedAt'></a>

`committedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the server took the first output, or null\.

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(System.Text.Json.Nodes.JsonObject)'></a>

## NodeOutboxUpload\(JsonObject\) Constructor

Initializes a new instance of the [NodeOutboxUpload](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxUpload 'DiGi\.Node\.UI\.Classes\.NodeOutboxUpload') class from its JSON representation\.

```csharp
public NodeOutboxUpload(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxUpload(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.CommittedAt'></a>

## NodeOutboxUpload\.CommittedAt Property

Gets when the server took the first output, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> CommittedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeOutboxUpload.NodeOutboxTransfers'></a>

## NodeOutboxUpload\.NodeOutboxTransfers Property

Gets the outputs, in the order of the outbox entry\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeOutboxTransfer>? NodeOutboxTransfers { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOutboxTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxTransfer 'DiGi\.Node\.UI\.Classes\.NodeOutboxTransfer')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector'></a>

## NodeOutputCollector Class

Takes the outputs of a finished step out of its sandbox folder into the outbox, checked and packed into parts \(18 §3\.1, §4\.2\)\. It runs after the last process of the job has ended and before the folder is deleted\.
Code of the package wrote that folder, so nothing in it is trusted: neither the files nor the folders between them\.

```csharp
internal sealed class NodeOutputCollector
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeOutputCollector
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.NodeOutputCollector(DiGi.Node.Classes.PackageManifest,string,System.Func_bool_)'></a>

## NodeOutputCollector\(PackageManifest, string, Func\<bool\>\) Constructor

Initializes a new instance of the [NodeOutputCollector](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputCollector 'DiGi\.Node\.UI\.Classes\.NodeOutputCollector') class\.

```csharp
public NodeOutputCollector(DiGi.Node.Classes.PackageManifest packageManifest, string directory_Outbox, System.Func<bool>? func_HasSpace=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.NodeOutputCollector(DiGi.Node.Classes.PackageManifest,string,System.Func_bool_).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest of the package\.

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.NodeOutputCollector(DiGi.Node.Classes.PackageManifest,string,System.Func_bool_).directory_Outbox'></a>

`directory_Outbox` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job in the outbox\. What it holds from an earlier run is deleted\.

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.NodeOutputCollector(DiGi.Node.Classes.PackageManifest,string,System.Func_bool_).func_HasSpace'></a>

`func_HasSpace` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Says whether there is still room on the disk, or null\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.ContentBytes'></a>

## NodeOutputCollector\.ContentBytes Property

Gets the largest size of one output file, unpacked\.

```csharp
public long ContentBytes { get; init; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.ElementCount'></a>

## NodeOutputCollector\.ElementCount Property

Gets the largest number of objects in one output\.

```csharp
public int ElementCount { get; init; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.OutputBytes'></a>

## NodeOutputCollector\.OutputBytes Property

Gets the largest packed size of all outputs together, or null for the limit of the manifest\.

```csharp
public System.Nullable<long> OutputBytes { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.PartBytes'></a>

## NodeOutputCollector\.PartBytes Property

Gets the packed size at which a part ends\.

```csharp
public long PartBytes { get; init; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.StoredBytes'></a>

## NodeOutputCollector\.StoredBytes Property

Gets the largest packed size of one output file\.

```csharp
public long StoredBytes { get; init; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Timeout'></a>

## NodeOutputCollector\.Timeout Property

Gets the longest time for all outputs together\.

```csharp
public System.TimeSpan Timeout { get; init; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Collect(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeWorkerMessage_,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.Threading.CancellationToken)'></a>

## NodeOutputCollector\.Collect\(string, IEnumerable\<NodeWorkerMessage\>, NodeWorkerOutcome, CancellationToken\) Method

Collects the outputs\. When one does not fit, none is kept and the job fails\.

```csharp
public DiGi.Node.UI.Classes.NodeWorkerOutcome Collect(string directory_Sandbox, System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeWorkerMessage> nodeWorkerMessages, DiGi.Node.UI.Classes.NodeWorkerOutcome nodeWorkerOutcome, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Collect(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeWorkerMessage_,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.Threading.CancellationToken).directory_Sandbox'></a>

`directory_Sandbox` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The sandbox folder of the job\.

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Collect(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeWorkerMessage_,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.Threading.CancellationToken).nodeWorkerMessages'></a>

`nodeWorkerMessages` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeWorkerMessage](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerMessage 'DiGi\.Node\.UI\.Classes\.NodeWorkerMessage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The files the worker told, each one once\.

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Collect(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeWorkerMessage_,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.Threading.CancellationToken).nodeWorkerOutcome'></a>

`nodeWorkerOutcome` [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')

The successful end of the job\.

<a name='DiGi.Node.UI.Classes.NodeOutputCollector.Collect(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeWorkerMessage_,DiGi.Node.UI.Classes.NodeWorkerOutcome,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the collecting; the job then counts as canceled\.

#### Returns
[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')  
The same end with its outputs, or the end that takes its place\.

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery'></a>

## NodeOutputDelivery Class

How the upload of the outputs of a job stands\.

```csharp
public class NodeOutputDelivery
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeOutputDelivery
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.NodeOutputDelivery(DiGi.Node.UI.Enums.NodeOutputDeliveryState,DiGi.Node.Enums.NodeJobReason,string)'></a>

## NodeOutputDelivery\(NodeOutputDeliveryState, NodeJobReason, string\) Constructor

Initializes a new instance of the [NodeOutputDelivery](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputDelivery 'DiGi\.Node\.UI\.Classes\.NodeOutputDelivery') class\.

```csharp
public NodeOutputDelivery(DiGi.Node.UI.Enums.NodeOutputDeliveryState nodeOutputDeliveryState, DiGi.Node.Enums.NodeJobReason nodeJobReason=DiGi.Node.Enums.NodeJobReason.Undefined, string? message=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.NodeOutputDelivery(DiGi.Node.UI.Enums.NodeOutputDeliveryState,DiGi.Node.Enums.NodeJobReason,string).nodeOutputDeliveryState'></a>

`nodeOutputDeliveryState` [NodeOutputDeliveryState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutputDeliveryState 'DiGi\.Node\.UI\.Enums\.NodeOutputDeliveryState')

How it stands\.

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.NodeOutputDelivery(DiGi.Node.UI.Enums.NodeOutputDeliveryState,DiGi.Node.Enums.NodeJobReason,string).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job fails, when it does\.

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.NodeOutputDelivery(DiGi.Node.UI.Enums.NodeOutputDeliveryState,DiGi.Node.Enums.NodeJobReason,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the server said, or null\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.Message'></a>

## NodeOutputDelivery\.Message Property

Gets what the server said, or null\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.Reason'></a>

## NodeOutputDelivery\.Reason Property

Gets why the job fails, when it does\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.UI.Classes.NodeOutputDelivery.State'></a>

## NodeOutputDelivery\.State Property

Gets how it stands\.

```csharp
public DiGi.Node.UI.Enums.NodeOutputDeliveryState State { get; }
```

#### Property Value
[NodeOutputDeliveryState](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutputDeliveryState 'DiGi\.Node\.UI\.Enums\.NodeOutputDeliveryState')

<a name='DiGi.Node.UI.Classes.NodeOutputSender'></a>

## NodeOutputSender Class

Uploads the outputs of finished steps beside the loop of the tray, one task for each job, and keeps the claim of the job alive meanwhile, so that finished work is not given to another machine \(16 §6\.1\)\. It changes no outbox entry: [NodeOutboxSender](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxSender 'DiGi\.Node\.UI\.Classes\.NodeOutboxSender') asks how it stands and does that\.

```csharp
public class NodeOutputSender : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeOutputSender

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeOutputSender.NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeOutputSender\(NodeOutboxStore, NodeJobChannel, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeOutputSender](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputSender 'DiGi\.Node\.UI\.Classes\.NodeOutputSender') class\.

```csharp
public NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore nodeOutboxStore, DiGi.Node.UI.Classes.NodeJobChannel nodeJobChannel, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputSender.NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeOutboxStore'></a>

`nodeOutboxStore` [NodeOutboxStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxStore 'DiGi\.Node\.UI\.Classes\.NodeOutboxStore')

The waiting transitions with their outputs\.

<a name='DiGi.Node.UI.Classes.NodeOutputSender.NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobChannel'></a>

`nodeJobChannel` [NodeJobChannel](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel 'DiGi\.Node\.UI\.Classes\.NodeJobChannel')

The requests to the server\.

<a name='DiGi.Node.UI.Classes.NodeOutputSender.NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the system clock\.

<a name='DiGi.Node.UI.Classes.NodeOutputSender.NodeOutputSender(DiGi.Node.UI.Classes.NodeOutboxStore,DiGi.Node.UI.Classes.NodeJobChannel,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

The wait, or null for one on the clock\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeOutputSender.IsAdvancing'></a>

## NodeOutputSender\.IsAdvancing Property

Gets whether outputs are on their way and came further lately\. A server without space can let them wait for days, and nothing should keep the computer awake for that\.

```csharp
public bool IsAdvancing { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeOutputSender.IsSending'></a>

## NodeOutputSender\.IsSending Property

Gets whether outputs are on their way\.

```csharp
public bool IsSending { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Deliver(DiGi.Node.UI.Classes.NodeOutboxEntry)'></a>

## NodeOutputSender\.Deliver\(NodeOutboxEntry\) Method

Says how the outputs of an entry stand, and starts their upload when nobody works on it\.

```csharp
public DiGi.Node.UI.Classes.NodeOutputDelivery Deliver(DiGi.Node.UI.Classes.NodeOutboxEntry nodeOutboxEntry);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Deliver(DiGi.Node.UI.Classes.NodeOutboxEntry).nodeOutboxEntry'></a>

`nodeOutboxEntry` [NodeOutboxEntry](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxEntry 'DiGi\.Node\.UI\.Classes\.NodeOutboxEntry')

The entry with outputs\.

#### Returns
[NodeOutputDelivery](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputDelivery 'DiGi\.Node\.UI\.Classes\.NodeOutputDelivery')  
How they stand now\.

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Dispose()'></a>

## NodeOutputSender\.Dispose\(\) Method

Ends the uploads\. They go on where they were when the tray starts again\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Forget(System.Guid)'></a>

## NodeOutputSender\.Forget\(Guid\) Method

Forgets a job whose entry left the outbox or was replaced\.

```csharp
public void Forget(System.Guid jobId);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Forget(System.Guid).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.
### Events

<a name='DiGi.Node.UI.Classes.NodeOutputSender.Changed'></a>

## NodeOutputSender\.Changed Event

Occurs when the uploads of a job have ended, well or not\. It is raised on any thread\.

```csharp
public event EventHandler? Changed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodePackageCache'></a>

## NodePackageCache Class

The packages on this computer \(06 §5\)\. A package is downloaded once, continued after an interruption, verified in full before every start, and only then are its files put where sandboxes can read them\.

The folder `packages` holds what was downloaded and stays closed to sandboxes. The folder `files` holds the unpacked files, each named by its hash, so packages share equal files.

```csharp
internal sealed class NodePackageCache : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePackageCache

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodePackageCache\(string, NodeJobChannel, IEnumerable\<PackageKey\>, Func\<NodeSettingOptions\>, TimeProvider, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodePackageCache](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePackageCache 'DiGi\.Node\.UI\.Classes\.NodePackageCache') class\.

```csharp
public NodePackageCache(string dataDirectory, DiGi.Node.UI.Classes.NodeJobChannel nodeJobChannel, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey> packageKeys, System.Func<DiGi.Node.UI.Classes.NodeSettingOptions?> func_NodeSettingOptions, System.TimeProvider? timeProvider=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).nodeJobChannel'></a>

`nodeJobChannel` [NodeJobChannel](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobChannel 'DiGi\.Node\.UI\.Classes\.NodeJobChannel')

The channel to the server\. Its client is not the one of the control requests, so a download never holds up a lease \(16 §8\.1\)\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys compiled into the application\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).func_NodeSettingOptions'></a>

`func_NodeSettingOptions` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Gets the current settings\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).timeProvider'></a>

`timeProvider` [System\.TimeProvider](https://learn.microsoft.com/en-us/dotnet/api/system.timeprovider 'System\.TimeProvider')

The clock, or null for the one of the system\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.NodePackageCache(string,DiGi.Node.UI.Classes.NodeJobChannel,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,System.TimeProvider,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two tries, or null for the real wait\.
### Fields

<a name='DiGi.Node.UI.Classes.NodePackageCache.RuntimeApi'></a>

## NodePackageCache\.RuntimeApi Field

The version of the runtime contract the worker of this tray offers\.

```csharp
public const int RuntimeApi = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.UI.Classes.NodePackageCache.AddAsync(string,string,System.Threading.CancellationToken)'></a>

## NodePackageCache\.AddAsync\(string, string, CancellationToken\) Method

Puts a file that came with the tray among the unpacked files, where sandboxes can read it\.

```csharp
public System.Threading.Tasks.Task<string?> AddAsync(string path, string capabilitySid, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageCache.AddAsync(string,string,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.AddAsync(string,string,System.Threading.CancellationToken).capabilitySid'></a>

`capabilitySid` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The security identifier the unpacked files are opened to\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.AddAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The place of the file, or null when it could not be put there\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.Dispose()'></a>

## NodePackageCache\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodePackageCache.GetAsync(DiGi.Node.Classes.NodePackageReference,string,System.Threading.CancellationToken)'></a>

## NodePackageCache\.GetAsync\(NodePackageReference, string, CancellationToken\) Method

Gets a package ready to run\. Two jobs that need the same one share the download\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodePackageResult> GetAsync(DiGi.Node.Classes.NodePackageReference? nodePackageReference, string capabilitySid, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageCache.GetAsync(DiGi.Node.Classes.NodePackageReference,string,System.Threading.CancellationToken).nodePackageReference'></a>

`nodePackageReference` [DiGi\.Node\.Classes\.NodePackageReference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagereference 'DiGi\.Node\.Classes\.NodePackageReference')

The package the claim names\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.GetAsync(DiGi.Node.Classes.NodePackageReference,string,System.Threading.CancellationToken).capabilitySid'></a>

`capabilitySid` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The security identifier the unpacked files are opened to\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.GetAsync(DiGi.Node.Classes.NodePackageReference,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work; what was downloaded so far is kept\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodePackageResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePackageResult 'DiGi\.Node\.UI\.Classes\.NodePackageResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The package, or how the job ends without it\.

<a name='DiGi.Node.UI.Classes.NodePackageCache.Sweep(long)'></a>

## NodePackageCache\.Sweep\(long\) Method

Deletes cached files nobody used for a long time, then the oldest ones until the cache fits into its share and the disk keeps its free space \(08 §8\)\. A file a running job may use stays\. What is missing later is unpacked or downloaded again\.

```csharp
public void Sweep(long bytes_Needed=0L);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageCache.Sweep(long).bytes_Needed'></a>

`bytes_Needed` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The space a package is about to need\.

<a name='DiGi.Node.UI.Classes.NodePackageResult'></a>

## NodePackageResult Class

A package ready to run, or how its job ends without it\.

```csharp
public class NodePackageResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePackageResult
### Constructors

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodePackageResult(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_)'></a>

## NodePackageResult\(PackageManifest, IReadOnlyDictionary\<string,string\>\) Constructor

Initializes a new instance of the [NodePackageResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePackageResult 'DiGi\.Node\.UI\.Classes\.NodePackageResult') class for a package that is ready\.

```csharp
public NodePackageResult(DiGi.Node.Classes.PackageManifest packageManifest, System.Collections.Generic.IReadOnlyDictionary<string,string> paths);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodePackageResult(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest\.

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodePackageResult(DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyDictionary_string,string_).paths'></a>

`paths` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The place of each file on this computer, by its path in the manifest\.

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodePackageResult(DiGi.Node.UI.Classes.NodeWorkerOutcome)'></a>

## NodePackageResult\(NodeWorkerOutcome\) Constructor

Initializes a new instance of the [NodePackageResult](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePackageResult 'DiGi\.Node\.UI\.Classes\.NodePackageResult') class for a package that cannot be used\.

```csharp
public NodePackageResult(DiGi.Node.UI.Classes.NodeWorkerOutcome nodeWorkerOutcome);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodePackageResult(DiGi.Node.UI.Classes.NodeWorkerOutcome).nodeWorkerOutcome'></a>

`nodeWorkerOutcome` [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')

How the job ends\.
### Properties

<a name='DiGi.Node.UI.Classes.NodePackageResult.NodeWorkerOutcome'></a>

## NodePackageResult\.NodeWorkerOutcome Property

Gets how the job ends, or null when the package is ready\.

```csharp
public DiGi.Node.UI.Classes.NodeWorkerOutcome? NodeWorkerOutcome { get; }
```

#### Property Value
[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')

<a name='DiGi.Node.UI.Classes.NodePackageResult.PackageManifest'></a>

## NodePackageResult\.PackageManifest Property

Gets the verified manifest, or null when the package cannot be used\.

```csharp
public DiGi.Node.Classes.PackageManifest? PackageManifest { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.UI.Classes.NodePackageResult.Paths'></a>

## NodePackageResult\.Paths Property

Gets the place of each file on this computer, by its path in the manifest, or null when the package cannot be used\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,string>? Paths { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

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

<a name='DiGi.Node.UI.Classes.NodePartContent'></a>

## NodePartContent Class

The body of an upload that tells when bytes went out, so that an upload may take any time as long as it moves\. The stream stays open and belongs to the caller\.

```csharp
internal sealed class NodePartContent : System.Net.Http.HttpContent
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Net\.Http\.HttpContent](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent 'System\.Net\.Http\.HttpContent') → NodePartContent
### Constructors

<a name='DiGi.Node.UI.Classes.NodePartContent.NodePartContent(System.IO.Stream,System.Action)'></a>

## NodePartContent\(Stream, Action\) Constructor

Initializes a new instance of the [NodePartContent](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartContent 'DiGi\.Node\.UI\.Classes\.NodePartContent') class\.

```csharp
public NodePartContent(System.IO.Stream stream, System.Action action);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartContent.NodePartContent(System.IO.Stream,System.Action).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The seekable stream; all of it is sent\.

<a name='DiGi.Node.UI.Classes.NodePartContent.NodePartContent(System.IO.Stream,System.Action).action'></a>

`action` [System\.Action](https://learn.microsoft.com/en-us/dotnet/api/system.action 'System\.Action')

Called whenever bytes went out\.
### Properties

<a name='DiGi.Node.UI.Classes.NodePartContent.ExceptionDispatchInfo'></a>

## NodePartContent\.ExceptionDispatchInfo Property

Gets the error of the stream itself, or null\. An error of the connection is not kept here\.

```csharp
public System.Runtime.ExceptionServices.ExceptionDispatchInfo? ExceptionDispatchInfo { get; private set; }
```

#### Property Value
[System\.Runtime\.ExceptionServices\.ExceptionDispatchInfo](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.exceptionservices.exceptiondispatchinfo 'System\.Runtime\.ExceptionServices\.ExceptionDispatchInfo')

<a name='DiGi.Node.UI.Classes.NodePartContent.Length'></a>

## NodePartContent\.Length Property

Gets the length of the body in bytes\.

```csharp
public long Length { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')
### Methods

<a name='DiGi.Node.UI.Classes.NodePartContent.SerializeToStreamAsync(System.IO.Stream,System.Net.TransportContext)'></a>

## NodePartContent\.SerializeToStreamAsync\(Stream, TransportContext\) Method

Serialize the HTTP content to a stream as an asynchronous operation\.

```csharp
protected override System.Threading.Tasks.Task SerializeToStreamAsync(System.IO.Stream stream, System.Net.TransportContext? context);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartContent.SerializeToStreamAsync(System.IO.Stream,System.Net.TransportContext).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The target stream\.

<a name='DiGi.Node.UI.Classes.NodePartContent.SerializeToStreamAsync(System.IO.Stream,System.Net.TransportContext).context'></a>

`context` [System\.Net\.TransportContext](https://learn.microsoft.com/en-us/dotnet/api/system.net.transportcontext 'System\.Net\.TransportContext')

Information about the transport \(channel binding token, for example\)\. This parameter may be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
The task object representing the asynchronous operation\.

<a name='DiGi.Node.UI.Classes.NodePartContent.TryComputeLength(long)'></a>

## NodePartContent\.TryComputeLength\(long\) Method

Determines whether the HTTP content has a valid length in bytes\.

```csharp
protected override bool TryComputeLength(out long length);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartContent.TryComputeLength(long).length'></a>

`length` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The length in bytes of the HTTP content\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if [length](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartContent.TryComputeLength(long).length 'DiGi\.Node\.UI\.Classes\.NodePartContent\.TryComputeLength\(long\)\.length') is a valid length; otherwise, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

<a name='DiGi.Node.UI.Classes.NodePartStream'></a>

## NodePartStream Class

Packs what is written to it into numbered files, each one complete gzip stream, as the server takes them one by one \(18 §4\.2\)\.

```csharp
internal sealed class NodePartStream : System.IO.Stream
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.MarshalByRefObject](https://learn.microsoft.com/en-us/dotnet/api/system.marshalbyrefobject 'System\.MarshalByRefObject') → [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream') → NodePartStream
### Constructors

<a name='DiGi.Node.UI.Classes.NodePartStream.NodePartStream(string,int,long,long)'></a>

## NodePartStream\(string, int, long, long\) Constructor

Initializes a new instance of the [NodePartStream](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream 'DiGi\.Node\.UI\.Classes\.NodePartStream') class\.

```csharp
public NodePartStream(string directory, int index, long partBytes, long maxStoredBytes);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.NodePartStream(string,int,long,long).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job in the outbox\.

<a name='DiGi.Node.UI.Classes.NodePartStream.NodePartStream(string,int,long,long).index'></a>

`index` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The place of the output in the outbox entry, from 0\.

<a name='DiGi.Node.UI.Classes.NodePartStream.NodePartStream(string,int,long,long).partBytes'></a>

`partBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The packed size at which a part ends; it becomes a little larger\.

<a name='DiGi.Node.UI.Classes.NodePartStream.NodePartStream(string,int,long,long).maxStoredBytes'></a>

`maxStoredBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The largest packed size of all parts together\.
### Properties

<a name='DiGi.Node.UI.Classes.NodePartStream.CanRead'></a>

## NodePartStream\.CanRead Property

When overridden in a derived class, gets a value indicating whether the current stream supports reading\.

```csharp
public override bool CanRead { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodePartStream.CanSeek'></a>

## NodePartStream\.CanSeek Property

When overridden in a derived class, gets a value indicating whether the current stream supports seeking\.

```csharp
public override bool CanSeek { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodePartStream.CanWrite'></a>

## NodePartStream\.CanWrite Property

When overridden in a derived class, gets a value indicating whether the current stream supports writing\.

```csharp
public override bool CanWrite { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodePartStream.IsTooLarge'></a>

## NodePartStream\.IsTooLarge Property

Gets whether the writing ended because the parts became larger than allowed\.

```csharp
public bool IsTooLarge { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodePartStream.Length'></a>

## NodePartStream\.Length Property

When overridden in a derived class, gets the length in bytes of the stream\.

```csharp
public override long Length { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
A class derived from [Stream](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/Stream 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/Stream') does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePartStream.PartCount'></a>

## NodePartStream\.PartCount Property

Gets the number of parts begun so far\.

```csharp
public int PartCount { get; private set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodePartStream.Position'></a>

## NodePartStream\.Position Property

When overridden in a derived class, gets or sets the position within the current stream\.

```csharp
public override long Position { get; set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePartStream.StoredBytes'></a>

## NodePartStream\.StoredBytes Property

Gets the packed size of the parts so far\.

```csharp
public long StoredBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')
### Methods

<a name='DiGi.Node.UI.Classes.NodePartStream.Complete()'></a>

## NodePartStream\.Complete\(\) Method

Ends the last part\. Without this the parts are not complete\.

```csharp
public void Complete();
```

<a name='DiGi.Node.UI.Classes.NodePartStream.Dispose(bool)'></a>

## NodePartStream\.Dispose\(bool\) Method

Releases the unmanaged resources used by the [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream') and optionally releases the managed resources\.

```csharp
protected override void Dispose(bool disposing);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.Dispose(bool).disposing'></a>

`disposing` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to release both managed and unmanaged resources; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to release only unmanaged resources\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Flush()'></a>

## NodePartStream\.Flush\(\) Method

When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device\.

```csharp
public override void Flush();
```

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int)'></a>

## NodePartStream\.Read\(byte\[\], int, int\) Method

When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read\.

```csharp
public override int Read(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. When this method returns, the buffer contains the specified byte array with the values between [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.offset') and \([offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.offset') \+ [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.count') \- 1\) replaced by the bytes read from the current source\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.buffer') at which to begin storing the data read from the current stream\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of bytes to be read from the current stream\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The total number of bytes read into the buffer\. This can be less than the number of bytes requested if that many bytes are not currently available, or zero \(0\) if the end of the stream has been reached\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.count') is larger than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Read\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support reading\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Seek(long,System.IO.SeekOrigin)'></a>

## NodePartStream\.Seek\(long, SeekOrigin\) Method

When overridden in a derived class, sets the position within the current stream\.

```csharp
public override long Seek(long offset, System.IO.SeekOrigin origin);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.Seek(long,System.IO.SeekOrigin).offset'></a>

`offset` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

A byte offset relative to the [origin](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Seek(long,System.IO.SeekOrigin).origin 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Seek\(long, System\.IO\.SeekOrigin\)\.origin') parameter\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Seek(long,System.IO.SeekOrigin).origin'></a>

`origin` [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin')

A value of type [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin') indicating the reference point used to obtain the new position\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The new position within the current stream\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePartStream.SetLength(long)'></a>

## NodePartStream\.SetLength\(long\) Method

When overridden in a derived class, sets the length of the current stream\.

```csharp
public override void SetLength(long value);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.SetLength(long).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The desired length of the current stream in bytes\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int)'></a>

## NodePartStream\.Write\(byte\[\], int, int\) Method

When overridden in a derived class, writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written\.

```csharp
public override void Write(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. This method copies [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.count') bytes from [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.buffer') to the current stream\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.buffer') at which to begin copying bytes to the current stream\.

<a name='DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bytes to be written to the current stream\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.count') is greater than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePartStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.NodePartStream\.Write\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occured, such as the specified file cannot be found\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support writing\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
[System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.write#system-io-stream-write(system-byte[]-system-int32-system-int32) 'System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)') was called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.NodePowerRequest'></a>

## NodePowerRequest Class

What the tray asks of Windows while a job runs: that idle sleep is held off and that the session does not end without saying why \(16 §6\.3\)\.

Both are requests of the calling thread, so every member is called from the thread that owns the window.

```csharp
public class NodePowerRequest : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodePowerRequest

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Methods

<a name='DiGi.Node.UI.Classes.NodePowerRequest.BlockShutdown(string)'></a>

## NodePowerRequest\.BlockShutdown\(string\) Method

Says why the session should not end yet, or takes the reason back\.

```csharp
public void BlockShutdown(string? reason);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePowerRequest.BlockShutdown(string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The text Windows shows, or null\.

<a name='DiGi.Node.UI.Classes.NodePowerRequest.Dispose()'></a>

## NodePowerRequest\.Dispose\(\) Method

Takes both requests back\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodePowerRequest.KeepAwake(bool)'></a>

## NodePowerRequest\.KeepAwake\(bool\) Method

Holds idle sleep off, or lets the computer sleep again\. A closed lid and a chosen sleep are not held off\.

```csharp
public void KeepAwake(bool value);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodePowerRequest.KeepAwake(bool).value'></a>

`value` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether idle sleep is held off\.

<a name='DiGi.Node.UI.Classes.NodeProcessorCore'></a>

## NodeProcessorCore Class

A physical core of the computer\.

```csharp
public class NodeProcessorCore
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeProcessorCore
### Constructors

<a name='DiGi.Node.UI.Classes.NodeProcessorCore.NodeProcessorCore(ushort,ulong)'></a>

## NodeProcessorCore\(ushort, ulong\) Constructor

Initializes a new instance of the [NodeProcessorCore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeProcessorCore 'DiGi\.Node\.UI\.Classes\.NodeProcessorCore') class\.

```csharp
public NodeProcessorCore(ushort group, ulong mask);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeProcessorCore.NodeProcessorCore(ushort,ulong).group'></a>

`group` [System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

The processor group, 0 on a computer with at most 64 logical processors\.

<a name='DiGi.Node.UI.Classes.NodeProcessorCore.NodeProcessorCore(ushort,ulong).mask'></a>

`mask` [System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

The logical processors of the core in that group, one bit each\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeProcessorCore.Group'></a>

## NodeProcessorCore\.Group Property

Gets the processor group\.

```csharp
public ushort Group { get; }
```

#### Property Value
[System\.UInt16](https://learn.microsoft.com/en-us/dotnet/api/system.uint16 'System\.UInt16')

<a name='DiGi.Node.UI.Classes.NodeProcessorCore.Mask'></a>

## NodeProcessorCore\.Mask Property

Gets the logical processors of the core in its group, one bit each\.

```csharp
public ulong Mask { get; }
```

#### Property Value
[System\.UInt64](https://learn.microsoft.com/en-us/dotnet/api/system.uint64 'System\.UInt64')

<a name='DiGi.Node.UI.Classes.NodeReleaseClient'></a>

## NodeReleaseClient Class

Reads the release files from the server \(09 §4\)\. Nothing it returns is trusted: the signature and the hashes are checked by the caller\.

```csharp
internal sealed class NodeReleaseClient
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeReleaseClient
### Constructors

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.NodeReleaseClient(System.Net.Http.HttpClient,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeReleaseClient\(HttpClient, Nullable\<TimeSpan\>, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeReleaseClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeReleaseClient 'DiGi\.Node\.UI\.Classes\.NodeReleaseClient') class\.

```csharp
public NodeReleaseClient(System.Net.Http.HttpClient httpClient, System.Nullable<System.TimeSpan> stall=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.NodeReleaseClient(System.Net.Http.HttpClient,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client, whose base address is the folder with the release files\. It must not follow redirects or unpack an answer\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.NodeReleaseClient(System.Net.Http.HttpClient,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).stall'></a>

`stall` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long an answer may go without a byte, or null for [DownloadStall](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.DownloadStall 'DiGi\.Node\.UI\.Constants\.Timing\.DownloadStall')\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.NodeReleaseClient(System.Net.Http.HttpClient,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait between two tries, or null for the real wait\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken)'></a>

## NodeReleaseClient\.DownloadAsync\(string, string, long, Action\<int\>, CancellationToken\) Method

Downloads a file\. A broken download goes on where it stopped\.

```csharp
public System.Threading.Tasks.Task DownloadAsync(string fileName, string path, long size, System.Action<int>? progress, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The plain name of the file\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where it is written; a file there is replaced\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken).size'></a>

`size` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size the file must have\. A longer answer is refused at its first byte too many\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Told the percentage, 0 to 100, or null\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.DownloadAsync(string,string,long,System.Action_int_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the download\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
The file could not be downloaded\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.TextAsync(string,System.Threading.CancellationToken)'></a>

## NodeReleaseClient\.TextAsync\(string, CancellationToken\) Method

Reads a signed document: the index of the newest release or the list of server keys\.

```csharp
public System.Threading.Tasks.Task<string?> TextAsync(string name, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.TextAsync(string,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the document in the folder with the release files\.

<a name='DiGi.Node.UI.Classes.NodeReleaseClient.TextAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The text of the document, or null when the server has none yet\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
The server gave no usable answer\.

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow'></a>

## NodeRemovalFlow Class

"Remove this machine" \(08 §5\): tells the server, then deletes the node keys, the identity and what is held for jobs\. The server is told on a best effort, as at uninstall \(09 §7\)\.

```csharp
public class NodeRemovalFlow
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeRemovalFlow
### Constructors

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.NodeRemovalFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string)'></a>

## NodeRemovalFlow\(INodeKeyStore, NodeWebAPIClient, string\) Constructor

Initializes a new instance of the [NodeRemovalFlow](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeRemovalFlow 'DiGi\.Node\.UI\.Classes\.NodeRemovalFlow') class\.

```csharp
public NodeRemovalFlow(DiGi.Node.UI.Interfaces.INodeKeyStore nodeKeyStore, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string identityPath);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.NodeRemovalFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).nodeKeyStore'></a>

`nodeKeyStore` [INodeKeyStore](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore')

Where the node keys are kept\.

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.NodeRemovalFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The client of the server\.

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.NodeRemovalFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).identityPath'></a>

`identityPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The path of identity\.json; the job data lies next to it\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.TellLimit'></a>

## NodeRemovalFlow\.TellLimit Property

Gets the longest time the server is tried in all, or null when each request has only its own limit\.

```csharp
public System.Nullable<System.TimeSpan> TellLimit { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')
### Methods

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.RemoveAsync(System.Threading.CancellationToken)'></a>

## NodeRemovalFlow\.RemoveAsync\(CancellationToken\) Method

Removes this machine\. Nothing else may use the identity while it runs\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> RemoveAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeRemovalFlow.RemoveAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the server knows that the machine is gone, false when it could not be told, null when nothing was removed because the identity file could not be read or deleted\.

<a name='DiGi.Node.UI.Classes.NodeSandbox'></a>

## NodeSandbox Class

What belongs to the sandbox of one job\. A start fills it step by step; disposing it takes back whatever is there, in the order Windows needs\.

```csharp
internal sealed class NodeSandbox : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSandbox

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Classes.NodeSandbox.Directory'></a>

## NodeSandbox\.Directory Property

Gets or sets the folder the job may write to\.

```csharp
public string? Directory { get; set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeSandbox.NodeJobObject'></a>

## NodeSandbox\.NodeJobObject Property

Gets or sets the Job Object of the job\.

```csharp
public DiGi.Node.UI.Classes.NodeJobObject? NodeJobObject { get; set; }
```

#### Property Value
[NodeJobObject](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobObject 'DiGi\.Node\.UI\.Classes\.NodeJobObject')

<a name='DiGi.Node.UI.Classes.NodeSandbox.NodeSandboxProcess'></a>

## NodeSandbox\.NodeSandboxProcess Property

Gets or sets the process\.

```csharp
public DiGi.Node.UI.Classes.NodeSandboxProcess? NodeSandboxProcess { get; set; }
```

#### Property Value
[NodeSandboxProcess](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProcess 'DiGi\.Node\.UI\.Classes\.NodeSandboxProcess')

<a name='DiGi.Node.UI.Classes.NodeSandbox.NodeSandboxProfile'></a>

## NodeSandbox\.NodeSandboxProfile Property

Gets or sets the profile\.

```csharp
public DiGi.Node.UI.Classes.NodeSandboxProfile? NodeSandboxProfile { get; set; }
```

#### Property Value
[NodeSandboxProfile](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProfile 'DiGi\.Node\.UI\.Classes\.NodeSandboxProfile')

<a name='DiGi.Node.UI.Classes.NodeSandbox.Release'></a>

## NodeSandbox\.Release Property

Gets or sets what gives the processors and the memory of the job back\.

```csharp
public System.Action? Release { get; set; }
```

#### Property Value
[System\.Action](https://learn.microsoft.com/en-us/dotnet/api/system.action 'System\.Action')
### Methods

<a name='DiGi.Node.UI.Classes.NodeSandbox.Dispose()'></a>

## NodeSandbox\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess'></a>

## NodeSandboxProcess Class

A process in a sandbox, created suspended, with its three pipes\.

```csharp
internal sealed class NodeSandboxProcess : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSandboxProcess

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream)'></a>

## NodeSandboxProcess\(uint, SafeNativeHandle, SafeNativeHandle, AnonymousPipeServerStream, AnonymousPipeServerStream, AnonymousPipeServerStream\) Constructor

Initializes a new instance of the [NodeSandboxProcess](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandboxProcess 'DiGi\.Node\.UI\.Classes\.NodeSandboxProcess') class\.

```csharp
public NodeSandboxProcess(uint processId, DiGi.Node.UI.Classes.SafeNativeHandle safeNativeHandle, DiGi.Node.UI.Classes.SafeNativeHandle safeNativeHandle_Thread, System.IO.Pipes.AnonymousPipeServerStream input, System.IO.Pipes.AnonymousPipeServerStream output, System.IO.Pipes.AnonymousPipeServerStream error);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).processId'></a>

`processId` [System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

The number of the process\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).safeNativeHandle'></a>

`safeNativeHandle` [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

The process\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).safeNativeHandle_Thread'></a>

`safeNativeHandle_Thread` [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

Its first thread\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).input'></a>

`input` [System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

What the process reads\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).output'></a>

`output` [System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

What the process writes\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxProcess(uint,DiGi.Node.UI.Classes.SafeNativeHandle,DiGi.Node.UI.Classes.SafeNativeHandle,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream,System.IO.Pipes.AnonymousPipeServerStream).error'></a>

`error` [System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

What the process writes for diagnostics\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Error'></a>

## NodeSandboxProcess\.Error Property

Gets what the process writes for diagnostics\.

```csharp
public System.IO.Pipes.AnonymousPipeServerStream Error { get; }
```

#### Property Value
[System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.ExitCode'></a>

## NodeSandboxProcess\.ExitCode Property

Gets the exit code, or null when Windows does not tell\. It means something only after the end\.

```csharp
public System.Nullable<uint> ExitCode { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Handle'></a>

## NodeSandboxProcess\.Handle Property

Gets the process\.

```csharp
public DiGi.Node.UI.Classes.SafeNativeHandle Handle { get; }
```

#### Property Value
[SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Input'></a>

## NodeSandboxProcess\.Input Property

Gets what the process reads\.

```csharp
public System.IO.Pipes.AnonymousPipeServerStream Input { get; }
```

#### Property Value
[System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.NodeSandboxMode'></a>

## NodeSandboxProcess\.NodeSandboxMode Property

Gets the sandbox Windows really gave the process\.

```csharp
public DiGi.Node.Enums.NodeSandboxMode NodeSandboxMode { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Output'></a>

## NodeSandboxProcess\.Output Property

Gets what the process writes\.

```csharp
public System.IO.Pipes.AnonymousPipeServerStream Output { get; }
```

#### Property Value
[System\.IO\.Pipes\.AnonymousPipeServerStream](https://learn.microsoft.com/en-us/dotnet/api/system.io.pipes.anonymouspipeserverstream 'System\.IO\.Pipes\.AnonymousPipeServerStream')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.ProcessId'></a>

## NodeSandboxProcess\.ProcessId Property

Gets the number of the process\.

```csharp
public int ProcessId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Dispose()'></a>

## NodeSandboxProcess\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.Terminate()'></a>

## NodeSandboxProcess\.Terminate\(\) Method

Ends the process at once\.

```csharp
public void Terminate();
```

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.TryResume()'></a>

## NodeSandboxProcess\.TryResume\(\) Method

Lets the process run\.

```csharp
public bool TryResume();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True on success\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.WaitForExit(System.TimeSpan)'></a>

## NodeSandboxProcess\.WaitForExit\(TimeSpan\) Method

Waits for the end of the process\.

```csharp
public bool WaitForExit(System.TimeSpan timeSpan);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSandboxProcess.WaitForExit(System.TimeSpan).timeSpan'></a>

`timeSpan` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The longest wait\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when it ended\.

<a name='DiGi.Node.UI.Classes.NodeSandboxProfile'></a>

## NodeSandboxProfile Class

The AppContainer profile of one job\. Disposing it deletes the profile with everything the job left in it \(T26\)\.

```csharp
internal sealed class NodeSandboxProfile : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSandboxProfile

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Classes.NodeSandboxProfile.Name'></a>

## NodeSandboxProfile\.Name Property

Gets the name of the profile\.

```csharp
public string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeSandboxProfile.Sid'></a>

## NodeSandboxProfile\.Sid Property

Gets the security identifier, valid until this object is disposed\.

```csharp
public nint Sid { get; }
```

#### Property Value
[nint](https://learn.microsoft.com/en-us/dotnet/api/system.intptr 'System\.IntPtr')

<a name='DiGi.Node.UI.Classes.NodeSandboxProfile.SidText'></a>

## NodeSandboxProfile\.SidText Property

Gets the security identifier as text\.

```csharp
public string SidText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.NodeSandboxProfile.Dispose()'></a>

## NodeSandboxProfile\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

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

<a name='DiGi.Node.UI.Classes.NodeSession.IsJobHeld'></a>

## NodeSession\.IsJobHeld Property

Gets or sets whether this machine holds a job\. While it does, a failed request is tried again within a minute, so the job does not wait out the long idle backoff, and a removal is confirmed within about 3 seconds\.

```csharp
public bool IsJobHeld { get; set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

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

<a name='DiGi.Node.UI.Classes.NodeSessionEndHook'></a>

## NodeSessionEndHook Class

Takes the end of the Windows session over from WPF, which ends the process already at the question, also when another application then keeps Windows running\. The question is answered with yes and nothing else happens; only the confirmed end is passed on\.

```csharp
public class NodeSessionEndHook : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSessionEndHook

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeSessionEndHook.NodeSessionEndHook(System.Action)'></a>

## NodeSessionEndHook\(Action\) Constructor

Takes the windows of the calling thread over, so it is created on the thread of the application once it runs\.

```csharp
public NodeSessionEndHook(System.Action action_Ended);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeSessionEndHook.NodeSessionEndHook(System.Action).action_Ended'></a>

`action_Ended` [System\.Action](https://learn.microsoft.com/en-us/dotnet/api/system.action 'System\.Action')

What to do when the session does end; the process is ended by Windows after it returns\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeSessionEndHook.Dispose()'></a>

## NodeSessionEndHook\.Dispose\(\) Method

Gives the windows their own procedures back\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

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

<a name='DiGi.Node.UI.Classes.NodeStepInputs'></a>

## NodeStepInputs Class

Puts the inputs of a step into the folder of its job, unpacked, once each of them has the right id and only types the package allows \(18 §4\.4\)\. Sandboxes cannot read the folder until the launcher opens it to the one of the job\.

```csharp
internal sealed class NodeStepInputs
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStepInputs
### Constructors

<a name='DiGi.Node.UI.Classes.NodeStepInputs.NodeStepInputs(DiGi.Node.UI.Classes.NodeArtifactCache)'></a>

## NodeStepInputs\(NodeArtifactCache\) Constructor

Initializes a new instance of the [NodeStepInputs](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeStepInputs 'DiGi\.Node\.UI\.Classes\.NodeStepInputs') class\.

```csharp
public NodeStepInputs(DiGi.Node.UI.Classes.NodeArtifactCache nodeArtifactCache);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeStepInputs.NodeStepInputs(DiGi.Node.UI.Classes.NodeArtifactCache).nodeArtifactCache'></a>

`nodeArtifactCache` [NodeArtifactCache](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeArtifactCache 'DiGi\.Node\.UI\.Classes\.NodeArtifactCache')

Gets the files\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken)'></a>

## NodeStepInputs\.PrepareAsync\(NodeJobClaimResult, PackageManifest, string, NodeJobToken, CancellationToken\) Method

Gets the inputs of a claimed step ready\. The folder of the inputs exists only when every one of them passed\.

```csharp
public System.Threading.Tasks.Task<(System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.IReadOnlyList<string>>? Paths,DiGi.Node.UI.Classes.NodeWorkerOutcome? NodeWorkerOutcome)> PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, DiGi.Node.Classes.PackageManifest packageManifest, string jobDirectory, DiGi.Node.UI.Classes.NodeJobToken nodeJobToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job; its input is a [DiGi\.Node\.Classes\.NodeStepRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesteprequest 'DiGi\.Node\.Classes\.NodeStepRequest')\.

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The verified manifest of the package\.

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job\.

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobToken'></a>

`nodeJobToken` [NodeJobToken](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobToken 'DiGi\.Node\.UI\.Classes\.NodeJobToken')

The newest token of the job\.

<a name='DiGi.Node.UI.Classes.NodeStepInputs.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,DiGi.Node.Classes.PackageManifest,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The unpacked files of each input by its name, in the order of the request, or how the job ends without them\.

<a name='DiGi.Node.UI.Classes.NodeTransfer'></a>

## NodeTransfer Class

The end of a download that received everything the server announced, or of an upload the server took in full\. Whether downloaded bytes are the right ones is not known yet\.

```csharp
public class NodeTransfer
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeTransfer
### Constructors

<a name='DiGi.Node.UI.Classes.NodeTransfer.NodeTransfer(long)'></a>

## NodeTransfer\(long\) Constructor

Initializes a new instance of the [NodeTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTransfer 'DiGi\.Node\.UI\.Classes\.NodeTransfer') class\.

```csharp
public NodeTransfer(long length);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTransfer.NodeTransfer(long).length'></a>

`length` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The length of what was transferred, in bytes\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeTransfer.Length'></a>

## NodeTransfer\.Length Property

Gets the length of what was transferred, in bytes\.

```csharp
public long Length { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext'></a>

## NodeTrayApplicationContext Class

The tray application of DiGi Node: one per Windows user, with its icon, its menu and its window\.

With a host of workers it runs jobs: it shows them, holds idle sleep off, and gives them up when the computer sleeps, the session ends or the user exits (16 §6.3). Without one it never claims a job.

```csharp
public class NodeTrayApplicationContext : DiGi.UI.Windows.Classes.TrayApplicationContext<DiGi.Node.UI.Windows.MainWindow>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Forms\.ApplicationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.applicationcontext 'System\.Windows\.Forms\.ApplicationContext') → [DiGi\.UI\.Windows\.Classes\.TrayApplicationContext&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.classes.trayapplicationcontext-1 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\`1')[MainWindow](DiGi.Node.UI.Windows.md#DiGi.Node.UI.Windows.MainWindow 'DiGi\.Node\.UI\.Windows\.MainWindow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.classes.trayapplicationcontext-1 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\`1') → NodeTrayApplicationContext
### Constructors

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_)'></a>

## NodeTrayApplicationContext\(string, bool, Func\<NodeSession,Func\<NodeSettingOptions\>,INodeWorkerHost\>, INodeToaster, Func\<NodeUpdater\>, Func\<NodeKeyListUpdater\>\) Constructor

Initializes a new instance of the [NodeTrayApplicationContext](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayApplicationContext 'DiGi\.Node\.UI\.Classes\.NodeTrayApplicationContext') class: it reads the data folder, builds the tray, applies Start with Windows and, for a paired machine, starts the connection to the server and the heartbeat\. A second start and a blocked start do none of this\.

```csharp
public NodeTrayApplicationContext(string dataDirectory, bool showWindowOnStartup, System.Func<DiGi.Node.UI.Classes.NodeSession,System.Func<DiGi.Node.UI.Classes.NodeSettingOptions>,DiGi.Node.UI.Interfaces.INodeWorkerHost?>? func_NodeWorkerHost=null, DiGi.Node.UI.Interfaces.INodeToaster? nodeToaster=null, System.Func<DiGi.Node.UI.Classes.NodeUpdater?>? func_NodeUpdater=null, System.Func<DiGi.Node.UI.Classes.NodeKeyListUpdater?>? func_NodeKeyListUpdater=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder that holds the settings and the identity\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).showWindowOnStartup'></a>

`showWindowOnStartup` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the window is shown: true for a start by the user, false for a start by Windows\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).func_NodeWorkerHost'></a>

`func_NodeWorkerHost` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[NodeSession](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSession 'DiGi\.Node\.UI\.Classes\.NodeSession')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeSettingOptions](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSettingOptions 'DiGi\.Node\.UI\.Classes\.NodeSettingOptions')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[INodeWorkerHost](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Creates the part that runs packages, from the session and the current settings, or null when this version has none\. It is called once, not for a second or blocked start, and the host ends with this context\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).nodeToaster'></a>

`nodeToaster` [INodeToaster](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeToaster 'DiGi\.Node\.UI\.Interfaces\.INodeToaster')

Shows the toasts of the events, or null for none\. The application disposes it through this context\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).func_NodeUpdater'></a>

`func_NodeUpdater` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdater 'DiGi\.Node\.UI\.Classes\.NodeUpdater')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Creates what looks for updates, or null when nothing does\. It is called once, not for a second or blocked start, and the updater ends with this context\.

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.NodeTrayApplicationContext(string,bool,System.Func_DiGi.Node.UI.Classes.NodeSession,System.Func_DiGi.Node.UI.Classes.NodeSettingOptions_,DiGi.Node.UI.Interfaces.INodeWorkerHost_,DiGi.Node.UI.Interfaces.INodeToaster,System.Func_DiGi.Node.UI.Classes.NodeUpdater_,System.Func_DiGi.Node.UI.Classes.NodeKeyListUpdater_).func_NodeKeyListUpdater'></a>

`func_NodeKeyListUpdater` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[NodeKeyListUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeKeyListUpdater 'DiGi\.Node\.UI\.Classes\.NodeKeyListUpdater')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Creates what keeps the list of server keys, or null when nothing does\. It is called once, not for a second or blocked start, and ends with this context\.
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

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.SessionEnded()'></a>

## NodeTrayApplicationContext\.SessionEnded\(\) Method

Says that the Windows session does end: the jobs are given up as for a shutdown and everything stops before this returns\.

```csharp
public void SessionEnded();
```

<a name='DiGi.Node.UI.Classes.NodeTrayApplicationContext.Stop()'></a>

## NodeTrayApplicationContext\.Stop\(\) Method

Gives the running jobs up, ends the connection, the heartbeat and a running pairing and waits a moment for them, so that a cancelled pairing cleans up before the process ends\.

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

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string,string,string)'></a>

## NodeTrayData\(bool, string, string, string\) Constructor

Initializes a new instance of the [NodeTrayData](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTrayData 'DiGi\.Node\.UI\.Classes\.NodeTrayData') class\.

```csharp
public NodeTrayData(bool isBudgetNoticeClosed, string? problemReportAddress, string? waitingUpdateVersion=null, string? triedUpdateVersion=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string,string,string).isBudgetNoticeClosed'></a>

`isBudgetNoticeClosed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the user closed the notice that says what the machine gives\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string,string,string).problemReportAddress'></a>

`problemReportAddress` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where problems are reported, as the server last said, or null\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string,string,string).waitingUpdateVersion'></a>

`waitingUpdateVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version the user chose to install when the jobs end, or null\.

<a name='DiGi.Node.UI.Classes.NodeTrayData.NodeTrayData(bool,string,string,string).triedUpdateVersion'></a>

`triedUpdateVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version whose installation was started last, or null\.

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

<a name='DiGi.Node.UI.Classes.NodeTrayData.TriedUpdateVersion'></a>

## NodeTrayData\.TriedUpdateVersion Property

Gets the version whose installation was started last, or null\. It is not started by itself again\.

```csharp
public string? TriedUpdateVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeTrayData.WaitingUpdateVersion'></a>

## NodeTrayData\.WaitingUpdateVersion Property

Gets the version the user chose to install when the jobs end, or null\. Kept over a restart of the tray\.

```csharp
public string? WaitingUpdateVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow'></a>

## NodeUninstallFlow Class

What DiGi Node removes when Windows uninstalls it \(09 §7\): the start with Windows, the machine in the account, the node keys and its data\. The installer has ended the tray and its jobs before, and ends this program after 60 seconds\.

A step that fails is logged and the next one runs, because there is no second try.

```csharp
public class NodeUninstallFlow
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeUninstallFlow
### Constructors

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.NodeUninstallFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string)'></a>

## NodeUninstallFlow\(INodeKeyStore, NodeWebAPIClient, string\) Constructor

Initializes a new instance of the [NodeUninstallFlow](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUninstallFlow 'DiGi\.Node\.UI\.Classes\.NodeUninstallFlow') class\.

```csharp
public NodeUninstallFlow(DiGi.Node.UI.Interfaces.INodeKeyStore nodeKeyStore, DiGi.Node.UI.Classes.NodeWebAPIClient nodeWebAPIClient, string dataDirectory);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.NodeUninstallFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).nodeKeyStore'></a>

`nodeKeyStore` [INodeKeyStore](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKeyStore 'DiGi\.Node\.UI\.Interfaces\.INodeKeyStore')

Where the node keys are kept\.

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.NodeUninstallFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).nodeWebAPIClient'></a>

`nodeWebAPIClient` [NodeWebAPIClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient')

The client of the server\.

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.NodeUninstallFlow(DiGi.Node.UI.Interfaces.INodeKeyStore,DiGi.Node.UI.Classes.NodeWebAPIClient,string).dataDirectory'></a>

`dataDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The data folder of the tray\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.ApplicationUserModelSubKey'></a>

## NodeUninstallFlow\.ApplicationUserModelSubKey Property

Gets the sub key of HKEY\_CURRENT\_USER with the identities of notifications; tests use their own\.

```csharp
public string ApplicationUserModelSubKey { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.Limit'></a>

## NodeUninstallFlow\.Limit Property

Gets the time by which the question is answered, counted from the start\.

```csharp
public System.TimeSpan Limit { get; init; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.RunSubKey'></a>

## NodeUninstallFlow\.RunSubKey Property

Gets the sub key of HKEY\_CURRENT\_USER with the programs that start with Windows; tests use their own\.

```csharp
public string RunSubKey { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.SandboxProfilePrefix'></a>

## NodeUninstallFlow\.SandboxProfilePrefix Property

Gets the start of the names of the sandbox profiles; tests use their own\.

```csharp
public string SandboxProfilePrefix { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.TellLimit'></a>

## NodeUninstallFlow\.TellLimit Property

Gets the longest time the server is tried\.

```csharp
public System.TimeSpan TellLimit { get; init; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')
### Methods

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.Run(System.Func_long,System.TimeSpan,bool_)'></a>

## NodeUninstallFlow\.Run\(Func\<long,TimeSpan,bool\>\) Method

Uninstalls\. Everything that has to go is gone before the user is asked about the rest\.

```csharp
public bool Run(System.Func<long,System.TimeSpan,bool>? func_Keep);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUninstallFlow.Run(System.Func_long,System.TimeSpan,bool_).func_Keep'></a>

`func_Keep` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Asks on the calling thread whether the downloaded scripts and tools stay, given their size in bytes and the time to answer; true keeps them\. Null asks nobody and removes everything\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when nothing that had to go is left on this computer\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager'></a>

## NodeUpdateManager Class

Velopack's download with our checks inside it\. They cannot come afterwards: at the end of a download Velopack replaces `Update.exe` with the one in the package, whether the package is right or not\.

```csharp
internal sealed class NodeUpdateManager : Velopack.UpdateManager
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [Velopack\.UpdateManager](https://learn.microsoft.com/en-us/dotnet/api/velopack.updatemanager 'Velopack\.UpdateManager') → NodeUpdateManager
### Constructors

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.NodeUpdateManager(Velopack.Sources.IUpdateSource,DiGi.Node.Classes.NodeReleaseIndex,Velopack.Locators.IVelopackLocator)'></a>

## NodeUpdateManager\(IUpdateSource, NodeReleaseIndex, IVelopackLocator\) Constructor

Initializes a new instance of the [NodeUpdateManager](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdateManager 'DiGi\.Node\.UI\.Classes\.NodeUpdateManager') class\.

```csharp
public NodeUpdateManager(Velopack.Sources.IUpdateSource updateSource, DiGi.Node.Classes.NodeReleaseIndex nodeReleaseIndex, Velopack.Locators.IVelopackLocator velopackLocator);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.NodeUpdateManager(Velopack.Sources.IUpdateSource,DiGi.Node.Classes.NodeReleaseIndex,Velopack.Locators.IVelopackLocator).updateSource'></a>

`updateSource` [Velopack\.Sources\.IUpdateSource](https://learn.microsoft.com/en-us/dotnet/api/velopack.sources.iupdatesource 'Velopack\.Sources\.IUpdateSource')

Where the feed and the packages come from\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.NodeUpdateManager(Velopack.Sources.IUpdateSource,DiGi.Node.Classes.NodeReleaseIndex,Velopack.Locators.IVelopackLocator).nodeReleaseIndex'></a>

`nodeReleaseIndex` [DiGi\.Node\.Classes\.NodeReleaseIndex](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereleaseindex 'DiGi\.Node\.Classes\.NodeReleaseIndex')

The signed index the packages are compared with\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.NodeUpdateManager(Velopack.Sources.IUpdateSource,DiGi.Node.Classes.NodeReleaseIndex,Velopack.Locators.IVelopackLocator).velopackLocator'></a>

`velopackLocator` [Velopack\.Locators\.IVelopackLocator](https://learn.microsoft.com/en-us/dotnet/api/velopack.locators.ivelopacklocator 'Velopack\.Locators\.IVelopackLocator')

Where this application is installed\.
### Methods

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.CleanPackagesExcept(string)'></a>

## NodeUpdateManager\.CleanPackagesExcept\(string\) Method

Removes what a download left behind\. After a download that failed, the package of the installed version stays: Velopack would delete it, and the next update could not be a delta\.

```csharp
protected override void CleanPackagesExcept(string? assetToKeep);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.CleanPackagesExcept(string).assetToKeep'></a>

`assetToKeep` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package that was to be downloaded\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo,string,System.Action_int_,System.Threading.CancellationToken)'></a>

## NodeUpdateManager\.DownloadAndApplyDeltaUpdates\(UpdateInfo, string, Action\<int\>, CancellationToken\) Method

Rebuilds the package from deltas and compares it with the index\. One that differs is refused here, and Velopack then downloads the full package instead\.

```csharp
protected override System.Threading.Tasks.Task DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo updates, string targetFile, System.Action<int> progress, System.Threading.CancellationToken cancelToken);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo,string,System.Action_int_,System.Threading.CancellationToken).updates'></a>

`updates` [Velopack\.UpdateInfo](https://learn.microsoft.com/en-us/dotnet/api/velopack.updateinfo 'Velopack\.UpdateInfo')

The packages\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo,string,System.Action_int_,System.Threading.CancellationToken).targetFile'></a>

`targetFile` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Where the rebuilt package is written\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo,string,System.Action_int_,System.Threading.CancellationToken).progress'></a>

`progress` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Told the percentage\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.DownloadAndApplyDeltaUpdates(Velopack.UpdateInfo,string,System.Action_int_,System.Threading.CancellationToken).cancelToken'></a>

`cancelToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the download\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.VerifyPackageChecksumAsync(Velopack.VelopackAsset,string)'></a>

## NodeUpdateManager\.VerifyPackageChecksumAsync\(VelopackAsset, string\) Method

Checks a downloaded package against the feed, and a full one also against the index\.

```csharp
protected override System.Threading.Tasks.Task VerifyPackageChecksumAsync(Velopack.VelopackAsset release, string? filePathOverride=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.VerifyPackageChecksumAsync(Velopack.VelopackAsset,string).release'></a>

`release` [Velopack\.VelopackAsset](https://learn.microsoft.com/en-us/dotnet/api/velopack.velopackasset 'Velopack\.VelopackAsset')

The package in the feed\.

<a name='DiGi.Node.UI.Classes.NodeUpdateManager.VerifyPackageChecksumAsync(Velopack.VelopackAsset,string).filePathOverride'></a>

`filePathOverride` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file, or null for the place of the package\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

<a name='DiGi.Node.UI.Classes.NodeUpdater'></a>

## NodeUpdater Class

Looks for a newer version, downloads it in the background and checks it \(09 §5\)\. It installs nothing\.

It needs neither a pairing nor a working sandbox: a release that repairs a machine has to reach it.

```csharp
public sealed class NodeUpdater : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeUpdater

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_)'></a>

## NodeUpdater\(HttpClient, IEnumerable\<PackageKey\>, IVelopackLocator, Nullable\<TimeSpan\>, Func\<TimeSpan,CancellationToken,Task\>\) Constructor

Initializes a new instance of the [NodeUpdater](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdater 'DiGi\.Node\.UI\.Classes\.NodeUpdater') class\.

```csharp
public NodeUpdater(System.Net.Http.HttpClient httpClient, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageKey> packageKeys, Velopack.Locators.IVelopackLocator velopackLocator, System.Nullable<System.TimeSpan> stall=null, System.Func<System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task>? delayAsync=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).httpClient'></a>

`httpClient` [System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

The client of the release files, whose base address is the folder with them\. It must not follow redirects or unpack an answer, and is disposed with this object\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).packageKeys'></a>

`packageKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagekey 'DiGi\.Node\.Classes\.PackageKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The release keys compiled into the application\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).velopackLocator'></a>

`velopackLocator` [Velopack\.Locators\.IVelopackLocator](https://learn.microsoft.com/en-us/dotnet/api/velopack.locators.ivelopacklocator 'Velopack\.Locators\.IVelopackLocator')

Where this application is installed\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).stall'></a>

`stall` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long an answer may go without a byte, or null for the usual time\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.NodeUpdater(System.Net.Http.HttpClient,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageKey_,Velopack.Locators.IVelopackLocator,System.Nullable_System.TimeSpan_,System.Func_System.TimeSpan,System.Threading.CancellationToken,System.Threading.Tasks.Task_).delayAsync'></a>

`delayAsync` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

How to wait, or null for the real wait\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeUpdater.InstalledVersion'></a>

## NodeUpdater\.InstalledVersion Property

Gets the installed version\.

```csharp
public string InstalledVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeUpdater.IsUpToDate'></a>

## NodeUpdater\.IsUpToDate Property

Gets a value indicating whether the last look reached the server and found nothing newer than what is installed\.

```csharp
public bool IsUpToDate { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeUpdater.ReadyVersion'></a>

## NodeUpdater\.ReadyVersion Property

Gets the version that is downloaded and checked, or null when there is none\.

```csharp
public string? ReadyVersion { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.NodeUpdater.CheckAsync(System.Threading.CancellationToken)'></a>

## NodeUpdater\.CheckAsync\(CancellationToken\) Method

Looks for an update once and downloads it\.

```csharp
public System.Threading.Tasks.Task<bool> CheckAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.CheckAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when there is nothing more to do now; false when it should be tried again soon\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.Dispose()'></a>

## NodeUpdater\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeUpdater.InstallAsync(bool,string[],System.Threading.CancellationToken)'></a>

## NodeUpdater\.InstallAsync\(bool, string\[\], CancellationToken\) Method

Checks the ready update once more, signature, version and files, and starts its installation\. The program that installs it waits up to 60 seconds for this one to end, so the caller ends the tray at once\.

```csharp
public System.Threading.Tasks.Task<bool> InstallAsync(bool isSilent, string[] arguments, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.InstallAsync(bool,string[],System.Threading.CancellationToken).isSilent'></a>

`isSilent` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether nothing is shown meanwhile, because nobody asked for it\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.InstallAsync(bool,string[],System.Threading.CancellationToken).arguments'></a>

`arguments` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The arguments of the new version when it starts\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.InstallAsync(bool,string[],System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the check\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the installation was started\. False when the update is no longer right; it is thrown away and fetched again\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.Request(string)'></a>

## NodeUpdater\.Request\(string\) Method

Looks for an update soon, because the server names a version \(`latestVersion` of the heartbeat, or the minimum of a 426\)\. Each version is asked for once; the pause after a failure stays as it is\.

```csharp
public void Request(string? version);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.Request(string).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version\. One that is not newer than what is installed or ready is ignored\.

<a name='DiGi.Node.UI.Classes.NodeUpdater.RunAsync(System.Threading.CancellationToken)'></a>

## NodeUpdater\.RunAsync\(CancellationToken\) Method

Looks for updates until it is cancelled: now, every four hours, and when [Request\(string\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdater.Request(string) 'DiGi\.Node\.UI\.Classes\.NodeUpdater\.Request\(string\)') asks for it\.

```csharp
public System.Threading.Tasks.Task RunAsync(System.Threading.CancellationToken cancellationToken);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.RunAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends it\.

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')

<a name='DiGi.Node.UI.Classes.NodeUpdater.VerifyAsync(System.Threading.CancellationToken)'></a>

## NodeUpdater\.VerifyAsync\(CancellationToken\) Method

Checks the ready update once more without installing it, before any job is stopped for it\.

```csharp
public System.Threading.Tasks.Task<bool> VerifyAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdater.VerifyAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the check\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it can be installed\.
### Events

<a name='DiGi.Node.UI.Classes.NodeUpdater.Changed'></a>

## NodeUpdater\.Changed Event

Raised on a background thread when a version is ready or no longer is\.

```csharp
public event EventHandler? Changed;
```

#### Event Type
[System\.EventHandler](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler 'System\.EventHandler')

<a name='DiGi.Node.UI.Classes.NodeUpdateSource'></a>

## NodeUpdateSource Class

Gives Velopack the feed of an index whose signature was checked before, and the packages in it\. Velopack's own sources trust the feed as it comes, accept a package without SHA\-256 and follow a file name to any address\.

```csharp
internal sealed class NodeUpdateSource : Velopack.Sources.IUpdateSource
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeUpdateSource

Implements [Velopack\.Sources\.IUpdateSource](https://learn.microsoft.com/en-us/dotnet/api/velopack.sources.iupdatesource 'Velopack\.Sources\.IUpdateSource')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeUpdateSource.NodeUpdateSource(DiGi.Node.UI.Classes.NodeReleaseClient,DiGi.Node.Classes.NodeReleaseIndex)'></a>

## NodeUpdateSource\(NodeReleaseClient, NodeReleaseIndex\) Constructor

Initializes a new instance of the [NodeUpdateSource](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeUpdateSource 'DiGi\.Node\.UI\.Classes\.NodeUpdateSource') class\.

```csharp
public NodeUpdateSource(DiGi.Node.UI.Classes.NodeReleaseClient nodeReleaseClient, DiGi.Node.Classes.NodeReleaseIndex nodeReleaseIndex);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeUpdateSource.NodeUpdateSource(DiGi.Node.UI.Classes.NodeReleaseClient,DiGi.Node.Classes.NodeReleaseIndex).nodeReleaseClient'></a>

`nodeReleaseClient` [NodeReleaseClient](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeReleaseClient 'DiGi\.Node\.UI\.Classes\.NodeReleaseClient')

Reads the packages from the server\.

<a name='DiGi.Node.UI.Classes.NodeUpdateSource.NodeUpdateSource(DiGi.Node.UI.Classes.NodeReleaseClient,DiGi.Node.Classes.NodeReleaseIndex).nodeReleaseIndex'></a>

`nodeReleaseIndex` [DiGi\.Node\.Classes\.NodeReleaseIndex](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodereleaseindex 'DiGi\.Node\.Classes\.NodeReleaseIndex')

The index, signed by a release key and higher than the installed version\.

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

The longest time one request may take, or null for [Request](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.Request 'DiGi\.Node\.UI\.Constants\.Timing\.Request'), and for [JobRequest](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.Timing.JobRequest 'DiGi\.Node\.UI\.Constants\.Timing\.JobRequest') on the job routes\.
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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.AbandonJobAsync(System.Guid,DiGi.Node.Classes.NodeJobAbandonRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.AbandonJobAsync\(Guid, NodeJobAbandonRequest, string, CancellationToken\) Method

Gives a job back \(`node/jobs/{id}/abandon`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobStateResult>> AbandonJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobAbandonRequest? nodeJobAbandonRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.AbandonJobAsync(System.Guid,DiGi.Node.Classes.NodeJobAbandonRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.AbandonJobAsync(System.Guid,DiGi.Node.Classes.NodeJobAbandonRequest,string,System.Threading.CancellationToken).nodeJobAbandonRequest'></a>

`nodeJobAbandonRequest` [DiGi\.Node\.Classes\.NodeJobAbandonRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobabandonrequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest')

The claim, the reason and whether the worker lives\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.AbandonJobAsync(System.Guid,DiGi.Node.Classes.NodeJobAbandonRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.AbandonJobAsync(System.Guid,DiGi.Node.Classes.NodeJobAbandonRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CanceledJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCanceledRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.CanceledJobAsync\(Guid, NodeJobCanceledRequest, string, CancellationToken\) Method

Acknowledges a cancellation or reports one made at the machine \(`node/jobs/{id}/canceled`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobStateResult>> CanceledJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobCanceledRequest? nodeJobCanceledRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CanceledJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCanceledRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CanceledJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCanceledRequest,string,System.Threading.CancellationToken).nodeJobCanceledRequest'></a>

`nodeJobCanceledRequest` [DiGi\.Node\.Classes\.NodeJobCanceledRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcanceledrequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest')

The claim and the reason\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CanceledJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCanceledRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CanceledJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCanceledRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ClaimJobAsync(string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.ClaimJobAsync\(string, CancellationToken\) Method

Claims the next job this machine may run \(`node/jobs/claim`\)\. Status 204 means there is none\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobClaimResult>> ClaimJobAsync(string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ClaimJobAsync(string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ClaimJobAsync(string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CommitArtifactUploadAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.CommitArtifactUploadAsync\(Guid, Guid, string, CancellationToken\) Method

Ends the upload of an output \(`node/jobs/{id}/artifacts/uploads/{uploadId}/commit`\)\. The server checks the whole content before it answers, so this takes longer than other requests\. It may be asked again\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeArtifactResult>> CommitArtifactUploadAsync(System.Guid jobId, System.Guid uploadId, string? deliveryToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CommitArtifactUploadAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CommitArtifactUploadAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CommitArtifactUploadAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).deliveryToken'></a>

`deliveryToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The delivery token of the job, or its job token\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CommitArtifactUploadAsync(System.Guid,System.Guid,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer with the stored artifact; status 400 means the content was refused and the upload is gone\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CompleteJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCompleteRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.CompleteJobAsync\(Guid, NodeJobCompleteRequest, string, CancellationToken\) Method

Delivers the result of a job \(`node/jobs/{id}/complete`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobStateResult>> CompleteJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobCompleteRequest? nodeJobCompleteRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CompleteJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCompleteRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CompleteJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCompleteRequest,string,System.Threading.CancellationToken).nodeJobCompleteRequest'></a>

`nodeJobCompleteRequest` [DiGi\.Node\.Classes\.NodeJobCompleteRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcompleterequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest')

The claim and the result\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CompleteJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCompleteRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.CompleteJobAsync(System.Guid,DiGi.Node.Classes.NodeJobCompleteRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DeliverJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.DeliverJobAsync\(Guid, NodeJobRequest, string, CancellationToken\) Method

Asks for a token to upload the outputs of a job with \(`node/jobs/{id}/deliver`\)\. It is given as long as the server would take the result of this claim, also after the lease ended\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobDeliveryResult>> DeliverJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobRequest? nodeJobRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DeliverJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DeliverJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).nodeJobRequest'></a>

`nodeJobRequest` [DiGi\.Node\.Classes\.NodeJobRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobrequest 'DiGi\.Node\.Classes\.NodeJobRequest')

The claim\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DeliverJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DeliverJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobDeliveryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobdeliveryresult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer with the token\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.DownloadArtifactAsync\(Guid, string, Stream, string, Action\<string\>, string, CancellationToken\) Method

Downloads an input of a job, as a gzip file, into a stream and goes on where the stream ends \(16 §8\.4\)\. There is no limit for the whole time, only for the time without a byte\.

The caller checks the content. What arrived before an error stays in the stream. An error of the stream itself is thrown.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.UI.Classes.NodeTransfer>> DownloadArtifactAsync(System.Guid jobId, string sha256, System.IO.Stream stream, string? eTag, System.Action<string?>? action_ETag, string? jobToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact, which is the hash of its content and not of the file that is sent\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The seekable stream with what was downloaded so far\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).eTag'></a>

`eTag` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The tag [action\_ETag](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).action_ETag 'DiGi\.Node\.UI\.Classes\.NodeWebAPIClient\.DownloadArtifactAsync\(System\.Guid, string, System\.IO\.Stream, string, System\.Action\<string\>, string, System\.Threading\.CancellationToken\)\.action\_ETag') got when the download began, or null; without it the download begins again\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).action_ETag'></a>

`action_ETag` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

Keeps the tag of a download that begins, before its first byte; null when it cannot go on later\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).jobToken'></a>

`jobToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The current token of the job; a delivery token is not taken here\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadArtifactAsync(System.Guid,string,System.IO.Stream,string,System.Action_string_,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the download\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[NodeTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTransfer 'DiGi\.Node\.UI\.Classes\.NodeTransfer')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the server; a success only when everything it announced has arrived\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadPackageAsync(string,System.IO.Stream,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.DownloadPackageAsync\(string, Stream, string, CancellationToken\) Method

Downloads a package into a stream and goes on where the stream ends \(16 §8\.4\)\. There is no limit for the whole time, only for the time without a byte\.

The caller checks the hash. What arrived before an error stays in the stream. An error of the stream itself is thrown.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.UI.Classes.NodeTransfer>> DownloadPackageAsync(string sha256, System.IO.Stream stream, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadPackageAsync(string,System.IO.Stream,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package, lowercase hexadecimal\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadPackageAsync(string,System.IO.Stream,string,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The seekable stream with what was downloaded so far\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadPackageAsync(string,System.IO.Stream,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session token of the machine\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.DownloadPackageAsync(string,System.IO.Stream,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the download\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[NodeTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTransfer 'DiGi\.Node\.UI\.Classes\.NodeTransfer')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the server; a success only when everything it announced has arrived\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.EventsAsync(System.Nullable_long_,int,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.EventsAsync\(Nullable\<long\>, int, string, CancellationToken\) Method

Lists the events about this machine after a serial, oldest first \(`GET node/events?after=&take=`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeEventsResult>> EventsAsync(System.Nullable<long> after, int take, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.EventsAsync(System.Nullable_long_,int,string,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are listed, or null for all\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.EventsAsync(System.Nullable_long_,int,string,System.Threading.CancellationToken).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events at most; the server never answers more than [DiGi\.Node\.Constants\.Limit\.MaxTake](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.maxtake 'DiGi\.Node\.Constants\.Limit\.MaxTake')\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.EventsAsync(System.Nullable_long_,int,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.EventsAsync(System.Nullable_long_,int,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.FailJobAsync(System.Guid,DiGi.Node.Classes.NodeJobFailRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.FailJobAsync\(Guid, NodeJobFailRequest, string, CancellationToken\) Method

Reports that a job failed \(`node/jobs/{id}/fail`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobStateResult>> FailJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobFailRequest? nodeJobFailRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.FailJobAsync(System.Guid,DiGi.Node.Classes.NodeJobFailRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.FailJobAsync(System.Guid,DiGi.Node.Classes.NodeJobFailRequest,string,System.Threading.CancellationToken).nodeJobFailRequest'></a>

`nodeJobFailRequest` [DiGi\.Node\.Classes\.NodeJobFailRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobfailrequest 'DiGi\.Node\.Classes\.NodeJobFailRequest')

The claim and the error\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.FailJobAsync(System.Guid,DiGi.Node.Classes.NodeJobFailRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.FailJobAsync(System.Guid,DiGi.Node.Classes.NodeJobFailRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PackageManifestAsync(string,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.PackageManifestAsync\(string, string, CancellationToken\) Method

Gets the signed manifest of a package this machine has a job of\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeSignedManifestResult>> PackageManifestAsync(string sha256, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PackageManifestAsync(string,string,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package, lowercase hexadecimal\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PackageManifestAsync(string,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The session token of the machine\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.PackageManifestAsync(string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeSignedManifestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedmanifestresult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the server\.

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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ProgressJobAsync(System.Guid,DiGi.Node.Classes.NodeJobProgressRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.ProgressJobAsync\(Guid, NodeJobProgressRequest, string, CancellationToken\) Method

Reports the progress of a job and renews its lease \(`node/jobs/{id}/progress`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobProgressResult>> ProgressJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobProgressRequest? nodeJobProgressRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ProgressJobAsync(System.Guid,DiGi.Node.Classes.NodeJobProgressRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ProgressJobAsync(System.Guid,DiGi.Node.Classes.NodeJobProgressRequest,string,System.Threading.CancellationToken).nodeJobProgressRequest'></a>

`nodeJobProgressRequest` [DiGi\.Node\.Classes\.NodeJobProgressRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobprogressrequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest')

What the job says\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ProgressJobAsync(System.Guid,DiGi.Node.Classes.NodeJobProgressRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ProgressJobAsync(System.Guid,DiGi.Node.Classes.NodeJobProgressRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobProgressResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobprogressresult 'DiGi\.Node\.Classes\.NodeJobProgressResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ResumeJobAsync(System.Guid,DiGi.Node.Classes.NodeJobResumeRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.ResumeJobAsync\(Guid, NodeJobResumeRequest, string, CancellationToken\) Method

Takes an interrupted job back \(`node/jobs/{id}/resume`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobResumeResult>> ResumeJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobResumeRequest? nodeJobResumeRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ResumeJobAsync(System.Guid,DiGi.Node.Classes.NodeJobResumeRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ResumeJobAsync(System.Guid,DiGi.Node.Classes.NodeJobResumeRequest,string,System.Threading.CancellationToken).nodeJobResumeRequest'></a>

`nodeJobResumeRequest` [DiGi\.Node\.Classes\.NodeJobResumeRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobresumerequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest')

The claim and whether the worker lives\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ResumeJobAsync(System.Guid,DiGi.Node.Classes.NodeJobResumeRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.ResumeJobAsync(System.Guid,DiGi.Node.Classes.NodeJobResumeRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobResumeResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobresumeresult 'DiGi\.Node\.Classes\.NodeJobResumeResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SelfRemoveAsync(DiGi.Node.Classes.NodeSelfRemoveRequest,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.SelfRemoveAsync\(NodeSelfRemoveRequest, CancellationToken\) Method

Removes this machine from the account; it needs no session, only a challenge signed by the node key \(04 §2\.6\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeIdResult>> SelfRemoveAsync(DiGi.Node.Classes.NodeSelfRemoveRequest? nodeSelfRemoveRequest, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SelfRemoveAsync(DiGi.Node.Classes.NodeSelfRemoveRequest,System.Threading.CancellationToken).nodeSelfRemoveRequest'></a>

`nodeSelfRemoveRequest` [DiGi\.Node\.Classes\.NodeSelfRemoveRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeselfremoverequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest')

The machine, the challenge and its signature\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.SelfRemoveAsync(DiGi.Node.Classes.NodeSelfRemoveRequest,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request; only a requested cancellation is thrown\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeIdResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeidresult 'DiGi\.Node\.Classes\.NodeIdResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the server\.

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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartArtifactUploadAsync(System.Guid,DiGi.Node.Classes.NodeArtifactUploadRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.StartArtifactUploadAsync\(Guid, NodeArtifactUploadRequest, string, CancellationToken\) Method

Starts the upload of an output of a job \(`node/jobs/{id}/artifacts/uploads`\)\. Asked again, it starts another upload\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeArtifactUploadResult>> StartArtifactUploadAsync(System.Guid jobId, DiGi.Node.Classes.NodeArtifactUploadRequest? nodeArtifactUploadRequest, string? deliveryToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartArtifactUploadAsync(System.Guid,DiGi.Node.Classes.NodeArtifactUploadRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartArtifactUploadAsync(System.Guid,DiGi.Node.Classes.NodeArtifactUploadRequest,string,System.Threading.CancellationToken).nodeArtifactUploadRequest'></a>

`nodeArtifactUploadRequest` [DiGi\.Node\.Classes\.NodeArtifactUploadRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadrequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')

What the output is and which one of the package\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartArtifactUploadAsync(System.Guid,DiGi.Node.Classes.NodeArtifactUploadRequest,string,System.Threading.CancellationToken).deliveryToken'></a>

`deliveryToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The delivery token of the job, or its job token\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartArtifactUploadAsync(System.Guid,DiGi.Node.Classes.NodeArtifactUploadRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeArtifactUploadResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactuploadresult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer with the id of the upload\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.StartJobAsync\(Guid, NodeJobRequest, string, CancellationToken\) Method

Says that the worker of a job starts \(`node/jobs/{id}/start`\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.Classes.NodeJobStateResult>> StartJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeJobRequest? nodeJobRequest, string? sessionToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).nodeJobRequest'></a>

`nodeJobRequest` [DiGi\.Node\.Classes\.NodeJobRequest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobrequest 'DiGi\.Node\.Classes\.NodeJobRequest')

The claim\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).sessionToken'></a>

`sessionToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The token of the session\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.StartJobAsync(System.Guid,DiGi.Node.Classes.NodeJobRequest,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the request\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[DiGi\.Node\.Classes\.NodeJobStateResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobstateresult 'DiGi\.Node\.Classes\.NodeJobStateResult')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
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

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken)'></a>

## NodeWebAPIClient\.UploadArtifactPartAsync\(Guid, Guid, int, Stream, string, CancellationToken\) Method

Uploads one part of an output \(`node/jobs/{id}/artifacts/uploads/{uploadId}/parts/{number}`\)\. A part sent again replaces the first\. There is no limit for the whole time, only for the time without a byte\.

An error of the stream itself is thrown.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWebAPIResult<DiGi.Node.UI.Classes.NodeTransfer>> UploadArtifactPartAsync(System.Guid jobId, System.Guid uploadId, int number, System.IO.Stream stream, string? deliveryToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).number'></a>

`number` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the part, from 1\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The seekable stream with one complete gzip stream; all of it is sent, and it stays open\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).deliveryToken'></a>

`deliveryToken` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The delivery token of the job, or its job token\.

<a name='DiGi.Node.UI.Classes.NodeWebAPIClient.UploadArtifactPartAsync(System.Guid,System.Guid,int,System.IO.Stream,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the upload\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.UI\.Classes\.NodeWebAPIResult&lt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[NodeTransfer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeTransfer 'DiGi\.Node\.UI\.Classes\.NodeTransfer')[&gt;](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWebAPIResult_T_ 'DiGi\.Node\.UI\.Classes\.NodeWebAPIResult\<T\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the server; a success when the part is kept\.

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

<a name='DiGi.Node.UI.Classes.NodeWorkerExit'></a>

## NodeWorkerExit Class

What the tray saw when a worker ended\.

```csharp
public class NodeWorkerExit
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerExit
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.ExitCode'></a>

## NodeWorkerExit\.ExitCode Property

Gets the exit code of the process, or null when unknown\.

```csharp
public System.Nullable<uint> ExitCode { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.IsMemoryLimitHit'></a>

## NodeWorkerExit\.IsMemoryLimitHit Property

Gets a value indicating whether Windows reported that the job reached its memory limit\.

```csharp
public bool IsMemoryLimitHit { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.IsProtocolBroken'></a>

## NodeWorkerExit\.IsProtocolBroken Property

Gets a value indicating whether the worker wrote a line it never writes\.

```csharp
public bool IsProtocolBroken { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.IsStopRequested'></a>

## NodeWorkerExit\.IsStopRequested Property

Gets a value indicating whether the tray asked the job to stop or killed it for another reason than its time limit\.

```csharp
public bool IsStopRequested { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.IsTimedOut'></a>

## NodeWorkerExit\.IsTimedOut Property

Gets a value indicating whether the job reached its wall\-clock limit\.

```csharp
public bool IsTimedOut { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.NodeJobMeasures'></a>

## NodeWorkerExit\.NodeJobMeasures Property

Gets what the job used, or null\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? NodeJobMeasures { get; init; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.UI.Classes.NodeWorkerExit.NodeWorkerMessage'></a>

## NodeWorkerExit\.NodeWorkerMessage Property

Gets the last result or error the worker reported, or null when it ended without one\.

```csharp
public DiGi.Node.UI.Classes.NodeWorkerMessage? NodeWorkerMessage { get; init; }
```

#### Property Value
[NodeWorkerMessage](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerMessage 'DiGi\.Node\.UI\.Classes\.NodeWorkerMessage')

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher'></a>

## NodeWorkerLauncher Class

Starts workers in their sandboxes and keeps all of them inside one budget\. It never starts one without a sandbox \(07 §4\)\.

```csharp
internal sealed class NodeWorkerLauncher : System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerLauncher

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.NodeWorkerLauncher(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_,string)'></a>

## NodeWorkerLauncher\(string, IEnumerable\<NodeProcessorCore\>, string\) Constructor

Initializes a new instance of the [NodeWorkerLauncher](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerLauncher 'DiGi\.Node\.UI\.Classes\.NodeWorkerLauncher') class\.

```csharp
public NodeWorkerLauncher(string path, System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeProcessorCore> nodeProcessorCores, string profilePrefix="DiGi.Node.Worker.");
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.NodeWorkerLauncher(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The program of the worker\. Its folder is opened to sandboxes for reading\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.NodeWorkerLauncher(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_,string).nodeProcessorCores'></a>

`nodeProcessorCores` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeProcessorCore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeProcessorCore 'DiGi\.Node\.UI\.Classes\.NodeProcessorCore')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The physical cores of the computer\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.NodeWorkerLauncher(string,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeProcessorCore_,string).profilePrefix'></a>

`profilePrefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The start of the names of the sandbox profiles\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.CancelGrace'></a>

## NodeWorkerLauncher\.CancelGrace Property

Gets the time between asking a job to stop at its time limit and ending it\.

```csharp
public System.TimeSpan CancelGrace { get; init; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.CapabilitySid'></a>

## NodeWorkerLauncher\.CapabilitySid Property

Gets the security identifier the package cache is opened to, as text, or null before [TryPrepare\(int\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerLauncher.TryPrepare(int) 'DiGi\.Node\.UI\.Classes\.NodeWorkerLauncher\.TryPrepare\(int\)')\.

```csharp
public string? CapabilitySid { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.DeleteLeftoverProfiles()'></a>

## NodeWorkerLauncher\.DeleteLeftoverProfiles\(\) Method

Deletes the profiles that workers of an earlier run left behind\. Called before any worker starts\.

```csharp
public void DeleteLeftoverProfiles();
```

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.Dispose()'></a>

## NodeWorkerLauncher\.Dispose\(\) Method

Ends every worker at once\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.Start(DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken)'></a>

## NodeWorkerLauncher\.Start\(NodeWorkerStart, CancellationToken\) Method

Starts the worker of a job: suspended, then into the budget and into its own limits, then resumed\. Whatever goes wrong on the way, nothing of it stays behind\.

```csharp
public DiGi.Node.UI.Classes.WindowsNodeWorker? Start(DiGi.Node.UI.Classes.NodeWorkerStart nodeWorkerStart, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.Start(DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken).nodeWorkerStart'></a>

`nodeWorkerStart` [NodeWorkerStart](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerStart 'DiGi\.Node\.UI\.Classes\.NodeWorkerStart')

What to start\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.Start(DiGi.Node.UI.Classes.NodeWorkerStart,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the start\.

#### Returns
[WindowsNodeWorker](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorker 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorker')  
The running worker, or null when it could not be started\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.TryPrepare(int)'></a>

## NodeWorkerLauncher\.TryPrepare\(int\) Method

Gets ready to start workers: creates the budget and opens the folder of the worker to sandboxes\. Called at every start of the tray, because an update drops those rights\.

```csharp
public bool TryPrepare(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.TryPrepare(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share of all jobs together, 1 to 100\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when workers can be started\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.TrySetCpuPercent(int)'></a>

## NodeWorkerLauncher\.TrySetCpuPercent\(int\) Method

Sets the processor share of all jobs together\. It counts at once, also for running jobs\.

```csharp
public bool TrySetCpuPercent(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLauncher.TrySetCpuPercent(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The share of the whole machine, 1 to 100\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True on success\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader'></a>

## NodeWorkerLineReader Class

Reads the lines a worker writes\. Unlike a stream reader it stops at a line that is too long, so job code cannot fill the memory of the tray\.

```csharp
public class NodeWorkerLineReader
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerLineReader
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.NodeWorkerLineReader(System.IO.Stream,int)'></a>

## NodeWorkerLineReader\(Stream, int\) Constructor

Initializes a new instance of the [NodeWorkerLineReader](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerLineReader 'DiGi\.Node\.UI\.Classes\.NodeWorkerLineReader') class\.

```csharp
public NodeWorkerLineReader(System.IO.Stream stream, int lineBytes=4194304);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.NodeWorkerLineReader(System.IO.Stream,int).stream'></a>

`stream` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The output of the worker\. It is not closed\.

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.NodeWorkerLineReader(System.IO.Stream,int).lineBytes'></a>

`lineBytes` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest size of one line in bytes\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.IsBroken'></a>

## NodeWorkerLineReader\.IsBroken Property

Gets a value indicating whether a line was too long or no UTF\-8\. Nothing is read after it\.

```csharp
public bool IsBroken { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.ReadAsync(System.Threading.CancellationToken)'></a>

## NodeWorkerLineReader\.ReadAsync\(CancellationToken\) Method

Reads the next line\.

```csharp
public System.Threading.Tasks.Task<string?> ReadAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerLineReader.ReadAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the read\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The line without its end, or null at the end of the stream or after a broken line\. A last line without an end is dropped: the worker was ended while it wrote it\.

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage'></a>

## NodeWorkerMessage Class

One checked line of the worker\. Its texts come from job code and are only shown or passed on, never read as DiGi objects\.

```csharp
public class NodeWorkerMessage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerMessage
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Current'></a>

## NodeWorkerMessage\.Current Property

Gets the number of finished units\.

```csharp
public long Current { get; init; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.ErrorType'></a>

## NodeWorkerMessage\.ErrorType Property

Gets the type of an error, or null\.

```csharp
public string? ErrorType { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.FileName'></a>

## NodeWorkerMessage\.FileName Property

Gets the label of an output file, or null for objects\. It is not checked and never a path\.

```csharp
public string? FileName { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Id'></a>

## NodeWorkerMessage\.Id Property

Gets the number of a checkpoint, or of a file within its output\.

```csharp
public long Id { get; init; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.IsOutOfMemory'></a>

## NodeWorkerMessage\.IsOutOfMemory Property

Gets a value indicating whether the job failed because it got no more memory\.

```csharp
public bool IsOutOfMemory { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Json'></a>

## NodeWorkerMessage\.Json Property

Gets the checkpoint or the result as JSON text, or null for a job without a result\.

```csharp
public string? Json { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.MediaType'></a>

## NodeWorkerMessage\.MediaType Property

Gets the media type of an output file, or null for objects\.

```csharp
public string? MediaType { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Message'></a>

## NodeWorkerMessage\.Message Property

Gets the text of a progress, a log line or an error, or null\.

```csharp
public string? Message { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Name'></a>

## NodeWorkerMessage\.Name Property

Gets the name of an output, or null\.

```csharp
public string? Name { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.NodeLogLevel'></a>

## NodeWorkerMessage\.NodeLogLevel Property

Gets the level of a log line\.

```csharp
public DiGi.Node.Runtime.Enums.NodeLogLevel NodeLogLevel { get; init; }
```

#### Property Value
[DiGi\.Node\.Runtime\.Enums\.NodeLogLevel](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.enums.nodeloglevel 'DiGi\.Node\.Runtime\.Enums\.NodeLogLevel')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.NodeSandboxMode'></a>

## NodeWorkerMessage\.NodeSandboxMode Property

Gets the sandbox the worker found itself in; set for a started worker\.

```csharp
public DiGi.Node.Enums.NodeSandboxMode NodeSandboxMode { get; init; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.NodeWorkerMessageType'></a>

## NodeWorkerMessage\.NodeWorkerMessageType Property

Gets what the line says\.

```csharp
public DiGi.Node.UI.Enums.NodeWorkerMessageType NodeWorkerMessageType { get; init; }
```

#### Property Value
[NodeWorkerMessageType](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeWorkerMessageType 'DiGi\.Node\.UI\.Enums\.NodeWorkerMessageType')

<a name='DiGi.Node.UI.Classes.NodeWorkerMessage.Total'></a>

## NodeWorkerMessage\.Total Property

Gets the number of all units, or null when unknown\.

```csharp
public System.Nullable<long> Total { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome'></a>

## NodeWorkerOutcome Class

How a job ended on this computer\.

```csharp
public class NodeWorkerOutcome : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkerOutcome

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerOutcome)'></a>

## NodeWorkerOutcome\(NodeWorkerOutcome\) Constructor

Initializes a new instance of the [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome') class as a copy of another instance\.

```csharp
public NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerOutcome? nodeWorkerOutcome);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Classes.NodeWorkerOutcome).nodeWorkerOutcome'></a>

`nodeWorkerOutcome` [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_)'></a>

## NodeWorkerOutcome\(NodeOutboxKind, NodeJobReason, string, string, string, NodeJobMeasures, IEnumerable\<NodeOutboxOutput\>\) Constructor

Initializes a new instance of the [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome') class\.

```csharp
public NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind kind, DiGi.Node.Enums.NodeJobReason reason, string? resultJson, string? errorType, string? message, DiGi.Node.Classes.NodeJobMeasures? measures, System.Collections.Generic.IEnumerable<DiGi.Node.UI.Classes.NodeOutboxOutput>? nodeOutboxOutputs=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).kind'></a>

`kind` [NodeOutboxKind](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutboxKind 'DiGi\.Node\.UI\.Enums\.NodeOutboxKind')

Where the outcome of the job was handed to\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).reason'></a>

`reason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the job ended the way it did\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).resultJson'></a>

`resultJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The serialized result of the job, or null when the job produced none\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error that ended the job, or null when the job did not fail\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message that describes the outcome, or null when none was recorded\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).measures'></a>

`measures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

The measures of the job, or null when none were recorded\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(DiGi.Node.UI.Enums.NodeOutboxKind,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,System.Collections.Generic.IEnumerable_DiGi.Node.UI.Classes.NodeOutboxOutput_).nodeOutboxOutputs'></a>

`nodeOutboxOutputs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The outputs of a finished step in the order of their files, or null when there are none\.

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkerOutcome\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome') class from its JSON representation\.

```csharp
public NodeWorkerOutcome(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.NodeWorkerOutcome(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.ErrorType'></a>

## NodeWorkerOutcome\.ErrorType Property

Gets the type of the error that ended the job, or null when the job did not fail\.

```csharp
public string? ErrorType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.Kind'></a>

## NodeWorkerOutcome\.Kind Property

Gets where the outcome of the job was handed to\.

```csharp
public DiGi.Node.UI.Enums.NodeOutboxKind Kind { get; }
```

#### Property Value
[NodeOutboxKind](DiGi.Node.UI.Enums.md#DiGi.Node.UI.Enums.NodeOutboxKind 'DiGi\.Node\.UI\.Enums\.NodeOutboxKind')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.Measures'></a>

## NodeWorkerOutcome\.Measures Property

Gets the measures of the job, or null when none were recorded\.

```csharp
public DiGi.Node.Classes.NodeJobMeasures? Measures { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.Message'></a>

## NodeWorkerOutcome\.Message Property

Gets the message that describes the outcome, or null when none was recorded\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.Outputs'></a>

## NodeWorkerOutcome\.Outputs Property

Gets the outputs of a finished step in the order of their files, or null when there are none\.

```csharp
public System.Collections.Generic.List<DiGi.Node.UI.Classes.NodeOutboxOutput>? Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeOutboxOutput](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxOutput 'DiGi\.Node\.UI\.Classes\.NodeOutboxOutput')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.Reason'></a>

## NodeWorkerOutcome\.Reason Property

Gets why the job ended the way it did\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.UI.Classes.NodeWorkerOutcome.ResultJson'></a>

## NodeWorkerOutcome\.ResultJson Property

Gets the serialized result of the job, or null when the job produced none\.

```csharp
public string? ResultJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerReport'></a>

## NodeWorkerReport Class

What a running job said since its last report\.

```csharp
public class NodeWorkerReport : DiGi.Core.Classes.SerializableObject, DiGi.Node.Interfaces.INodeSerializableObject, DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.Core\.Classes\.Object](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.object 'DiGi\.Core\.Classes\.Object') → [DiGi\.Core\.Classes\.SerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.classes.serializableobject 'DiGi\.Core\.Classes\.SerializableObject') → NodeWorkerReport

Implements [DiGi\.Node\.Interfaces\.INodeSerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeserializableobject 'DiGi\.Node\.Interfaces\.INodeSerializableObject'), [DiGi\.Node\.Interfaces\.INodeObject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.inodeobject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')
### Constructors

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(DiGi.Node.UI.Classes.NodeWorkerReport)'></a>

## NodeWorkerReport\(NodeWorkerReport\) Constructor

Initializes a new instance of the [NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport') class as a copy of another instance\.

```csharp
public NodeWorkerReport(DiGi.Node.UI.Classes.NodeWorkerReport? nodeWorkerReport);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(DiGi.Node.UI.Classes.NodeWorkerReport).nodeWorkerReport'></a>

`nodeWorkerReport` [NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport')

The instance to copy, or null for an empty instance\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string)'></a>

## NodeWorkerReport\(Nullable\<long\>, Nullable\<long\>, string, List\<string\>, string\) Constructor

Initializes a new instance of the [NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport') class\.

```csharp
public NodeWorkerReport(System.Nullable<long> current, System.Nullable<long> total, string? message, System.Collections.Generic.List<string>? logLines, string? checkpointJson);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string).current'></a>

`current` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items are done so far, or null when the worker does not count them\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string).total'></a>

`total` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How many items are expected in total, or null when the worker does not know the size\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last message the worker reported, or null when it reported none\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string).logLines'></a>

`logLines` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The log lines reported since the last report, or null when there are none\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.List_string_,string).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The serialized checkpoint of the worker, or null when it has none\.

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Text.Json.Nodes.JsonObject)'></a>

## NodeWorkerReport\(JsonObject\) Constructor

Initializes a new instance of the [NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport') class from its JSON representation\.

```csharp
public NodeWorkerReport(System.Text.Json.Nodes.JsonObject? jsonObject);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.NodeWorkerReport(System.Text.Json.Nodes.JsonObject).jsonObject'></a>

`jsonObject` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The JSON object to read\.
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.CheckpointJson'></a>

## NodeWorkerReport\.CheckpointJson Property

Gets the serialized checkpoint of the worker, or null when it has none\.

```csharp
public string? CheckpointJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.Current'></a>

## NodeWorkerReport\.Current Property

Gets how many items are done so far, or null when the worker does not count them\.

```csharp
public System.Nullable<long> Current { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.LogLines'></a>

## NodeWorkerReport\.LogLines Property

Gets the log lines reported since the last report, or null when there are none\.

```csharp
public System.Collections.Generic.List<string>? LogLines { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.Message'></a>

## NodeWorkerReport\.Message Property

Gets the last message the worker reported, or null when it reported none\.

```csharp
public string? Message { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerReport.Total'></a>

## NodeWorkerReport\.Total Property

Gets how many items are expected in total, or null when the worker does not know the size\.

```csharp
public System.Nullable<long> Total { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart'></a>

## NodeWorkerStart Class

Everything the launcher needs to start the worker of one job\. The package was verified and its limits were checked before\.

```csharp
public class NodeWorkerStart
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkerStart
### Properties

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.CheckpointJson'></a>

## NodeWorkerStart\.CheckpointJson Property

Gets the checkpoint to continue from, or null to start from the beginning\.

```csharp
public string? CheckpointJson { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.InputJson'></a>

## NodeWorkerStart\.InputJson Property

Gets the input of the job as JSON text, or null\.

```csharp
public string? InputJson { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.InputPaths'></a>

## NodeWorkerStart\.InputPaths Property

Gets the checked and unpacked files of each input of a step, by the name of the input, or null for a task\. They lie in the folder [Inputs](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.DirectoryName.Inputs 'DiGi\.Node\.UI\.Constants\.DirectoryName\.Inputs') of the job\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.IReadOnlyList<string>>? InputPaths { get; init; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.JobDirectory'></a>

## NodeWorkerStart\.JobDirectory Property

Gets the folder of the job, which stays closed to the job itself\.

```csharp
public string? JobDirectory { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.JobId'></a>

## NodeWorkerStart\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; init; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.MemoryMiB'></a>

## NodeWorkerStart\.MemoryMiB Property

Gets the memory limit in MiB\.

```csharp
public int MemoryMiB { get; init; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.NodeOutputCollector'></a>

## NodeWorkerStart\.NodeOutputCollector Property

Gets what takes the outputs of a step when it has finished, or null for a task\.

```csharp
internal DiGi.Node.UI.Classes.NodeOutputCollector? NodeOutputCollector { internal get; internal init; }
```

#### Property Value
[NodeOutputCollector](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputCollector 'DiGi\.Node\.UI\.Classes\.NodeOutputCollector')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.PackageManifest'></a>

## NodeWorkerStart\.PackageManifest Property

Gets the verified manifest of the package\.

```csharp
public DiGi.Node.Classes.PackageManifest? PackageManifest { get; init; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.Paths'></a>

## NodeWorkerStart\.Paths Property

Gets the place of each file of the package on this computer, by its path in the manifest\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,string>? Paths { get; init; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.SpeedSingle'></a>

## NodeWorkerStart\.SpeedSingle Property

Gets the score of this computer on one thread, or null when it was not measured\. It is only passed on with the measures\.

```csharp
public System.Nullable<int> SpeedSingle { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.Threads'></a>

## NodeWorkerStart\.Threads Property

Gets the number of threads the server granted\.

```csharp
public int Threads { get; init; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.NodeWorkerStart.WallClock'></a>

## NodeWorkerStart\.WallClock Property

Gets the longest time the job may run, without time asleep, or null for no limit\.

```csharp
public System.Nullable<System.TimeSpan> WallClock { get; init; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.SafeNativeHandle'></a>

## SafeNativeHandle Class

A handle of Windows that is closed exactly once\.

```csharp
internal sealed class SafeNativeHandle : Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Runtime\.ConstrainedExecution\.CriticalFinalizerObject](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.constrainedexecution.criticalfinalizerobject 'System\.Runtime\.ConstrainedExecution\.CriticalFinalizerObject') → [System\.Runtime\.InteropServices\.SafeHandle](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.safehandle 'System\.Runtime\.InteropServices\.SafeHandle') → [Microsoft\.Win32\.SafeHandles\.SafeHandleZeroOrMinusOneIsInvalid](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.safehandles.safehandlezeroorminusoneisinvalid 'Microsoft\.Win32\.SafeHandles\.SafeHandleZeroOrMinusOneIsInvalid') → SafeNativeHandle
### Constructors

<a name='DiGi.Node.UI.Classes.SafeNativeHandle.SafeNativeHandle()'></a>

## SafeNativeHandle\(\) Constructor

Initializes a new instance of the [SafeNativeHandle](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.SafeNativeHandle 'DiGi\.Node\.UI\.Classes\.SafeNativeHandle') class without a handle\.

```csharp
public SafeNativeHandle();
```
### Methods

<a name='DiGi.Node.UI.Classes.SafeNativeHandle.ReleaseHandle()'></a>

## SafeNativeHandle\.ReleaseHandle\(\) Method

When overridden in a derived class, executes the code required to free the handle\.

```csharp
protected override bool ReleaseHandle();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') if the handle is released successfully; otherwise, in the event of a catastrophic failure, [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\. In this case, it generates a releaseHandleFailed Managed Debugging Assistant\.

<a name='DiGi.Node.UI.Classes.SandboxToken'></a>

## SandboxToken Class

Reads from the token of a process which sandbox Windows really gave it\. The worker compiles this file too\.

```csharp
internal static class SandboxToken
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SandboxToken

<a name='DiGi.Node.UI.Classes.TeeStream'></a>

## TeeStream Class

Reads a stream and writes every byte it gives into a second one, so that content is checked and stored in one pass\. It closes neither of them\.

```csharp
internal sealed class TeeStream : System.IO.Stream
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.MarshalByRefObject](https://learn.microsoft.com/en-us/dotnet/api/system.marshalbyrefobject 'System\.MarshalByRefObject') → [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream') → TeeStream
### Constructors

<a name='DiGi.Node.UI.Classes.TeeStream.TeeStream(System.IO.Stream,System.IO.Stream,System.Func_bool_)'></a>

## TeeStream\(Stream, Stream, Func\<bool\>\) Constructor

Initializes a new instance of the [TeeStream](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream 'DiGi\.Node\.UI\.Classes\.TeeStream') class\.

```csharp
public TeeStream(System.IO.Stream stream_Source, System.IO.Stream stream_Target, System.Func<bool>? func_HasSpace=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.TeeStream.TeeStream(System.IO.Stream,System.IO.Stream,System.Func_bool_).stream_Source'></a>

`stream_Source` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The stream that is read\.

<a name='DiGi.Node.UI.Classes.TeeStream.TeeStream(System.IO.Stream,System.IO.Stream,System.Func_bool_).stream_Target'></a>

`stream_Target` [System\.IO\.Stream](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream 'System\.IO\.Stream')

The stream that gets what was read\.

<a name='DiGi.Node.UI.Classes.TeeStream.TeeStream(System.IO.Stream,System.IO.Stream,System.Func_bool_).func_HasSpace'></a>

`func_HasSpace` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System\.Func\`1')

Tells whether the disk still has room, or null\. Without room the next read throws an [System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')\.
### Properties

<a name='DiGi.Node.UI.Classes.TeeStream.CanRead'></a>

## TeeStream\.CanRead Property

When overridden in a derived class, gets a value indicating whether the current stream supports reading\.

```csharp
public override bool CanRead { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.TeeStream.CanSeek'></a>

## TeeStream\.CanSeek Property

When overridden in a derived class, gets a value indicating whether the current stream supports seeking\.

```csharp
public override bool CanSeek { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.TeeStream.CanWrite'></a>

## TeeStream\.CanWrite Property

When overridden in a derived class, gets a value indicating whether the current stream supports writing\.

```csharp
public override bool CanWrite { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.TeeStream.Length'></a>

## TeeStream\.Length Property

When overridden in a derived class, gets the length in bytes of the stream\.

```csharp
public override long Length { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
A class derived from [Stream](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/Stream 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/Stream') does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.TeeStream.Position'></a>

## TeeStream\.Position Property

When overridden in a derived class, gets or sets the position within the current stream\.

```csharp
public override long Position { get; set; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.
### Methods

<a name='DiGi.Node.UI.Classes.TeeStream.Flush()'></a>

## TeeStream\.Flush\(\) Method

When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device\.

```csharp
public override void Flush();
```

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

<a name='DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int)'></a>

## TeeStream\.Read\(byte\[\], int, int\) Method

When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read\.

```csharp
public override int Read(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. When this method returns, the buffer contains the specified byte array with the values between [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.offset') and \([offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.offset') \+ [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.count') \- 1\) replaced by the bytes read from the current source\.

<a name='DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.buffer') at which to begin storing the data read from the current stream\.

<a name='DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of bytes to be read from the current stream\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')  
The total number of bytes read into the buffer\. This can be less than the number of bytes requested if that many bytes are not currently available, or zero \(0\) if the end of the stream has been reached\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.count') is larger than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Read(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Read\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support reading\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.TeeStream.Seek(long,System.IO.SeekOrigin)'></a>

## TeeStream\.Seek\(long, SeekOrigin\) Method

When overridden in a derived class, sets the position within the current stream\.

```csharp
public override long Seek(long offset, System.IO.SeekOrigin origin);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.TeeStream.Seek(long,System.IO.SeekOrigin).offset'></a>

`offset` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

A byte offset relative to the [origin](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Seek(long,System.IO.SeekOrigin).origin 'DiGi\.Node\.UI\.Classes\.TeeStream\.Seek\(long, System\.IO\.SeekOrigin\)\.origin') parameter\.

<a name='DiGi.Node.UI.Classes.TeeStream.Seek(long,System.IO.SeekOrigin).origin'></a>

`origin` [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin')

A value of type [System\.IO\.SeekOrigin](https://learn.microsoft.com/en-us/dotnet/api/system.io.seekorigin 'System\.IO\.SeekOrigin') indicating the reference point used to obtain the new position\.

#### Returns
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')  
The new position within the current stream\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.TeeStream.SetLength(long)'></a>

## TeeStream\.SetLength\(long\) Method

When overridden in a derived class, sets the length of the current stream\.

```csharp
public override void SetLength(long value);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.TeeStream.SetLength(long).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The desired length of the current stream in bytes\.

#### Exceptions

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occurs\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
Methods were called after the stream was closed\.

<a name='DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int)'></a>

## TeeStream\.Write\(byte\[\], int, int\) Method

When overridden in a derived class, writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written\.

```csharp
public override void Write(byte[] buffer, int offset, int count);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).buffer'></a>

`buffer` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An array of bytes\. This method copies [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.count') bytes from [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.buffer') to the current stream\.

<a name='DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).offset'></a>

`offset` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The zero\-based byte offset in [buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.buffer') at which to begin copying bytes to the current stream\.

<a name='DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bytes to be written to the current stream\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The sum of [offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.offset') and [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.count') is greater than the buffer length\.

[System\.ArgumentNullException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentnullexception 'System\.ArgumentNullException')  
[buffer](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).buffer 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.buffer') is [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[offset](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).offset 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.offset') or [count](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.TeeStream.Write(byte[],int,int).count 'DiGi\.Node\.UI\.Classes\.TeeStream\.Write\(byte\[\], int, int\)\.count') is negative\.

[System\.IO\.IOException](https://learn.microsoft.com/en-us/dotnet/api/system.io.ioexception 'System\.IO\.IOException')  
An I/O error occured, such as the specified file cannot be found\.

[System\.NotSupportedException](https://learn.microsoft.com/en-us/dotnet/api/system.notsupportedexception 'System\.NotSupportedException')  
The stream does not support writing\.

[System\.ObjectDisposedException](https://learn.microsoft.com/en-us/dotnet/api/system.objectdisposedexception 'System\.ObjectDisposedException')  
[System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.write#system-io-stream-write(system-byte[]-system-int32-system-int32) 'System\.IO\.Stream\.Write\(System\.Byte\[\],System\.Int32,System\.Int32\)') was called after the stream was closed\.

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

<a name='DiGi.Node.UI.Classes.WindowsNodeMachine.BatteryPercent()'></a>

## WindowsNodeMachine\.BatteryPercent\(\) Method

Gets the charge of the battery\.

```csharp
public System.Nullable<int> BatteryPercent();
```

Implements [BatteryPercent\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeMachine.BatteryPercent() 'DiGi\.Node\.UI\.Interfaces\.INodeMachine\.BatteryPercent\(\)')

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The charge from 0 to 100, or null for a computer without a battery or when Windows does not say\.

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

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn'></a>

## WindowsNodeRunTurn Class

The turn of the Windows profiles of one computer \(15 §10\): a mutex the running profile holds and an event a waiting profile sets, both open to any signed\-in account\.

A mutex belongs to a thread, so one thread of its own holds it. A mutex whose holder ended without releasing it is taken over. While this profile waits, the event is set again every 30 seconds and the turn is taken as soon as it is free.

```csharp
public class WindowsNodeRunTurn : DiGi.Node.UI.Interfaces.INodeRunTurn, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsNodeRunTurn

Implements [INodeRunTurn](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.WindowsNodeRunTurn(string,string)'></a>

## WindowsNodeRunTurn\(string, string\) Constructor

Initializes a new instance of the [WindowsNodeRunTurn](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeRunTurn 'DiGi\.Node\.UI\.Classes\.WindowsNodeRunTurn') class\. Nothing is opened before the first [TryTake\(\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeRunTurn.TryTake() 'DiGi\.Node\.UI\.Classes\.WindowsNodeRunTurn\.TryTake\(\)')\.

```csharp
public WindowsNodeRunTurn(string? mutexName=null, string? eventName=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.WindowsNodeRunTurn(string,string).mutexName'></a>

`mutexName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the mutex, or null for [Run](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.ObjectName.Run 'DiGi\.Node\.UI\.Constants\.ObjectName\.Run')\.

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.WindowsNodeRunTurn(string,string).eventName'></a>

`eventName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the event, or null for [RunWaiting](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.ObjectName.RunWaiting 'DiGi\.Node\.UI\.Constants\.ObjectName\.RunWaiting')\.
### Properties

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.IsHeld'></a>

## WindowsNodeRunTurn\.IsHeld Property

Gets whether this profile has the turn\.

```csharp
public bool IsHeld { get; }
```

Implements [IsHeld](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn.IsHeld 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn\.IsHeld')

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.IsRequested'></a>

## WindowsNodeRunTurn\.IsRequested Property

Gets whether another profile waits for the turn\.

```csharp
public bool IsRequested { get; }
```

Implements [IsRequested](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn.IsRequested 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn\.IsRequested')

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.Dispose()'></a>

## WindowsNodeRunTurn\.Dispose\(\) Method

Gives the turn up and ends the thread\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.Release()'></a>

## WindowsNodeRunTurn\.Release\(\) Method

Gives the turn up\.

```csharp
public void Release();
```

Implements [Release\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn.Release() 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn\.Release\(\)')

<a name='DiGi.Node.UI.Classes.WindowsNodeRunTurn.TryTake()'></a>

## WindowsNodeRunTurn\.TryTake\(\) Method

Takes the turn when nobody has it, and says to the holder that this profile waits when somebody has\.

```csharp
public bool TryTake();
```

Implements [TryTake\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeRunTurn.TryTake() 'DiGi\.Node\.UI\.Interfaces\.INodeRunTurn\.TryTake\(\)')

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when this profile has the turn now\.

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster'></a>

## WindowsNodeToaster Class

The toasts of Windows\. The first toast registers the application under HKCU \(no admin\), so create it only in the running application\.

A click reaches [Activated](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeToaster.Activated 'DiGi\.Node\.UI\.Classes\.WindowsNodeToaster\.Activated') while this process runs; after it ended a click starts nothing.

```csharp
public sealed class WindowsNodeToaster : DiGi.Node.UI.Interfaces.INodeToaster, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsNodeToaster

Implements [INodeToaster](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeToaster 'DiGi\.Node\.UI\.Interfaces\.INodeToaster'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.WindowsNodeToaster(string)'></a>

## WindowsNodeToaster\(string\) Constructor

Initializes a new instance of the [WindowsNodeToaster](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeToaster 'DiGi\.Node\.UI\.Classes\.WindowsNodeToaster') class\. Nothing is registered yet\.

```csharp
public WindowsNodeToaster(string? applicationUserModelId=null);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.WindowsNodeToaster(string).applicationUserModelId'></a>

`applicationUserModelId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The application user model id, or null for [ApplicationUserModelId](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.RegistryName.ApplicationUserModelId 'DiGi\.Node\.UI\.Constants\.RegistryName\.ApplicationUserModelId')\.
### Methods

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.Dispose()'></a>

## WindowsNodeToaster\.Dispose\(\) Method

Forgets the shown toasts\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.Show(string)'></a>

## WindowsNodeToaster\.Show\(string\) Method

Shows one toast\. A failure is logged and never thrown\.

```csharp
public bool Show(string? toastXml);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.Show(string).toastXml'></a>

`toastXml` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The XML document of the toast\.

Implements [Show\(string\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeToaster.Show(string) 'DiGi\.Node\.UI\.Interfaces\.INodeToaster\.Show\(string\)')

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when Windows took the toast\.
### Events

<a name='DiGi.Node.UI.Classes.WindowsNodeToaster.Activated'></a>

## WindowsNodeToaster\.Activated Event

Occurs when the user clicks a toast or its Open button, with the id of the event\.

```csharp
public event EventHandler<Guid>? Activated;
```

Implements [Activated](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeToaster.Activated 'DiGi\.Node\.UI\.Interfaces\.INodeToaster\.Activated')

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker'></a>

## WindowsNodeWorker Class

A job that runs in its sandbox\. Everything the worker writes counts as hostile: its lines are checked, limited in size and slowed down, and reported a few times a second whatever it sends\.

```csharp
internal sealed class WindowsNodeWorker : DiGi.Node.UI.Interfaces.INodeWorker, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsNodeWorker

Implements [INodeWorker](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker 'DiGi\.Node\.UI\.Interfaces\.INodeWorker'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan)'></a>

## WindowsNodeWorker\(NodeSandbox, NodeSandboxMode, int, Nullable\<int\>, bool, Nullable\<TimeSpan\>, TimeSpan\) Constructor

Initializes a new instance of the [WindowsNodeWorker](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorker 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorker') class\.

```csharp
public WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox nodeSandbox, DiGi.Node.Enums.NodeSandboxMode nodeSandboxMode, int threads, System.Nullable<int> speedSingle, bool usesGpu, System.Nullable<System.TimeSpan> wallClock, System.TimeSpan cancelGrace);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).nodeSandbox'></a>

`nodeSandbox` [NodeSandbox](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeSandbox 'DiGi\.Node\.UI\.Classes\.NodeSandbox')

The sandbox with the process\. This object disposes it\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).nodeSandboxMode'></a>

`nodeSandboxMode` [DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

The sandbox the worker has to report\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads the job got\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).speedSingle'></a>

`speedSingle` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The score of this computer on one thread, for the measures, or null\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).usesGpu'></a>

`usesGpu` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the job uses the graphics processor\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).wallClock'></a>

`wallClock` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The longest run, without time asleep, or null\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.WindowsNodeWorker(DiGi.Node.UI.Classes.NodeSandbox,DiGi.Node.Enums.NodeSandboxMode,int,System.Nullable_int_,bool,System.Nullable_System.TimeSpan_,System.TimeSpan).cancelGrace'></a>

`cancelGrace` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The time between asking the job to stop at its time limit and ending it\.
### Properties

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.AllowOnBattery'></a>

## WindowsNodeWorker\.AllowOnBattery Property

Gets whether the signed manifest lets the job run on battery\. It can only forbid \(08 §5\.1\)\.

```csharp
public bool AllowOnBattery { get; init; }
```

Implements [AllowOnBattery](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.AllowOnBattery 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.AllowOnBattery')

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Completion'></a>

## WindowsNodeWorker\.Completion Property

Gets the task that ends when the job ends, with how it ended\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWorkerOutcome> Completion { get; }
```

Implements [Completion](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.Completion 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.Completion')

#### Property Value
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.ErrorText'></a>

## WindowsNodeWorker\.ErrorText Property

Gets the end of what the worker wrote to its error output\. It is text of the job and is never trusted\.

```csharp
public string ErrorText { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.IsCollecting'></a>

## WindowsNodeWorker\.IsCollecting Property

Gets whether the job has given its result and only its outputs are still taken\. Nothing of it runs anymore, so there is little to gain by stopping it\.

```csharp
public bool IsCollecting { get; }
```

Implements [IsCollecting](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.IsCollecting 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.IsCollecting')

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.NodeOutputCollector'></a>

## WindowsNodeWorker\.NodeOutputCollector Property

Gets what takes the outputs of a step when it has finished, or null for a task\.

```csharp
public DiGi.Node.UI.Classes.NodeOutputCollector? NodeOutputCollector { get; init; }
```

#### Property Value
[NodeOutputCollector](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutputCollector 'DiGi\.Node\.UI\.Classes\.NodeOutputCollector')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.NodeSandboxMode'></a>

## WindowsNodeWorker\.NodeSandboxMode Property

Gets the sandbox the job runs in, as Windows applied it\.

```csharp
public DiGi.Node.Enums.NodeSandboxMode NodeSandboxMode { get; }
```

Implements [NodeSandboxMode](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.NodeSandboxMode 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.NodeSandboxMode')

#### Property Value
[DiGi\.Node\.Enums\.NodeSandboxMode](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesandboxmode 'DiGi\.Node\.Enums\.NodeSandboxMode')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.OutputNames'></a>

## WindowsNodeWorker\.OutputNames Property

Gets the names of the outputs the manifest declares; none for a task\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> OutputNames { get; init; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Outputs'></a>

## WindowsNodeWorker\.Outputs Property

Gets the output files the worker told so far, in their order\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.UI.Classes.NodeWorkerMessage> Outputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeWorkerMessage](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerMessage 'DiGi\.Node\.UI\.Classes\.NodeWorkerMessage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.ProcessId'></a>

## WindowsNodeWorker\.ProcessId Property

Gets the number of the process\.

```csharp
public int ProcessId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.UsesGpu'></a>

## WindowsNodeWorker\.UsesGpu Property

Gets whether the job uses the graphics processor\.

```csharp
public bool UsesGpu { get; }
```

Implements [UsesGpu](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.UsesGpu 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.UsesGpu')

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Cancel()'></a>

## WindowsNodeWorker\.Cancel\(\) Method

Asks the job to stop by itself; it may answer with a last checkpoint\.

```csharp
public void Cancel();
```

Implements [Cancel\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.Cancel() 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.Cancel\(\)')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Dispose()'></a>

## WindowsNodeWorker\.Dispose\(\) Method

Performs application\-defined tasks associated with freeing, releasing, or resetting unmanaged resources\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Kill()'></a>

## WindowsNodeWorker\.Kill\(\) Method

Ends the job at once, whatever its code does\.

```csharp
public void Kill();
```

Implements [Kill\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.Kill() 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.Kill\(\)')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Run(string)'></a>

## WindowsNodeWorker\.Run\(string\) Method

Sends the job to the resumed process and follows it to its end\. Called once\.

```csharp
public void Run(string line);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Run(string).line'></a>

`line` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The line that says what to run\.
### Events

<a name='DiGi.Node.UI.Classes.WindowsNodeWorker.Reported'></a>

## WindowsNodeWorker\.Reported Event

Occurs when the job reports progress, log lines or a checkpoint\. It is raised on any thread\.

```csharp
public event EventHandler<NodeWorkerReport>? Reported;
```

Implements [Reported](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker.Reported 'DiGi\.Node\.UI\.Interfaces\.INodeWorker\.Reported')

#### Event Type
[System\.EventHandler&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')[NodeWorkerReport](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerReport 'DiGi\.Node\.UI\.Classes\.NodeWorkerReport')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.eventhandler-1 'System\.EventHandler\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost'></a>

## WindowsNodeWorkerHost Class

Runs the packages of claimed jobs: gets them from the package cache and starts them with the launcher\.

```csharp
internal sealed class WindowsNodeWorkerHost : DiGi.Node.UI.Interfaces.INodeWorkerHost, System.IDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → WindowsNodeWorkerHost

Implements [INodeWorkerHost](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost'), [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Constructors

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string)'></a>

## WindowsNodeWorkerHost\(NodeWorkerLauncher, NodePackageCache, NodeArtifactCache, NodeCanary, string, int, string\) Constructor

Initializes a new instance of the [WindowsNodeWorkerHost](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorkerHost 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorkerHost') class\.

```csharp
public WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher nodeWorkerLauncher, DiGi.Node.UI.Classes.NodePackageCache nodePackageCache, DiGi.Node.UI.Classes.NodeArtifactCache nodeArtifactCache, DiGi.Node.UI.Classes.NodeCanary nodeCanary, string path_Canary, int cpuPercent, string? workerVersion);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).nodeWorkerLauncher'></a>

`nodeWorkerLauncher` [NodeWorkerLauncher](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerLauncher 'DiGi\.Node\.UI\.Classes\.NodeWorkerLauncher')

Starts the workers; the host disposes it\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).nodePackageCache'></a>

`nodePackageCache` [NodePackageCache](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodePackageCache 'DiGi\.Node\.UI\.Classes\.NodePackageCache')

Holds the packages; the host disposes it\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).nodeArtifactCache'></a>

`nodeArtifactCache` [NodeArtifactCache](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeArtifactCache 'DiGi\.Node\.UI\.Classes\.NodeArtifactCache')

Holds the input files; the host disposes it\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).nodeCanary'></a>

`nodeCanary` [NodeCanary](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeCanary 'DiGi\.Node\.UI\.Classes\.NodeCanary')

The self\-check of the sandbox\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).path_Canary'></a>

`path_Canary` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package of the self\-check that came with the tray\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The processor share of all jobs together until [SetCpuPercent\(int\)](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeWorkerHost.SetCpuPercent(int) 'DiGi\.Node\.UI\.Classes\.WindowsNodeWorkerHost\.SetCpuPercent\(int\)') is called\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WindowsNodeWorkerHost(DiGi.Node.UI.Classes.NodeWorkerLauncher,DiGi.Node.UI.Classes.NodePackageCache,DiGi.Node.UI.Classes.NodeArtifactCache,DiGi.Node.UI.Classes.NodeCanary,string,int,string).workerVersion'></a>

`workerVersion` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the worker, or null when unknown\.
### Properties

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.HttpClient'></a>

## WindowsNodeWorkerHost\.HttpClient Property

Gets the connection the packages are downloaded with, or null when it belongs to somebody else\. It ends with the host\.

```csharp
public System.Net.Http.HttpClient? HttpClient { get; init; }
```

#### Property Value
[System\.Net\.Http\.HttpClient](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient 'System\.Net\.Http\.HttpClient')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.NodeOutboxStore'></a>

## WindowsNodeWorkerHost\.NodeOutboxStore Property

Gets where the outputs of steps wait\. Without it no step starts\.

```csharp
public DiGi.Node.UI.Classes.NodeOutboxStore? NodeOutboxStore { get; init; }
```

#### Property Value
[NodeOutboxStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeOutboxStore 'DiGi\.Node\.UI\.Classes\.NodeOutboxStore')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.RuntimeApi'></a>

## WindowsNodeWorkerHost\.RuntimeApi Property

Gets the version of the runtime contract a package can use, or null when unknown\.

```csharp
public System.Nullable<int> RuntimeApi { get; }
```

Implements [RuntimeApi](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.RuntimeApi 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.RuntimeApi')

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.SandboxOk'></a>

## WindowsNodeWorkerHost\.SandboxOk Property

Gets the result of the last sandbox self\-check: null before one ran\. Only true lets the tray claim a job\.

```csharp
public System.Nullable<bool> SandboxOk { get; private set; }
```

Implements [SandboxOk](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.SandboxOk 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.SandboxOk')

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.SpeedSingle'></a>

## WindowsNodeWorkerHost\.SpeedSingle Property

Gets or sets the score of this computer on one thread, or null\. It goes out with the measures of every job started from now on\.

```csharp
public System.Nullable<int> SpeedSingle { get; set; }
```

Implements [SpeedSingle](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.SpeedSingle 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.SpeedSingle')

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.WorkerVersion'></a>

## WindowsNodeWorkerHost\.WorkerVersion Property

Gets the version of the worker, or null when unknown\.

```csharp
public string? WorkerVersion { get; }
```

Implements [WorkerVersion](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.WorkerVersion 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.WorkerVersion')

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.CheckSandboxAsync(System.Threading.CancellationToken)'></a>

## WindowsNodeWorkerHost\.CheckSandboxAsync\(CancellationToken\) Method

Checks that the sandbox stops what it has to stop, and sets [SandboxOk](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.SandboxOk 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.SandboxOk') \(07 §4\.3\)\. Called after the leftover profiles are deleted and before any job is claimed, and again later while the answer is not true\.

```csharp
public System.Threading.Tasks.Task CheckSandboxAsync(System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.CheckSandboxAsync(System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the check\.

Implements [CheckSandboxAsync\(CancellationToken\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.CheckSandboxAsync(System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.CheckSandboxAsync\(System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task 'System\.Threading\.Tasks\.Task')  
A task that ends with the check\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.DeleteLeftoverProfiles()'></a>

## WindowsNodeWorkerHost\.DeleteLeftoverProfiles\(\) Method

Deletes the sandbox profiles \(DiGi\.Node\.Worker\.\*\) that workers of an earlier run left behind\. Called once, before any worker starts \(08 §8\)\.

```csharp
public void DeleteLeftoverProfiles();
```

Implements [DeleteLeftoverProfiles\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.DeleteLeftoverProfiles() 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.DeleteLeftoverProfiles\(\)')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.Dispose()'></a>

## WindowsNodeWorkerHost\.Dispose\(\) Method

Ends every worker at once\.

```csharp
public void Dispose();
```

Implements [Dispose\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable.dispose 'System\.IDisposable\.Dispose')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken)'></a>

## WindowsNodeWorkerHost\.MeasureAsync\(int, CancellationToken\) Method

Measures the speed of the computer in the sandbox, within the processor share of the jobs \(04 §3\.2\)\. It takes about 5 seconds\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.BenchmarkSpecification?> MeasureAsync(int threads, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken).threads'></a>

`threads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of threads jobs may use\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that ends the measurement at once\.

Implements [MeasureAsync\(int, CancellationToken\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.MeasureAsync(int,System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.MeasureAsync\(int, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.BenchmarkSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.benchmarkspecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task with the scores, without a time, or null when there is no valid score or it was cancelled\. It ends after the processors are free again\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken)'></a>

## WindowsNodeWorkerHost\.PrepareAsync\(NodeJobClaimResult, string, NodeJobToken, CancellationToken\) Method

Gets the package of a claimed job and its inputs ready to run: downloaded, verified and unpacked\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Classes.NodeWorkerOutcome?> PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, string jobDirectory, DiGi.Node.UI.Classes.NodeJobToken nodeJobToken, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).nodeJobToken'></a>

`nodeJobToken` [NodeJobToken](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeJobToken 'DiGi\.Node\.UI\.Classes\.NodeJobToken')

The newest token of the job, which the inputs are downloaded with\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the work\.

Implements [PrepareAsync\(NodeJobClaimResult, string, NodeJobToken, CancellationToken\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.PrepareAsync(DiGi.Node.Classes.NodeJobClaimResult,string,DiGi.Node.UI.Classes.NodeJobToken,System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.PrepareAsync\(DiGi\.Node\.Classes\.NodeJobClaimResult, string, DiGi\.Node\.UI\.Classes\.NodeJobToken, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkerOutcome](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.NodeWorkerOutcome 'DiGi\.Node\.UI\.Classes\.NodeWorkerOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
null when the job can start, else how the job ends without having run, for example a rejected package\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.SetCpuPercent(int)'></a>

## WindowsNodeWorkerHost\.SetCpuPercent\(int\) Method

Sets the processor share of all jobs together, now and for later jobs\. What one job leaves unused, another one can use \(06 §3\.2\)\.

```csharp
public void SetCpuPercent(int cpuPercent);
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.SetCpuPercent(int).cpuPercent'></a>

`cpuPercent` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The share of the whole machine, 1 to 100\.

Implements [SetCpuPercent\(int\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.SetCpuPercent(int) 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.SetCpuPercent\(int\)')

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken)'></a>

## WindowsNodeWorkerHost\.StartAsync\(NodeJobClaimResult, string, string, CancellationToken\) Method

Starts a worker for a prepared job inside its limits\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.UI.Interfaces.INodeWorker?> StartAsync(DiGi.Node.Classes.NodeJobClaimResult nodeJobClaimResult, string jobDirectory, string? checkpointJson, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).nodeJobClaimResult'></a>

`nodeJobClaimResult` [DiGi\.Node\.Classes\.NodeJobClaimResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobclaimresult 'DiGi\.Node\.Classes\.NodeJobClaimResult')

The claimed job\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).jobDirectory'></a>

`jobDirectory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The folder of the job\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The checkpoint to continue from, or null to start from the beginning\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the start\.

Implements [StartAsync\(NodeJobClaimResult, string, string, CancellationToken\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.StartAsync(DiGi.Node.Classes.NodeJobClaimResult,string,string,System.Threading.CancellationToken) 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.StartAsync\(DiGi\.Node\.Classes\.NodeJobClaimResult, string, string, System\.Threading\.CancellationToken\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[INodeWorker](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorker 'DiGi\.Node\.UI\.Interfaces\.INodeWorker')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The running worker, or null when it could not be started\.

<a name='DiGi.Node.UI.Classes.WindowsNodeWorkerHost.Sweep()'></a>

## WindowsNodeWorkerHost\.Sweep\(\) Method

Deletes cached packages and input files that nobody used for a long time or that have no room \(08 §8\)\. Called at the start and once a day\.

```csharp
public void Sweep();
```

Implements [Sweep\(\)](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeWorkerHost.Sweep() 'DiGi\.Node\.UI\.Interfaces\.INodeWorkerHost\.Sweep\(\)')