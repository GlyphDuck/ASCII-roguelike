namespace ASCII_roguelike.Rendering
{
    internal class ConsoleCell
    {
        public char Symbol { get; set; }
        public ConsoleColor Color { get; set; }
        public ConsoleColor BackgroundColor { get; set; }

        public ConsoleCell(
            char symbol,
            ConsoleColor color,
            ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            Symbol = symbol;
            Color = color;
            BackgroundColor = backgroundColor;
        }
    }
}
