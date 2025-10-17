using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NEU25G_Csharp_Labb2.Models
{
    internal class Rat : Enemy
    {
        private static Random random = new Random();
        public Rat(int x, int y) 
            :base(x, y, 'r', ConsoleColor.DarkMagenta, 10, "Rat", new Mechanics.Dice(1, 6 ,3), new Mechanics.Dice(1, 6, 1))
        {

        }
        public override void Update(Player player, List<LevelElement> elements)
        {
          
            int dx = 0, dy = 0;

            bool moveInX = random.Next(2) == 0;
            int step = random.Next(2) == 0 ? 1 : -1;

            if (moveInX)
                dx = step;
            else
                dy = step;

            TryMove(dx, dy, player, elements);
           
            
        }
    }
}
