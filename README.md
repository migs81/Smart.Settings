# 📚 Smart.Settings

## 📝 Description

A lightweight .NET library for managing strongly typed application settings with JSON serialization.

## ✨ Features

- Strongly typed settings through `ISettings`
- Separate User and Machine scopes
- Centralized settings registration
- Prevents duplicate registrations for the same application and scope
- JSON-based storage using `System.Text.Json`
- Reset settings to their default values
- Exposes the settings file path
- Minimal dependencies

## 🛠️ Prerequisites

- .NET Standard 2.0, .NET 8.0 or .NET 10.0

## 📦 Installation

```bash
git clone https://github.com/migs81/Smart.Settings.git
cd Smart.Settings
dotnet build
```

## 🚀 Usage

Define a settings model implementing `ISettings`:

```csharp
public class AppSettings : ISettings
{
    public string Theme { get; set; } = "System";
    public bool EnableLogging { get; set; } = true;
}
```

Register the settings with an application name and scope:

```csharp
var userSettings = SettingsManager.Register<AppSettings>(
    "MyApplication",
    Scope.User);
```

Access and modify the settings:

```csharp
// Modify settings
userSettings.Values.Theme = "Dark";

// Save settings
userSettings.Save();

// Reload settings
userSettings.Load();

// Reset settings to default values
userSettings.Reset();
```

### Machine Settings

Machine settings can be registered in the same way:

```csharp
var machineSettings = SettingsManager.Register<AppSettings>(
    "MyApplication",
    Scope.Machine);
```

User and Machine settings can use the same application name but are stored separately.

## 📂 Project Structure

```text
Smart.Settings/
├── src/
│   └── Smart.Settings/             # Core library
├── tests/
│   └── Smart.Settings.UnitTests/   # Unit tests
└── README.md                       # This file
```

## 📄 License

This project is licensed under the [MIT License](LICENSE).