using NEU25G_Csharp_Labb2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NEU25G_Csharp_Labb2.Game
{
    internal class GameRun(List<LevelElement> elements, Player player)
    {
        
        public void Run()
        {
            int turns = 0;
            DrawLevel();

            do
            {
                UI.UI.PrintTurns(turns);


                UI.UI.RenderUI(player);
                HandleInput();
                CheckIfCombat();

                RenderLevel();
                UpdateGameState();
                CheckIfCombat();


                if (player.Health <= 0)
                {
                    Console.WriteLine("You died!");
                    Console.ReadKey(true);
                    return;
                }

                turns++;
            } while (true);
        }
        private void DrawLevel()
        {
            player.IsVisible = true;
            player.Draw();
            UpdateGameState();
        }
        private void HandleInput()
        {
            var key = Console.ReadKey(true).Key;
            player.Update(elements, key);
        }
        private void CheckIfCombat()
        {
            if (player.InCombat)
            {
                HandleCombat();
                Console.Clear();
                DrawLevel();
            }
        }
        private void UpdateGameState()
        {
            foreach (var element in elements)
            {
                if (element is Player) continue;
                element.IsVisible = Mechanics.Vision.VisionRange(player, element) < 6;
                element.Draw();
            }
        }
        private void RenderLevel()
        {
            foreach (var enemy in elements.OfType<Enemy>())
            {
                enemy.Update(player, elements);
                //enemy.Draw();
            }
        }
        private void HandleCombat()
        {
            var attackedEnemy = elements.OfType<Enemy>().FirstOrDefault(e => e.InCombat);
            if (attackedEnemy != null)
            {
                Mechanics.Combat.CombatLoop(player, attackedEnemy, elements);
            }
            
        }
    }
}
