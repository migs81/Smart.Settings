namespace Smart.Settings.Core;

internal static class SettingsPath
{
    public static string GetDefaultPath(string applicationName, Scope scope)
    {
        if (string.IsNullOrWhiteSpace(applicationName))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(applicationName));
        
        var specialFolder = scope switch
        {
            Scope.User => Environment.SpecialFolder.ApplicationData,
            Scope.Machine => Environment.SpecialFolder.CommonApplicationData,
            _ => throw new ArgumentOutOfRangeException(nameof(scope))
        };

        return Path.Combine(Environment.GetFolderPath(specialFolder), applicationName,  "settings.json");
    }
}