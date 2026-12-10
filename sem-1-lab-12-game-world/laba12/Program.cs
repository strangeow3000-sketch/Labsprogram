using GameReplay;

internal static class Program
{
    private static void Main()
    {
        string worldPath = Path.Combine(AppContext.BaseDirectory, "world.txt");
        string interactionsPath = Path.Combine(AppContext.BaseDirectory, "interactions.txt");
        GameSession session = GameSession.Load(worldPath, interactionsPath);
        ReplayScreen.Run(session);
    }
}
