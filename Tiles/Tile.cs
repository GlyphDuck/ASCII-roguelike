namespace ASCII_roguelike.Tiles
{
    public class Tile
    {
        public char Symbol { get; }
        public bool Walkable { get; }
        public ConsoleColor Color { get; }
        public ConsoleColor BackgroundColor { get; }

        public Tile(
            char symbol,
            bool walkable,
            ConsoleColor color,
            ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            Symbol = symbol;
            Walkable = walkable;
            Color = color;
            BackgroundColor = backgroundColor;
        }

        public Tile(char symbol) : this(
            symbol,
            true,
            ConsoleColor.White,
            ConsoleColor.Black)
        {
        }

        public Tile(
            char symbol,
            ConsoleColor color,
            ConsoleColor backgroundColor = ConsoleColor.Black) : this(
                symbol,
                true,
                color,
                backgroundColor)
        {
        }

        public bool IsWalkable { get { return Walkable; } }
    }
}
