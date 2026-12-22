#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.UI.Interfaces.INodeKey'></a>

## INodeKey Interface

A node key held by Windows\. It signs; its private part cannot be exported\.

```csharp
public interface INodeKey : System.IDisposable
```

Derived  
↳ [CngNodeKey](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.CngNodeKey 'DiGi\.Node\.UI\.Classes\.CngNodeKey')

Implements [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable')
### Properties

<a name='DiGi.Node.UI.Interfaces.INodeKey.KeyKind'></a>

## INodeKey\.KeyKind Property

Gets where the key is kept\.

```csharp
DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.UI.Interfaces.INodeKey.Name'></a>

## INodeKey\.Name Property

Gets the name of the key in the Windows key storage\.

```csharp
string Name { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Interfaces.INodeKey.PublicKey'></a>

## INodeKey\.PublicKey Property

Gets the public key as a Base64 SubjectPublicKeyInfo, the form the server reads\.

```csharp
string PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeKey.Sign(byte[])'></a>

## INodeKey\.Sign\(byte\[\]\) Method

Signs the bytes with ECDSA P\-256 and SHA\-256 in the IEEE P1363 encoding \(64 bytes\)\.

```csharp
byte[]? Sign(byte[]? bytes);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKey.Sign(byte[]).bytes'></a>

`bytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The bytes to sign\.

#### Returns
[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
The signature, or null when the bytes are null or Windows refuses to sign\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore'></a>

## INodeKeyStore Interface

The place node keys are created, opened and deleted\.

```csharp
public interface INodeKeyStore
```

Derived  
↳ [CngNodeKeyStore](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.CngNodeKeyStore 'DiGi\.Node\.UI\.Classes\.CngNodeKeyStore')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Create(string)'></a>

## INodeKeyStore\.Create\(string\) Method

Creates a new key with export disabled, in the TPM when one is present, else in the software key storage\.

```csharp
DiGi.Node.UI.Interfaces.INodeKey? Create(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Create(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key; a key of this name must not exist yet\.

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when Windows could not create it\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Delete(string)'></a>

## INodeKeyStore\.Delete\(string\) Method

Deletes a key from whichever storage holds it\.

```csharp
bool Delete(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Delete(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
true when no key of this name is left\.

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Open(string)'></a>

## INodeKeyStore\.Open\(string\) Method

Opens an existing key\.

```csharp
DiGi.Node.UI.Interfaces.INodeKey? Open(string? name);
```
#### Parameters

<a name='DiGi.Node.UI.Interfaces.INodeKeyStore.Open(string).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the key\.

#### Returns
[INodeKey](DiGi.Node.UI.Interfaces.md#DiGi.Node.UI.Interfaces.INodeKey 'DiGi\.Node\.UI\.Interfaces\.INodeKey')  
The key, or null when there is none of this name or it cannot be opened\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine'></a>

## INodeMachine Interface

What the tray reads about the computer it runs on\. A value Windows does not give is null\.

```csharp
public interface INodeMachine
```

Derived  
↳ [WindowsNodeMachine](DiGi.Node.UI.Classes.md#DiGi.Node.UI.Classes.WindowsNodeMachine 'DiGi\.Node\.UI\.Classes\.WindowsNodeMachine')
### Methods

<a name='DiGi.Node.UI.Interfaces.INodeMachine.AvailableMemoryMiB()'></a>

## INodeMachine\.AvailableMemoryMiB\(\) Method

Gets the physical memory that is free now\.

```csharp
System.Nullable<int> AvailableMemoryMiB();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The memory in MiB, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.CpuPercent()'></a>

## INodeMachine\.CpuPercent\(\) Method

Gets the processor use of the whole machine, all programs together, averaged over at least 5 seconds since the last value\.

```csharp
System.Nullable<int> CpuPercent();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The use from 0 to 100, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.IdleTime()'></a>

## INodeMachine\.IdleTime\(\) Method

Gets the time since the last keyboard or mouse input of the user\.

```csharp
System.Nullable<System.TimeSpan> IdleTime();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.IsOnBattery()'></a>

## INodeMachine\.IsOnBattery\(\) Method

Gets whether the computer runs on battery\.

```csharp
System.Nullable<bool> IsOnBattery();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
true on battery, false on mains power and for a computer without a battery, or null when Windows does not say\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.OsBuild()'></a>

## INodeMachine\.OsBuild\(\) Method

Gets the build number of Windows\.

```csharp
System.Nullable<int> OsBuild();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The build, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.OsUpdatedAt()'></a>

## INodeMachine\.OsUpdatedAt\(\) Method

Gets the day of the last Windows quality update\.

```csharp
System.Nullable<System.DateTimeOffset> OsUpdatedAt();
```

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The time of the installation, or null when it cannot be read\.

<a name='DiGi.Node.UI.Interfaces.INodeMachine.Specification()'></a>

## INodeMachine\.Specification\(\) Method

Gets the description of the computer\. It reads the hardware, so it can take a second\.

```csharp
DiGi.Node.Classes.NodeSpecification? Specification();
```

#### Returns
[DiGi\.Node\.Classes\.NodeSpecification](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodespecification 'DiGi\.Node\.Classes\.NodeSpecification')  
The description, or null when nothing can be read\.