namespace Smart.Settings;

public static class SettingsManager
{
    #region fields

    private static readonly object SyncRoot = new();

    private static readonly HashSet<(string ApplicationName, Scope Scope)> RegisteredSettings = [];

    #endregion

    #region public methods

    /// <summary>
    /// Registers and initializes settings for the specified application and scope.
    /// </summary>
    /// <typeparam name="TSettings">The settings model type.</typeparam>
    /// <param name="applicationName">The application name used to determine the storage path.</param>
    /// <param name="scope">The storage scope (user or machine).</param>
    /// <returns>The initialized settings instance.</returns>
    /// <exception cref="ArgumentException">
    /// The application name is null, empty, whitespace, or contains invalid characters.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The specified scope is not valid.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Settings for the specified application name and scope have already been registered.
    /// </exception>
    public static Settings<TSettings> Register<TSettings>(string applicationName, Scope scope) 
        where TSettings : ISettings, new()
    {
        if (!Enum.IsDefined(typeof(Scope), scope))
            throw new ArgumentOutOfRangeException(nameof(scope));
        
        // validate application name
        applicationName = SettingsPath.ValidateApplicationName(applicationName);

        lock (SyncRoot)
        {
            var key = (applicationName, scope);

            if (RegisteredSettings.Contains(key))
                throw new InvalidOperationException(
                    $"Settings for '{applicationName}' and scope '{scope}' are already registered.");

            var settings = new Settings<TSettings>(applicationName, scope);

            RegisteredSettings.Add(key);

            return settings;
        }
    }

    #endregion
}