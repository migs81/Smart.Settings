# 📚 Smart.Settings

## 📝 Description

A lightweight .NET library for managing strongly typed application settings with JSON serialization.

## ✨ Features

- Strongly typed settings through `ISettings`
- Separate User and Machine scopes
- JSON-based storage using `System.Text.Json`
- Automatic loading and saving of settings
- Reset settings to their default values
- Lazy initialization of settings stores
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

Define a settings model implementing the interface `ISettings`:

```csharp
public class AppSettings : ISettings
{
    public string Theme { get; set; } = "System";
    public bool EnableLogging { get; set; } = true;
}
```

Initialize the settings system with the application name:

```csharp
SettingsManager.Initialize("MyApplication");
```

Access User or Machine settings:

```csharp
var settings = Settings<AppSettings>.User;

// Modify settings
settings.Current.Theme = "Dark";

// Save settings
settings.Save();

// Reload settings
settings.Load();

// Reset settings
settings.Reset();
```

or like:
```csharp
Settings<AppSettings>.User.Load();
Settings<AppSettings>.User.Current.Theme = "Dark";
settings.Save();
```

Machine settings can be accessed in the same way:

```csharp
var settings = Settings<AppSettings>.Machine;
```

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