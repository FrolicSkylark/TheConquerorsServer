using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheConquerors.Server.Data;

public class ResourceLoader
{
    private readonly JsonSerializerOptions jsonOptions;

    public ResourceLoader()
    {
        jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        jsonOptions.Converters.Add(new JsonStringEnumConverter());

        // Load all resources
        loadFromFile("TheConquerors.Data/BuildingExcelConfigData.json", GameData.buildingDataMap, x => x.id);
        loadFromFile("TheConquerors.Data/ProjectileExcelConfigData.json", GameData.projectileDataMap, x => x.id);
        loadFromFile("TheConquerors.Data/TroopExcelConfigData.json", GameData.troopDataMap, x => x.id);
        loadFromFile("TheConquerors.Data/AreaExcelConfigData.json", GameData.areaDataMap, x => x.id);
    }

    public void loadFromFile<T>(string filePath, Dictionary<int, T> targetMap, Func<T, int> keySelector)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException($"Config file not found: {filePath}");

        string json = File.ReadAllText(filePath);

        List<T>? items = JsonSerializer.Deserialize<List<T>>(json, jsonOptions);

        if (items == null) throw new Exception($"Failed to deserialize file: {filePath}");

        targetMap.Clear();

        foreach (T item in items)
        {
            int key = keySelector(item);
            targetMap[key] = item;
        }
    }
}