using System.Text.Json;
using Smart.Settings.Core;
using SmartSettings = Smart.Settings.Core.Settings;

namespace Smart.Settings.UnitTests;

[Collection("Settings")]
public class SettingsResetTests
{
    private const string ApplicationName = "Smart.Settings.UnitTests";
    private readonly Store<TestSettings> _store;
    private readonly string _filepath;

    public SettingsResetTests()
    {
        SmartSettings.Initialize(ApplicationName);
        _store = Settings<TestSettings>.User;

        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ApplicationName);

        _filepath = Path.Combine(directory, "settings.json");
    }

    [Fact]
    public void Reset_WhenCalled_ShouldRestoreDefaultValues()
    {
        // arrange
        _store.Current.Name = "Modified";
        _store.Current.Enabled = false;

        // act
        _store.Reset();

        // assert
        Assert.Equal("Default", _store.Current.Name);
        Assert.True(_store.Current.Enabled);
    }

    [Fact]
    public void Reset_WhenCalled_ShouldSaveDefaultValues()
    {
        // arrange
        _store.Current.Name = "Modified";
        _store.Current.Enabled = false;

        // act
        _store.Reset();

        // assert
        var json = File.ReadAllText(_filepath);
        var settings = JsonSerializer.Deserialize<TestSettings>(json);

        Assert.NotNull(settings);
        Assert.Equal("Default", settings.Name);
        Assert.True(settings.Enabled);
    }
}