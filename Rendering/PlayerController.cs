using ASCII_roguelike.Entites.Creatures;
using ASCII_roguelike.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace ASCII_roguelike.Core
{
    // Контроллер отвечает за ввод игрока и перемещение персонажа по миру.
    // После каждого допустимого шага камера подстраивается под новую позицию героя.
    internal class PlayerController
    {
        private Player _player;
        private World _world;
        private Camera _camera;
        private InputHandler _inputHandler;

        public PlayerController(Player player, World world, Camera camera, InputHandler inputHandler)
        {
            _player = player;
            _world = world;
            _camera = camera;
            _inputHandler = inputHandler;
            // Камера всегда будет следовать за игроком, поэтому привязываем её к персонажу.
            _camera.Target = _player;
        }

        // Обрабатывает нажатие клавиши и преобразует его в действие перемещения или выход из игры.
        public bool Update(ConsoleKey key)
        {
            var action = _inputHandler.GetAction(key);
            switch (action)
            {
                case InputHandler.InputAction.MoveUp:
                    Move(0, -1);
                    return true;
                case InputHandler.InputAction.MoveDown:
                    Move(0, 1);
                    return true;
                case InputHandler.InputAction.MoveLeft:
                    Move(-1, 0);
                    return true;
                case InputHandler.InputAction.MoveRight:
                    Move(1, 0);
                    return true;
                case InputHandler.InputAction.Escape:
                    return false;
                default: return true;
            }
        }

        // Двигает игрока в указанном направлении, если целевая клетка доступна.
        public void Move(int x, int y)
        {
            int newX = _player.X + x * _player.Speed;
            int newY = _player.Y + y * _player.Speed;

            if (!_world.CanMove(newX, newY))
                return;

            _player.Move(x, y);

            UpdateCamera();
        }

        // После перемещения обновляет позицию камеры, чтобы игрок всегда оставался в центре видимой области.
        public void UpdateCamera()
        {
            _camera.Update(_world);
        }
    }
}
