using ASCII_roguelike.Core;
using ASCII_roguelike.Entites.Creatures;
using System;

namespace ASCII_roguelike.Rendering
{
    // Камера задаёт прямоугольную область мира, которую видит игрок.
    // Она следует за персонажем и ограничивает область видимости границами карты.
    internal class Camera
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int CameraWidth { get; set; }
        public int CameraHeight { get; set; }
        public Player? Target { get; set; }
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

        // Сдвигает окно камеры на заданное смещение. Используется для ручного движения.
        public void Move(int deltaX, int deltaY, int speed)
        {
            X += deltaX * speed;
            Y += deltaY * speed;
        }

        // Центрирует камеру на координатах игрока, удерживая его в центре экрана.
        public void FocusOnPlayer(int playerX, int playerY)
        {
            X = playerX - CameraWidth / 2;
            Y = playerY - CameraHeight / 2;
        }

        // Центрирует камеру на цели, чтобы персонаж оставался в центре видимой области.
        public void CenterOnTarget()
        {
            if (Target == null)
                return;

            X = Target.X - CameraWidth / 2;
            Y = Target.Y - CameraHeight / 2;
        }

        // Обновляет позицию камеры по целевому игроку и ограничивает её по границам карты,
        // чтобы не выходить за пределы мира при движении персонажа.
        public void Update(World world)
        {
            if (Target == null || world == null)
                return;

            var (mapWidth, mapHeight) = world.WorldMap.GetMapSize();

            // Камера следует за игроком по координатам мира.
            // Важно: камера не должна ограничивать движение персонажа;
            // она лишь определяет, какая область мира видна в Viewport.
            CenterOnTarget();

            if (X < 0) X = 0;
            if (Y < 0) Y = 0;

            int maxX = Math.Max(0, mapWidth - CameraWidth);
            int maxY = Math.Max(0, mapHeight - CameraHeight);

            if (X > maxX) X = maxX;
            if (Y > maxY) Y = maxY;
        }
    }
}
