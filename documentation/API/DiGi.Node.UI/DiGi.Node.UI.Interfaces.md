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