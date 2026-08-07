using System;
using System.Collections.Generic;
using System.Text;

namespace ASCII_roguelike.Rendering
{
    internal class Camera
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }

        public Camera(int width, int height, int x, int y)
        { Width = width; Height = height; X = x; Y = y; }

        public Camera(int width, int height)
        { Width = width; Height = height; X = 0; Y = 0; }

        public Camera()
        { Width = Console.WindowWidth; Height = Console.WindowHeight; X = 0; Y = 0; }
    }
}
