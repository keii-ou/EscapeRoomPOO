using System.Text;
using System.Globalization;

namespace EscapeRoomPOO
{
    public static class GameTexts
    {
        private const string TextFileName = "game_texts.txt";
        private static readonly Dictionary<string, Dictionary<string, string>> Texts = new();

        static GameTexts()
        {
            Load();
        }

        public static void Load()
        {
            Texts.Clear();
            string path = Path.Combine(AppContext.BaseDirectory, TextFileName);

            if (!File.Exists(path))
            {
                WriteDefaultTexts(path);
            }

            foreach (string rawLine in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = line.Split('=', 2);
                if (parts.Length != 2)
                {
                    continue;
                }

                string[] keyParts = parts[0].Split('.', 2);
                if (keyParts.Length != 2)
                {
                    continue;
                }

                string language = keyParts[0].Trim().ToLowerInvariant();
                string key = keyParts[1].Trim();
                string value = parts[1].Replace("\\n", Environment.NewLine);

                if (!Texts.ContainsKey(language))
                {
                    Texts[language] = new Dictionary<string, string>();
                }

                Texts[language][key] = value;
            }
        }

        public static string T(string key)
        {
            string language = GameSession.Language.ToLowerInvariant();

            if (Texts.TryGetValue(language, out Dictionary<string, string>? selected) &&
                selected.TryGetValue(key, out string? translatedText))
            {
                return translatedText;
            }

            if (Texts.TryGetValue("es", out Dictionary<string, string>? spanish) &&
                spanish.TryGetValue(key, out string? spanishText))
            {
                return spanishText;
            }

            return key;
        }

        public static string Log(string message)
        {
            if (GameSession.Language.ToLowerInvariant() == "es")
            {
                return message;
            }

            if (message.StartsWith("- "))
            {
                return "- " + Item(message[2..]);
            }

            const string pickedPrefix = "Has recogido: ";
            if (message.StartsWith(pickedPrefix))
            {
                return $"{T("log.picked_prefix")} {Item(message[pickedPrefix.Length..])}";
            }

            return TryCurrentLanguageText("log." + NormalizeKey(message), out string translatedMessage)
                ? translatedMessage
                : message;
        }

        public static string Item(string itemName)
        {
            return GameSession.Language.ToLowerInvariant() == "es"
                ? itemName
                : TryCurrentLanguageText("item." + NormalizeKey(itemName), out string translatedItem)
                    ? translatedItem
                    : itemName;
        }

        private static string NormalizeKey(string value)
        {
            string withoutAccents = new string(value
                .Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray());

            StringBuilder key = new();
            bool previousWasSeparator = false;

            foreach (char character in withoutAccents.ToLowerInvariant())
            {
                if (char.IsLetterOrDigit(character))
                {
                    key.Append(character);
                    previousWasSeparator = false;
                }
                else if (!previousWasSeparator)
                {
                    key.Append('_');
                    previousWasSeparator = true;
                }
            }

            return key.ToString().Trim('_');
        }

        private static bool TryCurrentLanguageText(string key, out string value)
        {
            string language = GameSession.Language.ToLowerInvariant();
            if (Texts.TryGetValue(language, out Dictionary<string, string>? selected) &&
                selected.TryGetValue(key, out string? translatedText))
            {
                value = translatedText;
                return true;
            }

            value = string.Empty;
            return false;
        }

        private static void WriteDefaultTexts(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, """
                # Formato: idioma.clave=texto
                es.title=LA MALDICION DEL TEMPLO PERDIDO:
                es.subtitle=EL ULTIMO DESAFIO.
                es.start=¡ENTRAR AL TEMPLO!
                es.exit=¡SALIR!
                es.language=Idioma
                es.load=CARGAR PARTIDA
                es.save=GUARDAR
                es.inventory=INVENTARIO
                es.pause=PAUSA/CONTINUAR
                es.resume=Reanudar
                es.restart=REINICIAR JUEGO
                es.score=PUNTOS
                es.saved=Partida guardada correctamente.
                es.loaded=Partida cargada correctamente.
                es.no_save=No hay una partida guardada.
                es.score_saved=Puntuación registrada.
                es.history=Has llegado a un templo perdido. Cada sello, cada grabado y cada decisión puede abrirte el camino... o dejarte atrapado para siempre.
                es.empty_bag=Tu mochila está vacía.

                en.title=THE CURSE OF THE LOST TEMPLE:
                en.subtitle=THE FINAL CHALLENGE.
                en.start=ENTER THE TEMPLE!
                en.exit=EXIT!
                en.language=Language
                en.load=LOAD GAME
                en.save=SAVE
                en.inventory=INVENTORY
                en.pause=PAUSE/CONTINUE
                en.resume=Resume
                en.restart=RESTART GAME
                en.score=SCORE
                en.saved=Game saved successfully.
                en.loaded=Game loaded successfully.
                en.no_save=There is no saved game.
                en.score_saved=Score saved.
                en.history=You have reached a lost temple. Every seal, carving, and decision can open the way... or trap you forever.
                en.empty_bag=Your backpack is empty.
                """, Encoding.UTF8);
        }
    }
}
