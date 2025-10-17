using NEU25G_Csharp_Labb2.Mechanics;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Models
{
    internal abstract class Enemy : LevelElement
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public Dice Attack { get; set; }
        public Dice Defence { get; set; }
        public bool InCombat { get; set; } = false;

        public Enemy(int x, int y, char model, ConsoleColor color, int HP, string name, Dice attack, Dice defence) : base( x, y, model, color)
        {
            Name = name;
            Health = HP;
            Attack = attack;
            Defence = defence;
            MaxHealth = HP;
        }

        protected bool TryMove(int dx, int dy, Player player, List<LevelElement> elements)
        {
            int newX = X + dx;
            int newY = Y + dy;

            if (elements.Any(e => e.X == newX && e.Y == newY && e != this))
            {
                return false;
            }
            if (player.X == newX && player.Y == newY)
            {
                player.IsAttacker = false;
                player.InCombat = true;
                InCombat = true;
                return false;

            }
            if (IsVisible)
            {
                Console.SetCursorPosition(X + 20, Y + 5);
                Console.Write(' ');

            }

            X = newX;
            Y = newY;
            return true;
        }

        public abstract void Update(Player player, List<LevelElement> elements);
    }
}
