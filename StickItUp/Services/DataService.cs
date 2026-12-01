using System.IO;
using System.Text.Json;
using StickItUp.Data;

namespace StickItUp.Services;

public class DataService
{
    private readonly string _filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public DataService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "StickItUp"
        );

        Directory.CreateDirectory(folder);

        _filePath = Path.Combine(folder, "data.json");
    }

    public StickItUpData Load()
    {
        if (!File.Exists(_filePath))
            return new StickItUpData();

        try
        {
            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<StickItUpData>(
                json, _options
            ) ?? new StickItUpData();
        }
        catch (JsonException)
        {
            // If the JSON is invalid, start with empty data.
            return new StickItUpData();
        }
    }

    public void Save(StickItUpData data)
    {
        string json = JsonSerializer.Serialize(data, _options);

        File.WriteAllText(_filePath, json);
    }
}