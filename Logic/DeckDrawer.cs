using CzuProjekt.Models;

namespace CzuProjekt.Logic
{
    internal static class DeckDrawer
    {
        private static Deck fullDeck;
        private static Deck drawDeck;
        public static Deck GetFullDeck() { return fullDeck; }


        //private static Dictionary<string, int> stats = new Dictionary<string, int>();
        //public static Dictionary<string, int> GetStats() { return stats; }


        public static void SetNewDeck(Deck newDeck)
        {
            fullDeck = new Deck(newDeck);
            fullDeck.Stats.Reset();
            ResetDrawDeck();

            UpdateStats();
        }
        public static void UpdateStats()
        {
            for(int i = 0; i < fullDeck.Cards.Count; i++)
            {
                Card curCard = fullDeck.Cards[i];
                fullDeck.Stats.AddCard(curCard);
            }
            //fullDeck.Stats.PrintAll();
        }
        public static void ResetDrawDeck()
        {
            drawDeck = new Deck(fullDeck);
            
        }
        public static void DrawCards(int count)
        {
            UpdateStats();
        }
    }
}
