using NEU25G_Csharp_Labb2.Models;

namespace NEU25G_Csharp_Labb2.UI
{
    internal static class UIStats
    {
        public static void RenderStats(int windowSize, Player player)
        {
            Console.SetCursorPosition(windowSize - 29, 2);
            Console.Write($"Name: {player.Name}");
            Console.SetCursorPosition(windowSize - 29, 4);
            Console.Write($"HP: {player.Health}/100");
            
        }
    }
}