using System.Text.Json;
using Smart.Settings.Core;
using SmartSettings = Smart.Settings.Core.Settings;

namespace Smart.Settings.UnitTests;

public class TestSettings : ISettings
{
    public string Name { get; set; } = "Default";
    public bool Enabled { get; set; } = true;
}

[Collection("Settings")]
public class SettingsLoadTests
{
    private const string ApplicationName = "Smart.Settings.UnitTests";
    private readonly Store<TestSettings> _store;
    private readonly string _filepath;

    public SettingsLoadTests()
    {
        SmartSettings.Initialize(ApplicationName);
        _store = Settings<TestSettings>.User;

        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            ApplicationName);

        _filepath = Path.Combine(directory, "settings.json");
    }
    
    private void WriteSettings(TestSettings settings)
    {
        var json = JsonSerializer.Serialize(settings);
        WriteJson(json);
    }

    private void WriteJson(string json)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filepath)!);
        File.WriteAllText(_filepath, json);
    }

    private void DeleteSettingsFile()
    {
        if (File.Exists(_filepath))
            File.Delete(_filepath);
    }

    [Fact]
    public void Load_WithExistingFile_ShouldLoadSettings()
    {
        // arrange
        var expected = new TestSettings
        {
            Name = "Test",
            Enabled = false
        };

        WriteSettings(expected);

        // act
        _store.Load();

        // assert
        Assert.Equal(expected.Name, _store.Current.Name);
        Assert.Equal(expected.Enabled, _store.Current.Enabled);
    }

    [Fact]
    public void Load_WithMissingFile_ShouldCreateDefaultSettings()
    {
        // arrange
        DeleteSettingsFile();

        _store.Current.Name = "Modified";
        _store.Current.Enabled = false;

        // act
        _store.Load();

        // assert
        Assert.Equal("Default", _store.Current.Name);
        Assert.True(_store.Current.Enabled);
    }

    [Fact]
    public void Load_WithInvalidJson_ShouldThrow()
    {
        // arrange
        WriteJson("{ invalid json }");

        // act & Assert
        Assert.Throws<JsonException>(() => _store.Load());
    }

    [Fact]
    public void Load_WithEmptyFile_ShouldThrow()
    {
        // arrange
        WriteJson("");

        // act & Assert
        Assert.Throws<JsonException>(() => _store.Load());
    }

    [Fact]
    public void Load_WithNullDeserializationResult_ShouldCreateDefaultSettings()
    {
        // arrange
        WriteJson("null");

        // act
        _store.Load();

        // assert
        Assert.Equal("Default", _store.Current.Name);
        Assert.True(_store.Current.Enabled);
    }

    [Fact]
    public void Load_WhenCalled_ShouldOverwriteCurrentValues()
    {
        // arrange
        WriteSettings(new TestSettings
        {
            Name = "Loaded",
            Enabled = false
        });

        _store.Current.Name = "Modified";
        _store.Current.Enabled = true;

        // act
        _store.Load();

        // assert
        Assert.Equal("Loaded", _store.Current.Name);
        Assert.False(_store.Current.Enabled);
    }
}
