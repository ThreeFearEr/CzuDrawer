using System.Text.Json.Serialization;

namespace CzuProjekt.Models
{
    internal class Deck
    {
        public string Name { get; set; }
        public List<Card> Cards { get; set; }
        public StatsHolder Stats { get; set; } = new StatsHolder();

        /// <summary>
        /// Json only constructor
        /// </summary>
        [JsonConstructor]
        public Deck(string name, List<Card> cards)
        {
            Name = name;
            Cards = cards;
        }

        /// <summary>
        /// Normal copy by base constructor
        /// </summary>
        public Deck(Deck oldDeck)
        {
            Name = oldDeck.Name;
            Cards = oldDeck.Cards.Select(card => new Card(card)).ToList();
        }

    }
}
