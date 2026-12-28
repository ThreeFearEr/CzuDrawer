namespace CzuProjekt.Logic
{
    /// <summary>
    /// Static class containing ui Texts and other fixed strings
    /// </summary>
    internal static class GlobalConsts
    {
        // using static instead of const for dynamic set through Path.Combine
        /// <summary>
        /// Stores path to deck folder, containing all decks
        /// </summary>
        public static string DeckFolderPath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data"
        );

        public const string FullDeckCountText = "All cards: ";
        public const string AttributeCountText = "Unique entries: ";
        
        /// <summary>
        /// Struct of strings used in drawn card panel
        /// </summary>
        public struct Card
        {
            public const string Name = "name";
            public const string Type = "type";
            public const string Rank = "rank";
            public const string Color = "color";
            public const string Symbol = "symbol";
        }
    }
}
