namespace CzuProjekt.Logic
{
    internal static class GlobalConsts
    {
        public static string deckFolderPath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data"
        );

        public const string fullDeckCountText = "All cards: ";
        public const string attributeCountText = "Unique entries: ";
        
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
