using NEU25G_Csharp_Labb2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Level
{
    internal class LevelData
    {
        private List<LevelElement> elements = new();
        public List<LevelElement> Elements { get { return elements; } }
        public (int x, int y) PlayerStartPosition { get; set; }

        public void Load(string fileName)
        {
            string[] lines = File.ReadAllLines(fileName);
            for (int row = 0; row < lines.Length; row++)
            {
                string line = lines[row];
                for (int col = 0; col < line.Length; col++)
                {
                    char c = line[col];
                    switch (c)
                    {
                        case '@': PlayerStartPosition = ( row, col ); break;
                        case '#': elements.Add(new Wall( row, col )); break;
                        case 'r': elements.Add(new Rat(row, col)); break;
                        case 's': elements.Add(new Snake(row, col)); break;
                    }

                }
            }
        }
    }
}
