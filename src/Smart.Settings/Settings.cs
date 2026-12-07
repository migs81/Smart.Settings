namespace Smart.Settings;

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