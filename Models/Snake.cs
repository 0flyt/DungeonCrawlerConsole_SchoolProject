using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NEU25G_Csharp_Labb2.Models
{
    internal class Snake : Enemy
    {
        public Snake(int x, int y) 
            :base( x ,y ,'s' ,ConsoleColor.Green ,25, "Snake", new Mechanics.Dice(3,4,2), new Mechanics.Dice(1,8,5))
        {
          
        }
        public override void Update(Player player, List<LevelElement> elements)
        {
            int dx = 0, dy = 0;

            if (Mechanics.Vision.VisionRange(player, this) < 3)
            {

                int distanceX = player.X - X;
                int distanceY = player.Y - Y;

                if (Math.Abs(distanceX) > Math.Abs(distanceY))
                {
                    dx = distanceX > 0 ? -1 : 1;
                }
                else
                {
                    dy = distanceY > 0 ? -1 : 1;
                }
                
            }

            TryMove(dx, dy, player, elements);
        }
    }
}
