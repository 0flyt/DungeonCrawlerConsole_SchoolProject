using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Mechanics
{
    internal class Vision
    {
        public static int VisionRange(Models.Player player, Models.LevelElement element)
        {
            int dx = element.X - player.X;
            int dy = element.Y - player.Y;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            return (int)distance;
        }
    }
}
