using System.Text.Json;
using GameDev.NpcMind.Core.Models;

namespace GameDev.NpcMind.Core.Serialization;

public static class JsonPresetWriter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static void WriteCast(string path, IEnumerable<NpcProfile> cast)
    {
        EnsureDirectory(path);
        File.WriteAllText(path, JsonSerializer.Serialize(cast, Options));
    }

    public static void WriteSimulationResults(string path, IEnumerable<SimulationTickResult> results)
    {
        EnsureDirectory(path);
        File.WriteAllText(path, JsonSerializer.Serialize(results, Options));
    }

    private static void EnsureDirectory(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
