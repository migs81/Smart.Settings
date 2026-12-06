using System.Text.Json;

namespace Smart.Settings;

public sealed class Store<T> where T : ISettings, new()
{
    #region properties

    public T Current { get; private set; } = new();

    public Scope Scope { get; }

    #endregion

    #region constructors

    internal Store(Scope scope)
    {
        if (!Settings.IsInitialized)
            throw new InvalidOperationException("Settings must be initialized first!");

        if (!Enum.IsDefined(typeof(Scope), scope))
            throw new ArgumentOutOfRangeException(nameof(scope));

        Scope = scope;
        Load();
    }

    #endregion
    
    #region public methods

    public void Load()
    {
        var filepath = SettingsPath.GetDefaultPath(Settings.ApplicationName, Scope);

        if (!File.Exists(filepath))
        {
            Current = new T();
            return;
        }

        var json = File.ReadAllText(filepath);
        Current = JsonSerializer.Deserialize<T>(json, SettingsJson.Options) ?? new T();
    }

    public void Save()
    {
        var filepath = SettingsPath.GetDefaultPath(Settings.ApplicationName, Scope);
        var directory = Path.GetDirectoryName(filepath);
        Directory.CreateDirectory(directory!);

        var json = JsonSerializer.Serialize(Current, SettingsJson.Options);
        File.WriteAllText(filepath, json);
    }
    
    public void Reset()
    {
        Current = new T();
        Save();
    }

    #endregion
}