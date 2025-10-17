using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Mechanics
{
    internal class Dice
    {
        public int NumberOfDice { get; set; }
        public int SidesPerDice { get; set; }
        public int Modifier { get; set; }

        Random random = new Random();
        public Dice(int numberOfDice, int sidesPerDice, int modifier)
        {
            NumberOfDice = numberOfDice;
            SidesPerDice = sidesPerDice;
            Modifier = modifier;
            
        }
        public int Throw()
        {
            int total = Modifier;
            for (int i = 0; i < NumberOfDice; i++)
            {
                total += random.Next(1, SidesPerDice);
            }
            return total;
        }

        //private static string MinAndMaxDmg(int NumberOfDice, int SidesPerDice, int Modifier)
        //{
        //    int min = 1 * NumberOfDice + Modifier;
        //    int max = SidesPerDice * NumberOfDice + Modifier;
        //    return $"{min.ToString()}-{max.ToString()}";
        //}

        public override string ToString()
        {
            return $"{NumberOfDice.ToString()}D{SidesPerDice.ToString()}+{Modifier.ToString()}";
        }
    }
}
