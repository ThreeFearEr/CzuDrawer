using System.Text.Json.Serialization;

namespace CzuProjekt.Models
{
    internal class Card
    {
        public Dictionary<string, string?> Attributes { get; set; } = new();

        /// <summary>
        /// Json only constructor
        /// </summary>
        [JsonConstructor]
        public Card(Dictionary<string, string?> attributes)
        {
            Attributes = attributes;
        }

        /// <summary>
        /// Normal copy by base constructor
        /// </summary>
        public Card(Card oldCard)
        {
            Attributes = new Dictionary<string, string?>(oldCard.Attributes);
        }
    }
}
