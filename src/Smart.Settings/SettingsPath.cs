namespace Smart.Settings;

internal static class SettingsPath
{
    public static string GetDefaultPath(string applicationName, Scope scope)
    {
        // validate application name
        applicationName = ValidateApplicationName(applicationName);
        
        var specialFolder = scope switch
        {
            Scope.User => Environment.SpecialFolder.ApplicationData,
            Scope.Machine => Environment.SpecialFolder.CommonApplicationData,
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };

        return Path.Combine(Environment.GetFolderPath(specialFolder), applicationName,  "settings.json");
    }
    
    public static string ValidateApplicationName(string applicationName)
    {
        if (string.IsNullOrWhiteSpace(applicationName))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(applicationName));

        applicationName = applicationName.Trim();

        if (applicationName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            applicationName.Contains(Path.DirectorySeparatorChar) ||
            applicationName.Contains(Path.AltDirectorySeparatorChar))
            throw new ArgumentException("Application name contains invalid characters.", nameof(applicationName));

        return applicationName;
    }
}