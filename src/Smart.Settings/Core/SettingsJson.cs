using System.Text.Json;

namespace Smart.Settings.Core;

internal static class SettingsJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };
}