using ASCII_roguelike.Rendering;
using System.Runtime.ExceptionServices;

namespace ASCII_roguelike.UI
{
    internal class UIGameWindow
    {
        int Width { get; set; }
        int Height { get; set; }
        ConsoleCell[] ConsoleInterface { get; set; }

        public ConsoleCell[] GetInterfaceViewport()
        {
            return ConsoleInterface;
        }

        public UIGameWindow(int width, int height)
        {
            Width = width;
            Height = height;
            ConsoleInterface = new ConsoleCell[Width * Height];

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('╔', ConsoleColor.White);
                    }
                    else if (i == Width - 1 && j == 0)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('╗', ConsoleColor.White);
                    }
                    else if (i == 0 && j == Height - 1)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('╚', ConsoleColor.White);
                    }
                    else if (i == Width - 1 && j == Height - 1)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('╝', ConsoleColor.White);
                    }
                    else if (j == Height - 3)
                    {
                        if (i == 0)
                        {
                            ConsoleInterface[i + j * Width] = new ConsoleCell('╠', ConsoleColor.White);
                        }
                        else if (i == Width - 1)
                        {
                            ConsoleInterface[i + j * Width] = new ConsoleCell('╣', ConsoleColor.White);
                        }
                        else
                        {
                            ConsoleInterface[i + j * Width] = new ConsoleCell('═', ConsoleColor.White);
                        }
                    }
                    else if (j == 0 || j == Height - 1)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('═', ConsoleColor.White);
                    }
                    else if (i == 0 || i == Width - 1)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('║', ConsoleColor.White);
                    }
                    else if (j == Height - 2)
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell('.', ConsoleColor.White);
                    }
                    else
                    {
                        ConsoleInterface[i + j * Width] = new ConsoleCell(' ', ConsoleColor.White);
                    }
                }
            }
        }
    }
}