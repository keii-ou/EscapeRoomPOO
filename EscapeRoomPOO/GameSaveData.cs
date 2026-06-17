namespace EscapeRoomPOO
{
    public class GameSaveData
    {
        public string Language { get; set; } = "es";
        public string Level { get; set; } = "FormDesafio";
        public int RemainingTime { get; set; } = 600;
        public int Score { get; set; }
        public int JungleX { get; set; }
        public int JungleY { get; set; }
        public List<InventoryItem> Items { get; set; } = new();
    }
}
