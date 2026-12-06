namespace Smart.Settings;

public static class Settings
{
    #region fields

    private static readonly object SyncRoot = new();

    #endregion
    
    #region properties

    public static string ApplicationName { get; private set; } = "";
    
    public static bool IsInitialized { get; private set; }
    
    #endregion

    #region public methods

    public static void Initialize(string applicationName)
    {
        if (string.IsNullOrWhiteSpace(applicationName))
            throw new ArgumentException(
                "Application name cannot be null or whitespace.",
                nameof(applicationName));

        lock (SyncRoot)
        {
            if (IsInitialized)
            {
                if (ApplicationName == applicationName)
                    return;

                throw new InvalidOperationException(
                    "Settings have already been initialized with a different application name.");
            }
            
            ApplicationName = applicationName;
            IsInitialized = true;
        }
    }

    #endregion
}

public static class Settings<T> where T : ISettings, new()
{
    #region fields
    
    private static readonly Lazy<Store<T>> UserLazy = new(() => new Store<T>(Scope.User));

    private static readonly Lazy<Store<T>> MachineLazy = new(() => new Store<T>(Scope.Machine));

    #endregion

    #region properties
    
    public static Store<T> User => UserLazy.Value;

    public static Store<T> Machine => MachineLazy.Value;
    
    #endregion
}