namespace ASCII_roguelike.Core
{
    internal class InputHandler
    {
        public enum InputAction
        {
            None,
            MoveUp,
            MoveDown,
            MoveLeft,
            MoveRight,
            Escape
        }

        private readonly Dictionary<ConsoleKey, InputAction> keyValues;

        public InputHandler()
        {
            keyValues = new Dictionary<ConsoleKey, InputAction>
            {
                { ConsoleKey.W, InputAction.MoveUp },
                { ConsoleKey.S, InputAction.MoveDown },
                { ConsoleKey.A, InputAction.MoveLeft },
                { ConsoleKey.D, InputAction.MoveRight },
                { ConsoleKey.UpArrow, InputAction.MoveUp },
                { ConsoleKey.DownArrow, InputAction.MoveDown },
                { ConsoleKey.LeftArrow, InputAction.MoveLeft },
                { ConsoleKey.RightArrow, InputAction.MoveRight },
                { ConsoleKey.Escape, InputAction.Escape }
            };
        }

        public InputAction GetAction(ConsoleKey key)
        {
            if (keyValues.TryGetValue(key, out InputAction action))
            {
                return action;
            }
            return InputAction.None;
        }
    }
}