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
            // Build new viewport (tiles + UI)
            ConsoleCell[] newViewport = GetViewport();

            // Overlay creatures
            foreach (var creature in World.Creatures)
            {
                int relativeX = creature.X - Camera.X;
                int relativeY = creature.Y - Camera.Y;
                if (relativeX >= 0 && relativeX < Camera.CameraWidth && relativeY >= 0 && relativeY < Camera.CameraHeight)
                {
                    newViewport[relativeY * Camera.CameraWidth + relativeX] = new ConsoleCell(creature.Symbol, creature.Color);
                }
            }

            // Overlay static entities
            foreach (var entity in World.StaticEntities)
            {
                int relativeX = entity.X - Camera.X;
                int relativeY = entity.Y - Camera.Y;
                if (relativeX >= 0 && relativeX < Camera.CameraWidth && relativeY >= 0 && relativeY < Camera.CameraHeight)
                {
                    newViewport[relativeY * Camera.CameraWidth + relativeX] = new ConsoleCell(entity.Symbol, entity.Color);
                }
            }

            // Determine whether a full redraw is needed (first frame or uninitialized buffer)
            bool fullRedraw = Viewport == null;
            if (!fullRedraw)
            {
                for (int i = 0; i < Viewport.Length; i++)
                {
                    if (Viewport[i] == null)
                    {
                        fullRedraw = true;
                        break;
                    }
                }
            }

            if (fullRedraw)
            {
                // Full screen draw for the first frame or when buffer is not initialized
                Console.Clear();
                for (int j = 0; j < Camera.CameraHeight; j++)
                {
                    for (int i = 0; i < Camera.CameraWidth; i++)
                    {
                        var cell = newViewport[j * Camera.CameraWidth + i];
                        Console.ForegroundColor = cell.Color;
                        Console.Write(cell.Symbol);
                    }
                    if (j != Camera.CameraHeight - 1)
                        Console.WriteLine();
                }
            }
            else
            {
                // Incremental update: only redraw changed cells
                for (int j = 0; j < Camera.CameraHeight; j++)
                {
                    for (int i = 0; i < Camera.CameraWidth; i++)
                    {
                        int idx = j * Camera.CameraWidth + i;
                        var oldCell = Viewport[idx];
                        var newCell = newViewport[idx];
                        if (oldCell.Symbol != newCell.Symbol || oldCell.Color != newCell.Color)
                        {
                            UpdateRendering(newCell.Symbol, newCell.Color, i, j);
                        }
                    }
                }
            }

            // Swap buffers
            Viewport = newViewport;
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
            Viewport = new ConsoleCell[width * height];
        }
    }
}
