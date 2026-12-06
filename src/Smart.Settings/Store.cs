using System.Text.Json;

namespace Smart.Settings;

public sealed class Store<T> where T : class, new()
{
    #region fields

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
    };

    private readonly string _filePath;

    #endregion

    #region properties
    
    public T Current { get; private set; } = new();
    
    #endregion

    #region constructors

    internal Store(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    #endregion

    #region public methods

    public void Load()
    {
        if (!File.Exists(_filePath))
        {
            Current = new T();
            return;
        }

        var json = File.ReadAllText(_filePath);
        Current = JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
    }

    public void Save()
    {
        var directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(Current, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public void Reset()
    {
        Current = new T();
        Save();
    }

    #endregion
}