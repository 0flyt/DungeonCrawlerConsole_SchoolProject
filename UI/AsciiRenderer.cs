using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.UI
{
    internal class AsciiRenderer
    {
        public List<string> Lines { get; set; }

        public void Load(string fileName)
        {
            Lines = File.ReadAllLines(fileName).ToList();
        }
        public void Draw(int startX, int startY)
        {
            for (int i = 0; i < Lines.Count; i++)
            {
                Console.SetCursorPosition(startX, startY + i);
                Console.Write(Lines[i]);
            }
        }
    }
}
