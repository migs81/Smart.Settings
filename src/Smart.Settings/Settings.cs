namespace Smart.Settings;

public static class Settings<T> where T : class, new()
{
    #region properties

    public static Store<T> User { get; private set; } = null!;

    public static Store<T> Machine { get; private set; } = null!;

    #endregion

    #region public methods

    public static void Initialize(string applicationName)
    {
        if (string.IsNullOrWhiteSpace(applicationName))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(applicationName));
        
        User = new Store<T>(SettingsPath.GetDefaultPath(applicationName, Scope.User));
        Machine = new Store<T>(SettingsPath.GetDefaultPath(applicationName, Scope.Machine));
    }

    #endregion
}