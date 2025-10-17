using NEU25G_Csharp_Labb2.Level;
using NEU25G_Csharp_Labb2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace NEU25G_Csharp_Labb2.Mechanics
{
    internal class Combat
    {
        public static void CombatLoop(Player player, Enemy enemy, List<LevelElement> elements)
        {
            while (player.InCombat && enemy.InCombat)
            {
                
                CombatStarts(player, enemy);
                ResolveAttack(player, enemy, elements);
                if (enemy.Health > 0)
                {
                ResolveAttack(player, enemy, elements);
                }
 
                player.InCombat = false;
                enemy.InCombat = false;

            }   
        }
        public static void CombatStarts(Player player, Enemy enemy)
        {
            UI.UI.PrintFrame(21, 80, 3, 3);
            UI.UI.PrintCharacter("player");
            UI.UI.PrintCharacter(enemy.Name.ToLower());

            UI.UI.RenderFightStats(player, enemy);
            Console.ReadKey(true);
        }

        public static void ResolveAttack(Player player, Enemy enemy, List<LevelElement> elements)
        {
            var attack = player.IsAttacker 
                ? player.Attack.Throw() 
                : enemy.Attack.Throw();
            var defence = player.IsAttacker 
                ? enemy.Defence.Throw() 
                : player.Defence.Throw();

            UI.UI.RenderFightStats(player, enemy);

            UI.UI.PrintMessage($"{(
                player.IsAttacker
                ? $"You attacked with {attack}."
                : $"{enemy.Name} attacked you with {attack}."
                )}");

            UI.UI.PrintMessage($"{(
                player.IsAttacker
                ? $"{enemy.Name} defended with {defence}."
                : $"You defended with {defence}"
                )}");

            UI.UI.RenderFightStats(player, enemy);
            if (attack - defence > 0)
            {
                UI.UI.PrintMessage($"{(
                    player.IsAttacker
                    ? $"{enemy.Name} took {attack - defence} damage."
                    : $"You took {attack - defence} damage.")}");

                if (player.IsAttacker)
                {
                    enemy.Health -= attack - defence;
                }
                else
                {
                    player.Health -= attack - defence;
                }

                if (enemy.Health <= 0)
                {
                    UI.UI.RenderFightStats(player, enemy);
                    UI.UI.PrintMessage($" {enemy.Name} died.");

                    elements.Remove(enemy);
                    
                    return;
                }
            }
            else
            {
                UI.UI.RenderFightStats(player, enemy);
                UI.UI.PrintMessage($"{(player.IsAttacker ? $"{enemy.Name} took no damage." : $"You took no damage.")}");
            }
            UI.UI.RenderFightStats(player, enemy);
            Console.ReadKey(true);
            player.IsAttacker = !player.IsAttacker;
            
        }

    }

}
