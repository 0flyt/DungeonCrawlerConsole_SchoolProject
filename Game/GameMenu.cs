using NEU25G_Csharp_Labb2.Level;
using NEU25G_Csharp_Labb2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Game
{
    internal class GameMenu
    {
        public void ShowGameMenu()
        {
            while (true)
            {
                Thread.Sleep(200);
                Console.Clear();
                Console.SetCursorPosition(50, 10);
                Console.WriteLine("* Night Crawler *");
                Console.SetCursorPosition(50, 12);
                Console.WriteLine("1. Start game");
                Console.SetCursorPosition(50, 13);
                Console.WriteLine("2. Instructions");
                Console.SetCursorPosition(50, 14);
                Console.WriteLine("3. Quit game");

                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1:
                        StartGame("Level1.txt");
                        break;
                    case ConsoleKey.D2:
                        Instructions();
                        break;
                    case ConsoleKey.D3:
                    case ConsoleKey.Escape:
                        Console.WriteLine("Quiting");
                        return;
                }
            }
        }
        private void StartGame(string fileName)
        {
            Console.Clear();
            var level = new LevelData();
            level.Load(fileName);
            UI.UI.LoadCharacters();
            var player = new Player(level.PlayerStartPosition.x, level.PlayerStartPosition.y);
            var game = new GameRun(level.Elements, player);
            game.Run();



        }
        private void Instructions()
        {
            Console.Clear();
            Console.WriteLine("Your hero is the @");
            Console.WriteLine("Move your hero with the buttons W,A,S,D");
            Console.WriteLine("Each movement is one turn");
            Console.WriteLine("Find the way out of the labyrinth");
            Console.WriteLine("Walk into an enemy to deal damage");
            Console.WriteLine("Avoid getting attacked by enemies");

            Console.WriteLine("\nPress any key to return to game menu...");
            Console.ReadKey(true);
        }
    }
}
