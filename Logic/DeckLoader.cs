using System.Diagnostics;
using System.Text.Json;
using CzuProjekt.Models;

namespace CzuProjekt.Logic
{
    /// <summary>
    /// Used for loading decks from json
    /// </summary>
    public static class DeckLoader
    {
        /// <summary>
        /// Loads all decks from JSON files in the deck folder.
        /// </summary>
        /// <returns>List of successfully loaded decks.</returns>
        internal static List<Deck> LoadAll()
        {
            List<Deck> decks = new();

            // Check if the folder containing deck files exists.
            if(!Directory.Exists(GlobalConsts.DeckFolderPath))
            {
                Debug.WriteLine($"Failed to load directory: {GlobalConsts.DeckFolderPath}");
                return decks;
            }

            // Find all JSON files in the deck folder.
            foreach(string file in Directory.GetFiles(GlobalConsts.DeckFolderPath, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);

                    // Convert JSON data into a Deck object (case insensitive for matching properties)
                    Deck? deck = JsonSerializer.Deserialize<Deck>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                    if(deck != null)
                    {
                        decks.Add(deck);
                    }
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
