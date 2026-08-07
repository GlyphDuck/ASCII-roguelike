namespace ASCII_roguelike.Tiles
{
    public class Tile
    {
        public char Symbol { get; }
        public bool Walkable { get; }
        public ConsoleColor Color { get; }

        public Tile (char symbol, bool walkable, ConsoleColor color)
        {
            Symbol = symbol;
            Walkable = walkable;
            Color = color;
        }

        public Tile(char symbol)
        {
            Symbol = symbol;
            Walkable = true;
            Color = ConsoleColor.White;
        }

        public Tile(char symbol, ConsoleColor color)
        {
            Symbol = symbol;
            Walkable = true;
            Color = color;
        }

        public bool IsWalkable { get { return Walkable; } }
    }
}