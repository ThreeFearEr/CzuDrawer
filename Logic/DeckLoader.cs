using System.Diagnostics;
using System.Text.Json;
using CzuProjekt.Models;

namespace CzuProjekt.Logic
{
    public static class DeckLoader
    {
        internal static List<Deck> LoadAll()
        {
            List<Deck> decks = new();

            if(!Directory.Exists(GlobalConsts.deckFolderPath))
            {
                Debug.WriteLine($"Failed to load directory: {GlobalConsts.deckFolderPath}");
                return decks;
            }

            foreach(string file in Directory.GetFiles(GlobalConsts.deckFolderPath, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);

                    Deck? deck = JsonSerializer.Deserialize<Deck>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                    if(deck != null)
                        decks.Add(deck);
                }
                catch(Exception ex)
                {
                    Debug.WriteLine($"Failed to load {file}: {ex.Message}");
                }
            }

            return decks;
        }
    }
}
