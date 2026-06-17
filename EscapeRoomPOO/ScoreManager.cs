using System.Text;

namespace EscapeRoomPOO
{
    public static class ScoreManager
    {
        private const string ScoreFileName = "scores.txt";

        public static string ScorePath => Path.Combine(AppContext.BaseDirectory, ScoreFileName);

        public static void AddPoints(int points)
        {
            GameSession.Score += points;
        }

        public static void SaveFinalScore()
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{GameSession.Language}|{GameSession.Score}";
            File.AppendAllLines(ScorePath, new[] { line }, Encoding.UTF8);
        }

        public static int GetBestScore()
        {
            if (!File.Exists(ScorePath))
            {
                return 0;
            }

            int best = 0;
            foreach (string line in File.ReadAllLines(ScorePath, Encoding.UTF8))
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 3 && int.TryParse(parts[2], out int score) && score > best)
                {
                    best = score;
                }
            }

            return best;
        }
    }
}
