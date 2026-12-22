#### [DiGi\.Node\.Worker](DiGi.Node.Worker.Overview.md 'DiGi\.Node\.Worker\.Overview')

## DiGi\.Node\.Worker Namespace
### Classes

<a name='DiGi.Node.Worker.NativeMethods'></a>

## NativeMethods Class

The Windows functions of the worker\.

```csharp
internal static class NativeMethods
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NativeMethods

<a name='DiGi.Node.Worker.Program'></a>

## Program Class

Runs one job and ends\. It is started by the tray inside the sandbox and talks to it in JSON lines \(06 §3\)\.

```csharp
internal static class Program
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Program

<a name='DiGi.Node.Worker.Query'></a>

## Query Class

```csharp
internal static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.Worker.Query.IsOutOfMemory(System.Exception)'></a>

## Query\.IsOutOfMemory\(Exception\) Method

Gets whether an exception, or one it wraps, says that there was no more memory\.

```csharp
internal static bool IsOutOfMemory(System.Exception? exception);
```
#### Parameters

<a name='DiGi.Node.Worker.Query.IsOutOfMemory(System.Exception).exception'></a>

`exception` [System\.Exception](https://learn.microsoft.com/en-us/dotnet/api/system.exception 'System\.Exception')

The exception, or null\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the memory was short\.

<a name='DiGi.Node.Worker.Query.LogText(string,object[])'></a>

## Query\.LogText\(string, object\[\]\) Method

Gets a message template with its named placeholders replaced by the values, in order\. A placeholder without a value stays as it is\.

```csharp
internal static string LogText(string? template, object?[]? values);
```
#### Parameters

<a name='DiGi.Node.Worker.Query.LogText(string,object[]).template'></a>

`template` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The template, for example "Read \{Count\} buildings"\.

<a name='DiGi.Node.Worker.Query.LogText(string,object[]).values'></a>

`values` [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The values, or null\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text\.