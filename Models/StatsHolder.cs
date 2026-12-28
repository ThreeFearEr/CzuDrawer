namespace CzuProjekt.Models
{
    /// <summary>
    /// Stores statistics about card attributes and how many times
    /// cards with specific attribute values have been drawn.
    /// </summary>
    internal class StatsHolder
    {
        // Stores attributes, their unique values and cards containing those values.
        // Example: "color" -> "red" -> List of red cards.
        private static Dictionary<string, Dictionary<string, List<Card>>> stats =
            new Dictionary<string, Dictionary<string, List<Card>>>();

        /// <summary>
        /// Returns all attribute names currently stored in statistics.
        /// </summary>
        /// <returns>Array of attribute names (e.g. color, rank, symbol).</returns>
        public string[] GetAttributes()
        {
            return stats.Keys.ToArray();
        }

        /// <summary>
        /// Returns all unique values and their associated cards for an attribute.
        /// </summary>
        /// <param name="attribute">Name of the attribute to retrieve.</param>
        /// <returns>Dictionary containing attribute values and lists of cards.</returns>
        public Dictionary<string, List<Card>> Get(string attribute)
        {
            return stats[attribute];
        }

        /// <summary>
        /// Returns how many cards have a specific attribute value.
        /// </summary>
        /// <param name="attribute">Name of the attribute (e.g. color).</param>
        /// <param name="unique">Specific value (e.g. red).</param>
        /// <returns>Number of cards matching the given attribute and value.</returns>
        public int Get(string attribute, string unique)
        {
            return stats[attribute]?[unique]?.Count ?? 0;
        }

        /// <summary>
        /// Adds a drawn card to statistics for each of its attributes.
        /// </summary>
        /// <param name="card">Card to add to statistics.</param>
        public void AddCard(Card card)
        {
            foreach(var att in card.Attributes)
            {
                AddAttribute(card, att.Key);
            }
        }

        /// <summary>
        /// Adds a card to the statistics of one specific attribute.
        /// Creates the necessary dictionaries and lists if they do not exist.
        /// </summary>
        /// <param name="card">Card being added.</param>
        /// <param name="attribute">Attribute name to update.</param>
        private void AddAttribute(Card card, string attribute)
        {
            string? content = card.Attributes[attribute];

            if(content == null)
                return;

            // Create a dictionary for this attribute if it does not exist.
            if(!stats.ContainsKey(attribute))
                stats[attribute] = new Dictionary<string, List<Card>>();

            // Create a list for this specific value if it does not exist.
            if(!stats[attribute].ContainsKey(content))
                stats[attribute][content] = new List<Card>();

            stats[attribute][content].Add(card);
        }

        /// <summary>
        /// Clears all stored statistics.
        /// </summary>
        public void Reset()
        {
            stats.Clear();
        }
    }
}