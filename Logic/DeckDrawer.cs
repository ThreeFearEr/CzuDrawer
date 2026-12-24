using CzuProjekt.Models;
using System.Diagnostics;

namespace CzuProjekt.Logic
{
    internal static class DeckDrawer
    {
        private static readonly Random random = new Random();

        private static Deck fullDeck;
        private static Deck drawDeck;
        public static Deck GetDrawDeck() { return drawDeck; }

        //private static Dictionary<string, int> stats = new Dictionary<string, int>();
        //public static Dictionary<string, int> GetStats() { return stats; }


        public static void SetNewDeck(Deck newDeck)
        {
            fullDeck = new Deck(newDeck);
            ResetDrawDeck();
        }

        public static void UpdateStats()
        {
            drawDeck.Stats.Reset();

            foreach(Card curCard in drawDeck.Cards)
                drawDeck.Stats.AddCard(curCard);

            //fullDeck.Stats.PrintAll();
        }
        
        public static void ResetDrawDeck()
        {
            drawDeck = new Deck(fullDeck);
            UpdateStats();
            Debug.WriteLine($"{drawDeck?.Cards?.Count}:{fullDeck?.Cards?.Count}");
        }

        public static Card? DrawCard()
        {
            if(drawDeck == null || drawDeck.Cards.Count == 0)
                return null;

            int index = random.Next(drawDeck.Cards.Count);

            Card drawnCard = drawDeck.Cards[index];
            drawDeck.Cards.RemoveAt(index);

            UpdateStats();

            return drawnCard;
        }
    }
}
