using ASCII_roguelike.Core;
using ASCII_roguelike.Entites.Creatures;
using System;

namespace ASCII_roguelike.Rendering
{
    internal class Camera
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int CameraWidth { get; set; }
        public int CameraHeight { get; set; }
        public Player Target { get; set; }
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

        // Обновляет позицию камеры по целевому игроку и ограничивает по границам карты
        public void Update(World world)
        {
            if (Target == null || world == null)
                return;

            var (mapWidth, mapHeight) = world.WorldMap.GetMapSize();

            X = Target.X - CameraWidth / 2;
            Y = Target.Y - CameraHeight / 2;

            if (X < 0) X = 0;
            if (Y < 0) Y = 0;

            int maxX = Math.Max(0, mapWidth - CameraWidth);
            int maxY = Math.Max(0, mapHeight - CameraHeight);

            if (X > maxX) X = maxX;
            if (Y > maxY) Y = maxY;
        }
    }
}