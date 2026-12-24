using System.Text.Json.Serialization;

namespace CzuProjekt.Models
{
    internal class Deck
    {
        public string Name { get; set; }
        public List<Card> Cards { get; set; }

        /// <summary>
        /// Constructor used in deserialization
        /// </summary>
        [JsonConstructor]
        public Deck(string name, List<Card> cards)
        {
            Name = name;
            Cards = cards;
        }
        public Deck(Deck oldDeck)
        {
            Name = oldDeck.Name;
            Cards = oldDeck.Cards.Select(card => new Card(card)).ToList();
        }

        /// <summary>
        /// Not used in json
        /// </summary>
        public StatsHolder Stats { get; set; } = new StatsHolder();
    }
}
