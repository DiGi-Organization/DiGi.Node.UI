#### [DiGi\.Node\.UI](DiGi.Node.UI.Overview.md 'DiGi\.Node\.UI\.Overview')

## DiGi\.Node\.UI\.Constants Namespace
### Classes

<a name='DiGi.Node.UI.Constants.Address'></a>

## Address Class

The web addresses the tray application opens\.

```csharp
public static class Address
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Address
### Fields

<a name='DiGi.Node.UI.Constants.Address.Nodes'></a>

## Address\.Nodes Field

The page that lists the machines of the signed\-in user\.

```csharp
public const string Nodes = "https://gis.digiproject.uk/settings/nodes";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.Argument'></a>

## Argument Class

The command line arguments of the tray application\.

```csharp
public static class Argument
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Argument
### Fields

<a name='DiGi.Node.UI.Constants.Argument.Autostart'></a>

## Argument\.Autostart Field

The argument the Run entry carries: Windows started the application, so the window is not shown\.

```csharp
public const string Autostart = "--autostart";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.DirectoryName'></a>

## DirectoryName Class

The names of the folders of the tray application\.

```csharp
public static class DirectoryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → DirectoryName
### Fields

<a name='DiGi.Node.UI.Constants.DirectoryName.Data'></a>

## DirectoryName\.Data Field

The data folder under the local application data of the user\. It is separate from the install folder, which a repair or an uninstall deletes \(D6\)\.

```csharp
public const string Data = "DiGi.Node.Data";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName'></a>

## FileName Class

The names of the files in the data folder\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.Node.UI.Constants.FileName.Identity'></a>

## FileName\.Identity Field

The node id and the names of the node keys; it holds no secret\.

```csharp
public const string Identity = "identity.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.FileName.Settings'></a>

## FileName\.Settings Field

The settings of the tray application; it holds no secret\.

```csharp
public const string Settings = "settings.json";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName'></a>

## RegistryName Class

The registry names the tray application uses under HKEY\_CURRENT\_USER\.

```csharp
public static class RegistryName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → RegistryName
### Fields

<a name='DiGi.Node.UI.Constants.RegistryName.RunSubKey'></a>

## RegistryName\.RunSubKey Field

The sub key whose values Windows starts when the user signs in\.

```csharp
public const string RunSubKey = "Software\Microsoft\Windows\CurrentVersion\Run";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.RegistryName.RunValue'></a>

## RegistryName\.RunValue Field

The name of the value of this application in [RunSubKey](DiGi.Node.UI.Constants.md#DiGi.Node.UI.Constants.RegistryName.RunSubKey 'DiGi\.Node\.UI\.Constants\.RegistryName\.RunSubKey')\.

```csharp
public const string RunValue = "DiGi.Node.UI";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.UI.Constants.ResourceName'></a>

## ResourceName Class

The resources embedded in the tray application\.

```csharp
public static class ResourceName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → ResourceName
### Fields

<a name='DiGi.Node.UI.Constants.ResourceName.Icon'></a>

## ResourceName\.Icon Field

The pack address of the tray and application icon\.

```csharp
public const string Icon = "pack://application:,,,/DiGi.Node.UI;component/Resources/DiGi.Node.ico";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')