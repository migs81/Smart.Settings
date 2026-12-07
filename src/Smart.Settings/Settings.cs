using System.Text.Json;

namespace Smart.Settings;

public sealed class Settings<TSettings> where TSettings : ISettings, new()
{
    #region properties

    public string ApplicationName { get; }
    
    public Scope Scope { get; }
    
    public TSettings Values { get; private set; } = new();
    
    public string FilePath { get; }
    
    #endregion

    #region constructors

    internal Settings(string applicationName, Scope scope)
    {
        if (!Enum.IsDefined(typeof(Scope), scope))
            throw new ArgumentOutOfRangeException(nameof(scope));

        // validate application name
        ApplicationName = SettingsPath.ValidateApplicationName(applicationName);
        Scope = scope;
        FilePath = SettingsPath.GetDefaultPath(ApplicationName, Scope);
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
        if (!File.Exists(FilePath))
        {
            Values = new TSettings();
            return;
        }

        var json = File.ReadAllText(FilePath);
        Values = JsonSerializer.Deserialize<TSettings>(json, SettingsJson.Options) ?? new TSettings();
    }

    /// <summary>
    /// Saves the current settings to the configured storage file.
    /// Creates the storage directory if it does not exist.
    /// </summary>
    public void Save()
    {
        // directory
        var directory = Path.GetDirectoryName(FilePath);
        Directory.CreateDirectory(directory!);

        // write json file
        var json = JsonSerializer.Serialize(Values, SettingsJson.Options);
        File.WriteAllText(FilePath, json);
    }
    
    /// <summary>
    /// Resets the current settings to a new default instance and saves them to the storage file.
    /// </summary>
    public void Reset()
    {
        Values = new TSettings();
        Save();
    }
    
    #endregion
}