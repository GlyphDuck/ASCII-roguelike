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
            Render render = new Render(world,0, 0, width-2, height-4);

            Console.Clear();
            render.GetViewportWithEntities();

            while (run)
            {
                x = world.Creatures[0].X;
                y = world.Creatures[0].Y;
                ConsoleKey key = Console.ReadKey(true).Key;
                run = world.Update(key);
                render.UpdateEntityRendering(world.Creatures[0], x, y);
            }
        }
    }
}