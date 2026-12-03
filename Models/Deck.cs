using System.Text.Json.Serialization;

namespace CzuProjekt.Models
{
    internal class Deck
    {
        public string Name { get; set; }
        public List<Card> Cards { get; set; }

        [JsonConstructor]
        public Deck(string name, List<Card> cards)
        {
            Name = name;
            Cards = cards;
        }
        public Deck(Deck oldDeck)
        {
            Name = oldDeck.Name;
            Cards = oldDeck.Cards;
        }

        /// <summary>
        /// Not used in json
        /// </summary>
        public StatsHolder Stats { get; set; } = new StatsHolder();
    }
}
