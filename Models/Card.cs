using System.Text.Json.Serialization;

namespace CzuProjekt.Models
{
    internal class Card
    {
        public Dictionary<string, string?> Attributes { get; set; } = new();


        [JsonConstructor]
        public Card(Dictionary<string, string?> attributes)
        {
            Attributes = attributes;
        }

        public Card(Card oldCard)
        {
            Attributes = new Dictionary<string, string?>(oldCard.Attributes);
        }
    }
}
