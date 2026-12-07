using System.Text.Json;
using Smart.Settings.Core;
using SmartSettings = Smart.Settings.Core.Settings;

namespace Smart.Settings.UnitTests;

[Collection("Settings")]
public class SettingsSaveTests
{
    private const string ApplicationName = "Smart.Settings.UnitTests";
    private readonly Store<TestSettings> _store;
    private readonly string _directory;
    private readonly string _filepath;

    public SettingsSaveTests()
    {
        SmartSettings.Initialize(ApplicationName);

        _store = Settings<TestSettings>.User;

        _directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ApplicationName);

        _filepath = Path.Combine(_directory, "settings.json");
    }

    private void DeleteSettingsFile()
    {
        if (File.Exists(_filepath))
            File.Delete(_filepath);
    }

    private void DeleteSettingsDirectory()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }
    
    [Fact]
    public void Save_WhenCalled_ShouldCreateSettingsFile()
    {
        // arrange
        DeleteSettingsFile();

        // act
        _store.Save();

        // assert
        Assert.True(File.Exists(_filepath));
    }

    [Fact]
    public void Save_WhenCalled_ShouldCreateDirectoryIfMissing()
    {
        // arrange
        DeleteSettingsDirectory();

        // act
        _store.Save();

        // assert
        Assert.True(Directory.Exists(_directory));
        Assert.True(File.Exists(_filepath));
    }

    [Fact]
    public void Save_WithModifiedSettings_ShouldSaveCorrectValues()
    {
        // arrange
        _store.Current.Name = "Saved";
        _store.Current.Enabled = false;

        // act
        _store.Save();

        // assert
        var json = File.ReadAllText(_filepath);
        var settings = JsonSerializer.Deserialize<TestSettings>(json);

        Assert.NotNull(settings);
        Assert.Equal("Saved", settings.Name);
        Assert.False(settings.Enabled);
    }

    [Fact]
    public void Save_WhenCalled_ShouldOverwriteExistingFile()
    {
        // arrange
        Directory.CreateDirectory(_directory);
        File.WriteAllText(_filepath, "{\"Name\":\"Old\",\"Enabled\":true}");

        _store.Current.Name = "New";
        _store.Current.Enabled = false;

        // act
        _store.Save();

        // assert
        var json = File.ReadAllText(_filepath);
        var settings = JsonSerializer.Deserialize<TestSettings>(json);

        Assert.NotNull(settings);
        Assert.Equal("New", settings.Name);
        Assert.False(settings.Enabled);
    }
}
