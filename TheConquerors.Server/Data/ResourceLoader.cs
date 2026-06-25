using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using TheConquerors.Server.Data.Excel;

namespace TheConquerors.Server.Data
{
    public class ResourceLoader
    {
        private readonly JsonSerializerSettings jsonSettings;
        private readonly string dataRoot;

        public ResourceLoader()
        {
            jsonSettings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

            jsonSettings.Converters.Add(new StringEnumConverter());

            dataRoot = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory,
                "..", "..", "..", "..",
                "TheConquerors.Data",
                "Data"));

            Console.WriteLine($"Data root: {dataRoot}");

            loadFromFile(Path.Combine(dataRoot, "AIExcelConfigData.json"), GameData.AIDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "AbilityExcelConfigData.json"), GameData.abilityDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "AreaExcelConfigData.json"), GameData.areaDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "BuildingExcelConfigData.json"), GameData.buildingDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "MapExcelConfigData.json"), GameData.mapDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "ProjectileExcelConfigData.json"), GameData.projectileDataMap, x => x.id);
            loadFromFile(Path.Combine(dataRoot, "TroopExcelConfigData.json"), GameData.troopDataMap, x => x.id);
        }

        public void loadFromFile<T>(string filePath, Dictionary<uint, T> targetMap, Func<T, uint> keySelector) where T : BaseExcel
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Config file not found: {filePath}");

            string json = File.ReadAllText(filePath);

            List<T> items = JsonConvert.DeserializeObject<List<T>>(json, jsonSettings)
                ?? throw new Exception($"Failed to deserialize file: {filePath}");

            targetMap.Clear();

            foreach (T item in items)
            {
                uint key = keySelector(item);
                targetMap[key] = item;
            }
        }
    }
}