using ASCII_roguelike.Core;

namespace ASCII_roguelike.Rendering
{
    internal class Camera
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int CameraWidth { get; set; }
        public int CameraHeight { get; set; }
        public Camera()
        {
            X = 0;
            Y = 0;
            CameraWidth = 80;
            CameraHeight = 25;
        }

        public Camera(int x, int y, int cameraWidth, int cameraHeight)
        {
            X = x;
            Y = y;
            CameraWidth = cameraWidth;
            CameraHeight = cameraHeight;
        }

        public void Move(int deltaX, int deltaY, int speed)
        {
            X += deltaX * speed;
            Y += deltaY * speed;
        }

        public void FocusOnPlayer(int playerX, int playerY)
        {
            X = playerX - CameraWidth / 2;
            Y = playerY - CameraHeight / 2;
        }
    }
}