namespace Smart.Settings.UnitTests;

[Collection("Settings")]
public class SettingsInitializationTests
{
    private const string ApplicationName = "Smart.Settings.UnitTests";

    [Fact]
    public void Initialize_WithValidName_InitializesSettings()
    {
        // assert
        Assert.True(SettingsManager.IsInitialized);
        Assert.Equal(ApplicationName, SettingsManager.ApplicationName);
    }

    [Fact]
    public void Initialize_WithNullName_ThrowsArgumentException()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Initialize(null!));
    }

    [Fact]
    public void Initialize_WithEmptyName_ThrowsArgumentException()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Initialize(""));
    }

    [Fact]
    public void Initialize_WithWhitespaceName_ThrowsArgumentException()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Initialize("   "));
    }

    [Fact]
    public void Initialize_WithSameName_DoesNotThrow()
    {
        // act
        var exception = Record.Exception(() => SettingsManager.Initialize(ApplicationName));

        // assert
        Assert.Null(exception);
    }

    [Fact]
    public void Initialize_WithDifferentName_ThrowsInvalidOperationException()
    {
        // assert
        Assert.Throws<InvalidOperationException>(() => SettingsManager.Initialize("DifferentApplication"));
    }
}

[CollectionDefinition("Settings")]
public class SettingsCollection : ICollectionFixture<SettingsFixture>
{
}

public class SettingsFixture
{
    public SettingsFixture()
    {
        SettingsManager.Initialize("Smart.Settings.UnitTests");
    }
}