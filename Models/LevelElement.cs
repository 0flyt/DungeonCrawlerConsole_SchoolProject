using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Models
{
    internal abstract class LevelElement
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Model { get; set; }
        public ConsoleColor Color { get; set; }
        private bool _IsVisible;

        public bool IsVisible
        {
            get { return _IsVisible; }
            set 
            {
                if (this is Wall && _IsVisible)
                {
                    return;
                }
                _IsVisible = value; 
            }
        }

        public LevelElement( int y, int x, char model, ConsoleColor color)
        {
            X = x;
            Y = y;
            Model = model;
            Color = color;
        }

        public void Draw()
        {
            Console.ForegroundColor = Color;
            Console.SetCursorPosition(X +20, Y + 5);
            if (IsVisible)
            {
                Console.Write(Model);
            }
            else
            {
                Console.Write(' ');
            }
                Console.ResetColor();
        }
    }
}
