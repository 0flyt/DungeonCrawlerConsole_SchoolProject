using NEU25G_Csharp_Labb2.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.UI
{
    internal class UI
    {
        public static AsciiRenderer playerArt = new AsciiRenderer();
        public static AsciiRenderer snakeArt = new AsciiRenderer();
        public static AsciiRenderer ratArt = new AsciiRenderer();
        public static void RenderUI(Player player)
        {
            int windowSize = Console.WindowWidth;
            UIStats.RenderStats(windowSize, player);
        }
        public static void LoadCharacters()
        {
            playerArt.Load("Player.txt");
            snakeArt.Load("Snake.txt");
            ratArt.Load("Rat.txt");
        }

        public static void RenderFrame()
        {
            int height = 21;
            int width = 80;
            int startX = 3;
            int startY = 3;
            PrintFrame(height, width, startX, startY);
            
        }
        public static void PrintFrame(int height, int width, int startX, int startY)
        {
            for (int y = 0; y < height; y++)
            {
                Thread.Sleep(1);
                for (int x = 0; x < width; x++)
                {
                    Console.SetCursorPosition(startX + x, startY + y);
                    if (y == 0 || y == height - 1 || x == 0 || x == width - 1)
                        Console.Write('X');
                    else
                        Console.Write(' ');

                }
            }
        }
        public static void PrintCharacter(string character)
        {
            if (character == "player")
            {
                playerArt.Draw(20, 10);
            }
            if (character == "snake")
            {
                snakeArt.Draw(50, 10);
            }
            if (character == "rat")
            {
                ratArt.Draw(50, 10);
            }
        }
        public static void RenderFightStats(Player player, Enemy enemy)
        {
            Console.SetCursorPosition(20, 17);
            Console.Write($"Health:\t{player.Health}/{player.MaxHealth}  ");
            Console.SetCursorPosition(20, 18);
            Console.Write($"Attack:\t{player.Attack.ToString()}");
            Console.SetCursorPosition(20, 19);
            Console.Write($"Defence:\t{player.Defence.ToString()}");

            Console.SetCursorPosition(50, 17);
            Console.Write($"Health:\t{enemy.Health}/{enemy.MaxHealth}  ");
            Console.SetCursorPosition(50, 18);
            Console.Write($"Attack:\t{enemy.Attack.ToString()}");
            Console.SetCursorPosition(50, 19);
            Console.Write($"Defence:\t{enemy.Defence.ToString()}");

        }
        public static void PrintMessage(string text)
        {
            int left = Console.WindowWidth / 2 - text.Length / 2;
            int top = Console.WindowHeight - 1;
            Console.SetCursorPosition(left, top);
            Console.Write(text);
            Console.ReadKey(true);
            
            for (int i = 0; i < text.Length; i++)
            {
                Console.SetCursorPosition(left + i, top);
                Console.Write(' ');
            }
        }
        public static void PrintTurns(int turns)
        {
            int left = Console.WindowWidth / 2;
            int top = 0;
            Console.SetCursorPosition(left - 3, top);
            Console.Write("       ");
            Console.SetCursorPosition(left - (6 + turns.ToString().Length / 2), top);
            Console.Write($"Turn: {turns}");

        }
    }
}

