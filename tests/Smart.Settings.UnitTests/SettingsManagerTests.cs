namespace Smart.Settings.UnitTests;

public class SettingsManagerTests
{
    #region Register

    [Fact]
    public void Register_WhenValid_ShouldReturnSettings()
    {
        // arrange
        var applicationName = TestData.CreateApplicationName();

        // act
        var settings = SettingsManager.Register<TestSettings>(applicationName, Scope.User);

        // assert
        Assert.NotNull(settings);
        Assert.Equal(applicationName, settings.ApplicationName);
        Assert.Equal(Scope.User, settings.Scope);
        Assert.NotNull(settings.Values);
    }

    [Fact]
    public void Register_WhenApplicationNameIsNull_ShouldThrow()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Register<TestSettings>(null!, Scope.User));
    }

    [Fact]
    public void Register_WhenApplicationNameIsEmpty_ShouldThrow()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Register<TestSettings>("", Scope.User));
    }

    [Fact]
    public void Register_WhenApplicationNameIsWhitespace_ShouldThrow()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Register<TestSettings>(" ", Scope.User));
    }

    [Fact]
    public void Register_WhenApplicationNameContainsInvalidCharacters_ShouldThrow()
    {
        // assert
        Assert.Throws<ArgumentException>(() => SettingsManager.Register<TestSettings>("My/App", Scope.User));
    }

    [Fact]
    public void Register_WhenScopeIsInvalid_ShouldThrow()
    {
        // arrange
        var applicationName = TestData.CreateApplicationName();
        
        // act
        var record = Record.Exception(() => SettingsManager.Register<TestSettings>(applicationName, (Scope)999));
        
        // assert
        Assert.IsType<ArgumentOutOfRangeException>(record);
    }

    [Fact]
    public void Register_WhenAlreadyRegistered_ShouldThrow()
    {
        // arrange
        var applicationName = TestData.CreateApplicationName();
        SettingsManager.Register<TestSettings>(applicationName, Scope.User);

        // act
        var record = Record.Exception(() => SettingsManager.Register<TestSettings>(applicationName, Scope.User));
        
        // act & Assert
        Assert.IsType<InvalidOperationException>(record);
    }

    [Fact]
    public void Register_WhenDifferentScopes_ShouldRegisterSuccessfully()
    {
        // arrange
        var applicationName = TestData.CreateApplicationName();

        // act
        var userSettings = SettingsManager.Register<TestSettings>(applicationName, Scope.User);
        var machineSettings = SettingsManager.Register<TestSettings>(applicationName, Scope.Machine);

        // assert
        Assert.Equal(applicationName, userSettings.ApplicationName);
        Assert.Equal(applicationName, machineSettings.ApplicationName);
        Assert.Equal(Scope.User, userSettings.Scope);
        Assert.Equal(Scope.Machine, machineSettings.Scope);
    }

    #endregion
}
