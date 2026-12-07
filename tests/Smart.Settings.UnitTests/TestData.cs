namespace Smart.Settings.UnitTests;

public sealed class TestSettings : ISettings
{
    public string Name { get; set; } = "Default";
}

public static class TestData
{
    public static string CreateApplicationName() => $"{Guid.NewGuid():N}";

    public static Settings<TestSettings> CreateSettings() => 
        SettingsManager.Register<TestSettings>(CreateApplicationName(), Scope.User);

    public static FileInfo GetSettingsPath(Settings<TestSettings> settings)
    {
        var specialFolder = settings.Scope switch
        {
            Scope.User => Environment.SpecialFolder.ApplicationData,
            Scope.Machine => Environment.SpecialFolder.CommonApplicationData,
            _ => throw new ArgumentOutOfRangeException(nameof(settings), nameof(settings.Scope))
        };

        var filepath = Path.Combine(Environment.GetFolderPath(specialFolder), settings.ApplicationName,  "settings.json");
        return new FileInfo(filepath);
    }
}