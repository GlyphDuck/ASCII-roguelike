namespace ASCII_roguelike.Rendering
{
    internal class ConsoleCell
    {
        public char Symbol { get; set; }
        public ConsoleColor Color { get; set; }
        public ConsoleCell(char symbol, ConsoleColor color)
        {
            Symbol = symbol;
            Color = color;
        }
    }
}
