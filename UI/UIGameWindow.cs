using System.Runtime.ExceptionServices;

namespace ASCII_roguelike.UI
{
    internal class UIGameWindow
    {
        int Width { get; set; }
        int Height { get; set; }
        List<InterfaceTile> InterfaceTiles { get; set; } = new List<InterfaceTile>();

        public char[] GetInterfaceViewport()
        {
            char[] viewport = new char[Width * Height];
            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    var tile = InterfaceTiles.FirstOrDefault(t => t.X == i && t.Y == j);
                    if (tile != null)
                    {
                        viewport[j * Width + i] = tile.Symbol;
                    }
                    else
                    {
                        viewport[j * Width + i] = ' ';
                    }
                }
            }
            return viewport;
        }

        public ConsoleColor[] GetInterfaceColorViewport()
        {
            ConsoleColor[] colorViewport = new ConsoleColor[Width * Height];
            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    var tile = InterfaceTiles.FirstOrDefault(t => t.X == i && t.Y == j);
                    if (tile != null)
                    {
                        colorViewport[j * Width + i] = tile.Color;
                    }
                    else
                    {
                        colorViewport[j * Width + i] = ConsoleColor.Black;
                    }
                }
            }
            return colorViewport;
        }

        public UIGameWindow(int width, int height)
        {
            Width = width;
            Height = height;

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '╔', ConsoleColor.White));
                    }
                    else if (i == Width - 1 && j == 0)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '╗', ConsoleColor.White));
                    }
                    else if (i == 0 && j == Height - 1)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '╚', ConsoleColor.White));
                    }
                    else if (i == Width - 1 && j == Height - 1)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '╝', ConsoleColor.White));
                    }
                    else if (j == Height - 3)
                    {
                        if (i == 0)
                        {
                            InterfaceTiles.Add(new InterfaceTile(i, j, '╠', ConsoleColor.White));
                        }
                        else if (i == Width - 1)
                        {
                            InterfaceTiles.Add(new InterfaceTile(i, j, '╣', ConsoleColor.White));
                        }
                    }
                    else if (j == 0 || j == Height - 1 || j == Height - 3)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '═', ConsoleColor.White));
                    }
                    else if (i == 0 || i == Width - 1)
                    {
                        InterfaceTiles.Add(new InterfaceTile(i, j, '║', ConsoleColor.White));
                    }
                }
            }
        }
    }
}