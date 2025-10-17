using NEU25G_Csharp_Labb2.Mechanics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Models
{
    internal class Player : LevelElement
    {
        public string Name { get; set; } = "Day Man";
        public int Health { get; set; } = 100;
        public int MaxHealth { get; set; } = 100;
        public Dice Attack { get; set; } = new Dice(2, 6, 2);
        public Dice Defence { get; set; } = new Dice(2, 6, 0);
        public bool InCombat { get; set; } = false;
        public bool IsAttacker { get; set; } = false;
        //public bool IsVisible { get; } = true;
        public Player(int x, int y) : base( x, y, '@', ConsoleColor.White )
        {

        }
        public void Update(List<LevelElement> elements, ConsoleKey key)
        {

            int dx = 0, dy = 0;
            switch (key)
            {
                case ConsoleKey.W:
                    dy = -1;
                    break;
                case ConsoleKey.S:
                    dy = 1;
                    break;
                case ConsoleKey.D:
                    dx = 1;
                    break;
                case ConsoleKey.A:
                    dx = -1;
                    break;
            }
            if (dx != 0 || dy != 0)
            {
                Move(dx, dy, elements);
            }

        }
        public void Move(int dx, int dy, List<LevelElement> elements)
        {
            int newX = X + dx;
            int newY = Y + dy;

            if (elements.Any(e => e.X == newX && e.Y == newY && e is Wall))
            {
                return;
            }
            if (elements.Any(e => e.X == newX && e.Y == newY && e is Enemy))
            {
                var enemy = elements.OfType<Enemy>().FirstOrDefault(e => e.X == newX && e.Y == newY);
                if (enemy != null)
                {
                InCombat = true;
                IsAttacker = true;
                enemy.InCombat = true;
                }
                
                return;
            }
            Console.SetCursorPosition(X + 20, Y + 5);
            //Console.BackgroundColor = ConsoleColor.DarkYellow;
            Console.Write(' ');

            X = newX;
            Y = newY;

            Draw();
        }
    }
}
