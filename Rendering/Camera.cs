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

        public char[] GetCameraVision(Map map)
        {
            char[] vision = new char[Width * Height];
            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    int mapX = X + j;
                    int mapY = Y + i;
                    if (mapX >= 0 && mapX < map.GetMapSize().Item1 && mapY >= 0 && mapY < map.GetMapSize().Item2)
                    {
                        vision[i * Width + j] = map.GetTile(mapX, mapY).Symbol;
                    }
                    else
                    {
                        vision[i * Width + j] = ' ';
                    }
                }
            }
            return vision;
        }

        public void Move(int dX, int dY)
        {
            X += dX;
            Y += dY;
        }
    }
}