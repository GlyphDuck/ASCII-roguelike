using ASCII_roguelike.Core;
using ASCII_roguelike.UI;

namespace ASCII_roguelike.Rendering
{
    // Отвечает за визуализацию мира в консоли: карта, интерфейс и сущности объединяются в один буфер.
    internal class Render
    {
        public Camera Camera { get; }
        public World World { get; }
        public UIGameWindow UI { get; }
        ConsoleCell?[] Viewport { get; set; }

        // Создаёт видимую область камеры: берёт тайлы из мира и накладывает поверх них интерфейс.
        public ConsoleCell[] GetViewport()
        {
            ConsoleCell[] viewport = new ConsoleCell[Camera.CameraWidth * Camera.CameraHeight];
            ConsoleCell?[] UIviewport = UI.GetInterfaceViewport();
            for (int i = 0; i < Camera.CameraWidth; i++)
            {
                for (int j = 0; j < Camera.CameraHeight; j++)
                {
                    int worldX = Camera.X + i;
                    int worldY = Camera.Y + j;
                    if (worldX >= 0 && worldX < World.WorldMap.GetMapSize().Item1 && worldY >= 0 && worldY < World.WorldMap.GetMapSize().Item2)
                    {
                        ConsoleCell? uiCell = UIviewport[j * Camera.CameraWidth + i];
                        if (uiCell is not null)
                            viewport[j * Camera.CameraWidth + i] = uiCell;
                        else
                        {
                            var tile = World.WorldMap.Tiles[worldY, worldX];
                            viewport[j * Camera.CameraWidth + i] = new ConsoleCell(
                                tile.Symbol,
                                tile.Color,
                                tile.BackgroundColor);
                        }
                    }
                    else
                    {
                        viewport[j * Camera.CameraWidth + i] = new ConsoleCell(
                            ' ',
                            ConsoleColor.White,
                            ConsoleColor.Black);
                    }
                }
            }
            return viewport;
        }


        // Приводит один символ в конкретную позицию консоли, не перерисовывая весь экран.
        public void UpdateRendering(
            char symbol,
            ConsoleColor color,
            ConsoleColor backgroundColor,
            int x,
            int y)
        {
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = color;
            Console.BackgroundColor = backgroundColor;
            Console.Write(symbol);
        }

        public void RenderFrame()
        {
            ConsoleCell[] frame = ComposeFrame();
            Flush(frame);
        }

        private ConsoleCell[] ComposeFrame()
        {
            int width = Camera.CameraWidth;
            int height = Camera.CameraHeight;

            var frame = new ConsoleCell[width * height];

            DrawMap(frame);
            DrawStaticEntities(frame);
            DrawCreatures(frame);
            DrawInterface(frame);

            return frame;
        }

        private void Flush(ConsoleCell[] frame)
        {
            int width = Camera.CameraWidth;
            int height = Camera.CameraHeight;
            ConsoleCell?[] oldViewport = Viewport;

            bool fullRedraw = oldViewport.Length != frame.Length;

            if (!fullRedraw)
            {
                for (int i = 0; i < oldViewport.Length; i++)
                {
                    if (oldViewport[i] == null)
                    {
                        fullRedraw = true;
                        break;
                    }
                }
            }

            if (fullRedraw) Console.Clear();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    ConsoleCell newCell = frame[index];
                    ConsoleCell? oldCell = fullRedraw ? null : oldViewport[index];

                    bool changed = fullRedraw ||
                        oldCell is null ||
                        oldCell.Symbol != newCell.Symbol ||
                        oldCell.Color != newCell.Color ||
                        oldCell.BackgroundColor != newCell.BackgroundColor;

                    if (!changed) continue;

                    Console.SetCursorPosition(x, y);
                    Console.ForegroundColor = newCell.Color;
                    Console.BackgroundColor = newCell.BackgroundColor;
                    Console.Write(newCell.Symbol);
                }
            }

            Console.ResetColor();
            Viewport = frame;
        }

        private void DrawMap(ConsoleCell[] frame)
        {
            int width = Camera.CameraWidth;
            int height = Camera.CameraHeight;
            var (mapWidth, mapHeight) = World.WorldMap.GetMapSize();

            for (int screenY = 0; screenY < height; screenY++)
            {
                for (int screenX = 0; screenX < width; screenX++)
                {
                    int worldX = Camera.X + screenX;
                    int worldY = Camera.Y + screenY;
                    int index = screenY * width + screenX;

                    if (worldX >= 0 && worldX < mapWidth
                        && worldY >= 0 && worldY < mapHeight)
                    {
                        var tile = World.WorldMap.GetTile(worldX, worldY);
                        frame[index] = new ConsoleCell(
                            tile.Symbol,
                            tile.Color,
                            tile.BackgroundColor);
                    }
                    else
                    {
                        frame[index] = new ConsoleCell(
                            ' ',
                            ConsoleColor.White,
                            ConsoleColor.Black);
                    }
                }
            }
        }
        private void DrawStaticEntities(ConsoleCell[] frame)
        {
            foreach (var entity in World.StaticEntities)
            {
                if (!TryGetScreenPosition(
                    entity.X,
                    entity.Y,
                    out int x,
                    out int y))
                {
                    continue;
                }
                int index = y * Camera.CameraWidth + x;
                frame[index] = new ConsoleCell(
                    entity.Symbol,
                    entity.Color,
                    entity.BackgroundColor);
            }
        }

        private void DrawCreatures(ConsoleCell[] frame)
        {
            foreach (var creature in World.Creatures)
            {
                if (!TryGetScreenPosition(
                    creature.X,
                    creature.Y,
                    out int x,
                    out int y))
                {
                    continue;
                }

                int index = y * Camera.CameraWidth + x;
                frame[index] = new ConsoleCell(
                    creature.Symbol,
                    creature.Color,
                    creature.BackgroundColor);
            }
        }

        private void DrawInterface(ConsoleCell[] frame)
        {
            ConsoleCell?[] ui = UI.GetInterfaceViewport();

            for (int i = 0; i < ui.Length; i++)
            {
                ConsoleCell? uiCell = ui[i];
                if (uiCell is not null)
                {
                    frame[i] = uiCell;
                }
            }
        }

        private bool TryGetScreenPosition(
            int worldX,
            int worldY,
            out int screenX,
            out int screenY)
        {
            screenX = worldX - Camera.X;
            screenY = worldY - Camera.Y;

            return screenX >= 0 && screenY >= 0 &&
                screenX < Camera.CameraWidth && screenY < Camera.CameraHeight;
        }

        public Render(World world, int x, int y, int width, int height)
        {
            Camera = new Camera(x, y, width, height);
            World = world;
            UI = new UIGameWindow(width, height);
            Viewport = new ConsoleCell?[width * height];
        }
    }
}
