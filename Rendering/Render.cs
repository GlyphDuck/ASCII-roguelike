using ASCII_roguelike.Core;
using ASCII_roguelike.Entites;
using ASCII_roguelike.Entites.Creatures;
using ASCII_roguelike.UI;

namespace ASCII_roguelike.Rendering
{
    internal class Render
    {
        public Camera Camera { get; }
        public World World { get; }
        public UIGameWindow UI { get; }
        ConsoleCell[] Viewport { get; set; }

        public ConsoleCell[] GetViewport()
        {
            ConsoleCell[] viewport = new ConsoleCell[Camera.CameraWidth * Camera.CameraHeight];
            ConsoleCell[] UIviewport = UI.GetInterfaceViewport();
            for (int i = 0; i < Camera.CameraWidth; i++)
            {
                for (int j = 0; j < Camera.CameraHeight; j++)
                {
                    int worldX = Camera.X + i;
                    int worldY = Camera.Y + j;
                    if (worldX >= 0 && worldX < World.WorldMap.GetMapSize().Item1 && worldY >= 0 && worldY < World.WorldMap.GetMapSize().Item2)
                    {
                        if (UIviewport[j * Camera.CameraWidth + i].Symbol != ' ')
                            viewport[j * Camera.CameraWidth + i] = UIviewport[j * Camera.CameraWidth + i];
                        else
                            viewport[j * Camera.CameraWidth + i] = new ConsoleCell(World.WorldMap.Tiles[worldY, worldX].Symbol, World.WorldMap.Tiles[worldY, worldX].Color);
                    }
                    else
                    {
                        viewport[j * Camera.CameraWidth + i] = new ConsoleCell(' ', ConsoleColor.White);
                    }
                }
            }
            return viewport;
        }

        public void GetViewportWithEntities()
        {
            Viewport = GetViewport();

            foreach (var creature in World.Creatures)
            {
                int relativeX = creature.X - Camera.X;
                int relativeY = creature.Y - Camera.Y;
                if (relativeX >= 0 && relativeX < Camera.CameraWidth && relativeY >= 0 && relativeY < Camera.CameraHeight)
                {
                    Viewport[relativeY * Camera.CameraWidth + relativeX] = new ConsoleCell(creature.Symbol, creature.Color);
                }
            }
            foreach (var entity in World.StaticEntities)
            {
                int relativeX = entity.X - Camera.X;
                int relativeY = entity.Y - Camera.Y;
                if (relativeX >= 0 && relativeX < Camera.CameraWidth && relativeY >= 0 && relativeY < Camera.CameraHeight)
                {
                    Viewport[relativeY * Camera.CameraWidth + relativeX] = new ConsoleCell(entity.Symbol, entity.Color);
                }
            }

            Console.Clear();
            for (int j = 0; j < Camera.CameraHeight; j++)
            {
                for (int i = 0; i < Camera.CameraWidth; i++)
                {
                    Console.ForegroundColor = Viewport[j * Camera.CameraWidth + i].Color;
                    Console.Write(Viewport[j * Camera.CameraWidth + i].Symbol);
                }
                if (j != Camera.CameraHeight - 1)
                    Console.WriteLine();
            }
        }

        public void UpdateRendering(char symbol, ConsoleColor color, int x, int y)
        {
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = color;
            Console.Write(symbol);
        }

        public Render(World world, int x, int y, int width, int height)
        {
            Camera = new Camera(x, y, width, height);
            World = world;
            UI = new UIGameWindow(width, height);
        }
    }
}
