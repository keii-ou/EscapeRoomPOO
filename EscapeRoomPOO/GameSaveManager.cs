using System.Text;

namespace EscapeRoomPOO
{
    public static class GameSaveManager
    {
        private const string SaveFileName = "savegame.txt";

        public static string SavePath => Path.Combine(AppContext.BaseDirectory, SaveFileName);

        public static bool HasSave() => File.Exists(SavePath);

        public static void Save(GameSaveData data)
        {
            List<string> lines = new()
            {
                $"Language={data.Language}",
                $"Level={data.Level}",
                $"RemainingTime={data.RemainingTime}",
                $"Score={data.Score}",
                $"JungleX={data.JungleX}",
                $"JungleY={data.JungleY}",
                "Items=" + string.Join("|", data.Items.Select(item => $"{item.Id}:{item.Name}"))
            };

            File.WriteAllLines(SavePath, lines, Encoding.UTF8);
        }

        public static GameSaveData? Load()
        {
            if (!File.Exists(SavePath))
            {
                return null;
            }

            Dictionary<string, string> values = new();
            foreach (string line in File.ReadAllLines(SavePath, Encoding.UTF8))
            {
                string[] parts = line.Split('=', 2);
                if (parts.Length == 2)
                {
                    values[parts[0]] = parts[1];
                }
            }

            GameSaveData data = new()
            {
                Language = Get(values, "Language", "es"),
                Level = Get(values, "Level", "FormDesafio"),
                RemainingTime = GetInt(values, "RemainingTime", 600),
                Score = GetInt(values, "Score", 0),
                JungleX = GetInt(values, "JungleX", 0),
                JungleY = GetInt(values, "JungleY", 0)
            };

            if (values.TryGetValue("Items", out string? itemText) && !string.IsNullOrWhiteSpace(itemText))
            {
                foreach (string itemPart in itemText.Split('|', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] itemValues = itemPart.Split(':', 2);
                    if (itemValues.Length == 2 && int.TryParse(itemValues[0], out int id))
                    {
                        data.Items.Add(new InventoryItem(itemValues[1], id));
                    }
                }
            }

            return data;
        }

        private static string Get(Dictionary<string, string> values, string key, string defaultValue)
        {
            return values.TryGetValue(key, out string? value) ? value : defaultValue;
        }

        private static int GetInt(Dictionary<string, string> values, string key, int defaultValue)
        {
            return values.TryGetValue(key, out string? value) && int.TryParse(value, out int result)
                ? result
                : defaultValue;
        }
    }
}
