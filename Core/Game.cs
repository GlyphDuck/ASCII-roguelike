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
            Console.Title = "ASCII Roguelike";
            Console.OutputEncoding = Encoding.UTF8;

            int viewportWidth = Console.WindowWidth;
            int viewportHeight = Console.WindowHeight;

            // Мир должен быть больше видимой области.
            int mapWidth = viewportWidth * 3;
            int mapHeight = viewportHeight * 3;

            var player = new Player(mapWidth / 2, mapHeight / 2);
            var world = new World(
                player,
                "Default World",
                difficulty: 1,
                height: mapHeight,
                width: mapWidth);

            var render = new Render(
                world,
                x: 0,
                y: 0,
                width: viewportWidth,
                height: viewportHeight);

            var controller = new PlayerController(
                player,
                world,
                render.Camera,
                new InputHandler());

            try
            {
                // Камера должна занять правильную позицию до первого кадра.
                controller.UpdateCamera();
                render.RenderFrame();

                bool isRunning = true;

                while (isRunning)
                {
                    ConsoleKey key = Console.ReadKey(intercept: true).Key;

                    // Сначала меняется состояние игрока и камеры.
                    isRunning = controller.Update(key);

                    if (isRunning)
                    {
                        // Затем строится и выводится новый кадр.
                        render.RenderFrame();
                    }
                }
            }
            finally
            {
                Console.ResetColor();
                Console.CursorVisible = true;
                Console.Clear();
            }
        }
    }
}