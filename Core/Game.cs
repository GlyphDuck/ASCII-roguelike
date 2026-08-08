using System.Text;
using ASCII_roguelike.Rendering;

namespace ASCII_roguelike.Core
{
    internal class Game
    {
        public void Run()
        {
            Console.CursorVisible = false;
            Console.Title = "ISCII Roguelike";
            Console.OutputEncoding = Encoding.UTF8;

            int height = Console.WindowHeight;
            int width = Console.WindowWidth;
            int x = 0;
            int y = 0;
            bool run = true;
            World world = new World("Default World", 1, height-4, width-2);
            Render render = new Render();

            Console.Clear();
            render.DrawFirst(world.WorldMap, world.Creatures, world.StaticEntities);

            while (run)
            {
                x = world.Creatures[0].X;
                y = world.Creatures[0].Y;
                ConsoleKey key = Console.ReadKey(true).Key;
                run = world.Update(key);
                render.DrawUpdate(world.WorldMap, world.Creatures[0], x, y);
            }
        }
    }
}