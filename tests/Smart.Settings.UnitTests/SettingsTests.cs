namespace Smart.Settings.UnitTests;

public class SettingsTests
{
    #region Tests

    [Fact]
    public void Load_WhenFileDoesNotExist_ShouldReturnDefaultValues()
    {
        // arrange
        var settings = TestData.CreateSettings();

        // act
        settings.Load();

        // assert
        Assert.Equal("Default", settings.Values.Name);
    }

    [Fact]
    public void Load_WhenFileExists_ShouldLoadValues()
    {
        // arrange
        var settings = TestData.CreateSettings();
        settings.Values.Name = "Saved";
        settings.Save();

        try
        {
            // act
            settings.Values.Name = "Changed";
            settings.Load();

            // assert
            Assert.Equal("Saved", settings.Values.Name);
        }
        finally
        {
            var directory = Path.GetDirectoryName(settings.FilePath);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    #endregion

    #region Save

    [Fact]
    public void Save_WhenCalled_ShouldCreateSettingsFile()
    {
        // arrange
        var settings = TestData.CreateSettings();
        
        try
        {
            // act
            settings.Save();
            
            // assert
            Assert.True(File.Exists(settings.FilePath));
        }
        finally
        {
            var directory = Path.GetDirectoryName(settings.FilePath);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Save_WhenCalled_ShouldPersistValues()
    {
        // arrange
        var settings = TestData.CreateSettings();
        settings.Values.Name = "Saved";
        
        try
        {
            // act
            settings.Save();
            var json = File.ReadAllText(settings.FilePath);

            // assert
            Assert.Contains("Saved", json);
        }
        finally
        {
            var directory = Path.GetDirectoryName(settings.FilePath);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Save_WhenDirectoryDoesNotExist_ShouldCreateDirectory()
    {
        // arrange
        var settings = TestData.CreateSettings();
        var directory = Path.GetDirectoryName(settings.FilePath);
        var directoryExists = Directory.Exists(directory);

        try
        {
            // act
            settings.Save();

            // assert
            Assert.False(directoryExists);
            Assert.True(Directory.Exists(directory));
            Assert.True(File.Exists(settings.FilePath));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    #endregion

    #region Reset

    [Fact]
    public void Reset_WhenCalled_ShouldRestoreDefaultValues()
    {
        // arrange
        var settings = TestData.CreateSettings();
        settings.Values.Name = "Changed";

        try
        {
            // act
            settings.Reset();

            // assert
            Assert.Equal("Default", settings.Values.Name);
        }
        finally
        {
            var directory = Path.GetDirectoryName(settings.FilePath);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    [Fact]
    public void Reset_WhenCalled_ShouldSaveDefaultValues()
    {
        // arrange
        var settings = TestData.CreateSettings();
        settings.Values.Name = "Changed";

        try
        {
            // act
            settings.Reset();
            var json = File.ReadAllText(settings.FilePath);

            // assert
            Assert.Contains("Default", json);
            Assert.DoesNotContain("Changed", json);
        }
        finally
        {
            var directory = Path.GetDirectoryName(settings.FilePath);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
    }

    #endregion
}
