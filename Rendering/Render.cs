using ASCII_roguelike.Core;
using ASCII_roguelike.Entites;
using ASCII_roguelike.UI;

namespace ASCII_roguelike.Rendering
{
    internal class Render
    {
        public Camera Camera { get; }
        public World World { get; }
        public UIGameWindow UI { get; }
        char[] Viewport { get; set; }
        ConsoleColor[] ColorViewport { get; set; }

        public char[] GetViewport()
        {
            char[] viewport = new char[Camera.CameraWidth * Camera.CameraHeight];
            ColorViewport = new ConsoleColor[Camera.CameraWidth * Camera.CameraHeight];
            char[] UIviewport = UI.GetInterfaceViewport();
            ConsoleColor[] UIColorViewport = UI.GetInterfaceColorViewport();
            for (int i = 0; i < Camera.CameraWidth; i++)
            {
                for (int j = 0; j < Camera.CameraHeight; j++)
                {
                    int worldX = Camera.X + i;
                    int worldY = Camera.Y + j;
                    if (worldX >= 0 && worldX < World.WorldMap.GetMapSize().Item1 && worldY >= 0 && worldY < World.WorldMap.GetMapSize().Item2)
                    {
                        if (UIviewport[j * Camera.CameraWidth + i] != ' ')
                        {
                            viewport[j * Camera.CameraWidth + i] = UIviewport[j * Camera.CameraWidth + i];
                            ColorViewport[j * Camera.CameraWidth + i] = UIColorViewport[j * Camera.CameraWidth + i];
                        }
                        else
                        {
                            viewport[j * Camera.CameraWidth + i] = World.WorldMap.Tiles[worldY, worldX].Symbol;
                            ColorViewport[j * Camera.CameraWidth + i] = World.WorldMap.Tiles[worldY, worldX].Color;
                        }
                    }
                    else
                    {
                        viewport[j * Camera.CameraWidth + i] = ' ';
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
                    Viewport[relativeY * Camera.CameraWidth + relativeX] = creature.Symbol;
                    ColorViewport[relativeY * Camera.CameraWidth + relativeX] = creature.Color;
                }
            }
            foreach (var entity in World.StaticEntities)
            {
                int relativeX = entity.X - Camera.X;
                int relativeY = entity.Y - Camera.Y;
                if (relativeX >= 0 && relativeX < Camera.CameraWidth && relativeY >= 0 && relativeY < Camera.CameraHeight)
                {
                    Viewport[relativeY * Camera.CameraWidth + relativeX] = entity.Symbol;
                    ColorViewport[relativeY * Camera.CameraWidth + relativeX] = entity.Color;
                }
            }

            Console.Clear();
            for (int j = 0; j < Camera.CameraHeight; j++)
            {
                for (int i = 0; i < Camera.CameraWidth; i++)
                {
                    Console.ForegroundColor = ColorViewport[j * Camera.CameraWidth + i];
                    Console.Write(Viewport[j * Camera.CameraWidth + i]);
                }
                if (j != Camera.CameraHeight - 1)
                    Console.WriteLine();
            }
        }

        public void UpdateEntityRendering(Entity entity, int prevX, int prevY)
        {
            Console.SetCursorPosition(prevX - Camera.X, prevY - Camera.Y);
            Console.ForegroundColor = World.WorldMap.Tiles[prevY, prevX].Color;
            Console.Write(World.WorldMap.Tiles[prevY, prevX].Symbol);
            Console.SetCursorPosition(entity.X - Camera.X, entity.Y - Camera.Y);
            Console.ForegroundColor = entity.Color;
            Console.Write(entity.Symbol);
        }

        public Render(World world, int x, int y, int width, int height)
        {
            Camera = new Camera(x, y, width, height);
            World = world;
            UI = new UIGameWindow(width, height);
        }
    }
}
