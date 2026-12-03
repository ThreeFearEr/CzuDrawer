namespace CzuProjekt.Logic
{
    internal static class GlobalConsts
    {
        public static string deckFolderPath { get; } = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data"
        );
        public static string fullDeckCountText = "All cards: ";
        public static string attributeCountText = "Unique entries: ";
    }
}
