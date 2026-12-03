using System.Diagnostics;

namespace CzuProjekt.Models
{
    internal class StatsHolder
    {
        private static Dictionary<string, Dictionary<string, List<Card>>> stats =
            new Dictionary<string, Dictionary<string, List<Card>>>();


        public string[] GetAttributes()
        {
            return stats.Keys.ToArray();
        }
        public Dictionary<string, List<Card>> Get(string attribute)
        {
            return stats[attribute];
        }
        public int Get(string attribute, string unique)
        {
            return stats[attribute]?[unique]?.Count ?? 0;
        }

        public void AddCard(Card card)
        {
            foreach(var att in card.Attributes)
            {
                AddAttribute(card, att.Key);
            }
        }
        private void AddAttribute(Card card, string attribute)
        {
            string? content = card.Attributes[attribute];
            if(content == null)
                return;

            if(!stats.ContainsKey(attribute))
                stats[attribute] = new Dictionary<string, List<Card>>();

            if(!stats[attribute].ContainsKey(content))
                stats[attribute][content] = new List<Card>();

            stats[attribute][content].Add(card);
        }

        public void Reset()
        {
            stats.Clear();
        }


        public void PrintAll()
        {
            foreach(var attribute in stats)
            {
                string attributeName = attribute.Key;

                foreach(var value in attribute.Value)
                {
                    string uniqueValue = value.Key;

                    Debug.WriteLine($"{attributeName}|{uniqueValue} = {value.Value.Count()}");
                }
            }
        }
    }
}
