using System.Text;
using ASCII_roguelike.Entites.Creatures;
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
            Player player = new Player(width / 2, height / 2);
            World world = new World(player, "Default World", 1, height, width);
            Render render = new Render(world, 0, 0, width, height);
            PlayerController controller = new PlayerController(player, world, render.Camera, new InputHandler());

            Console.Clear();
            render.GetViewportWithEntities();

            while (run)
            {
                x = world.Creatures[0].X;
                y = world.Creatures[0].Y;
                ConsoleKey key = Console.ReadKey(true).Key;
                run = controller.Update(key);
                render.UpdateRendering(world.GetTileSymbol(x, y), world.GetTileColor(x, y), x, y);
                render.UpdateRendering(player.Symbol, player.Color, player.X, player.Y);
            }
        }
    }
}