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
        if (!SettingsManager.IsInitialized)
            throw new InvalidOperationException("Settings must be initialized first!");

        if (!Enum.IsDefined(typeof(Scope), scope))
            throw new ArgumentOutOfRangeException(nameof(scope));

        Scope = scope;
        Load();
    }

    #endregion
    
    #region public methods

    /// <summary>
    /// Loads the settings from the configured storage file.
    /// If the file does not exist, initializes the settings with a new instance.
    /// </summary>
    public void Load()
    {
        var filepath = SettingsPath.GetDefaultPath(SettingsManager.ApplicationName, Scope);

        if (!File.Exists(filepath))
        {
            Current = new T();
            return;
        }

        var json = File.ReadAllText(filepath);
        Current = JsonSerializer.Deserialize<T>(json, SettingsJson.Options) ?? new T();
    }

    /// <summary>
    /// Saves the current settings to the configured storage file.
    /// Creates the storage directory if it does not exist.
    /// </summary>
    public void Save()
    {
        var filepath = SettingsPath.GetDefaultPath(SettingsManager.ApplicationName, Scope);
        var directory = Path.GetDirectoryName(filepath);
        Directory.CreateDirectory(directory!);

        var json = JsonSerializer.Serialize(Current, SettingsJson.Options);
        File.WriteAllText(filepath, json);
    }
    
    /// <summary>
    /// Resets the current settings to a new default instance and saves them to the storage file.
    /// </summary>
    public void Reset()
    {
        Current = new T();
        Save();
    }

    #endregion
}