using CzuProjekt.Models;
using System.Diagnostics;

namespace CzuProjekt.Logic
{
    /// <summary>
    /// Handles drawing cards, resetting decks and updating deck statistics.
    /// </summary>
    internal static class DeckDrawer
    {
        // Random generator used to select cards from the deck.
        private static readonly Random random = new Random();

        /// <summary>
        /// Deck used as reference to restore values to
        /// </summary>
        private static Deck fullDeck;
        /// <summary>
        /// Current deck where you permanently remove cards form
        /// </summary>
        private static Deck drawDeck;

        /// <summary>
        /// Returns the current deck used for drawing since its private.
        /// </summary>
        public static Deck GetDrawDeck()
        {
            return drawDeck;
        }

        /// <summary>
        /// Sets a new deck and prepares it for drawing.
        /// </summary>
        /// <param name="newDeck">Deck selected by the user.</param>
        public static void SetNewDeck(Deck newDeck)
        {
            // Create a copy so the original deck remains unchanged.
            fullDeck = new Deck(newDeck);

            ResetDrawDeck();
        }

        /// <summary>
        /// Recalculates statistics based on the cards remaining in the draw deck.
        /// </summary>
        public static void UpdateStats()
        {
            drawDeck.Stats.Reset();

            // Add each remaining card to the statistics.
            foreach(Card curCard in drawDeck.Cards)
                drawDeck.Stats.AddCard(curCard);
        }

        /// <summary>
        /// Restores the draw deck to its original state.
        /// </summary>
        public static void ResetDrawDeck()
        {
            // Create a fresh copy of the original deck.
            drawDeck = new Deck(fullDeck);

            UpdateStats();
        }

        /// <summary>
        /// Randomly selects and removes a card from the draw deck.
        /// </summary>
        /// <returns>The drawn card, or null if the deck is empty.</returns>
        public static Card? DrawCard()
        {
            // Check whether there are any cards left to draw.
            if(drawDeck == null || drawDeck.Cards.Count == 0)
                return null;

            // Generate a random index within the remaining cards.
            int index = random.Next(drawDeck.Cards.Count);

            Card drawnCard = drawDeck.Cards[index];
            drawDeck.Cards.RemoveAt(index);

            UpdateStats();

            return drawnCard;
        }
    }
}