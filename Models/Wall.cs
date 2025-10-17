using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Models
{
    internal class Wall : LevelElement
    {
        public ConsoleColor BColor { get; set; }
        public Wall(int x, int y) : base(x, y, '#', ConsoleColor.Gray)
        {
            BColor = ConsoleColor.DarkGray;
        }
    }
}
