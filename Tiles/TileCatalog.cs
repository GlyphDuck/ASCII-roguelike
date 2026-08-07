namespace ASCII_roguelike.Tiles
{
    internal static class TileCatalog
    {
        public static readonly Tile Field = new Tile('▒', true, ConsoleColor.Green);
        public static readonly Tile Water = new Tile('~', false, ConsoleColor.Blue);
        public static readonly Tile Void = new Tile(' ', false, ConsoleColor.White);
        public static readonly Tile MapBorderTopLeft = new Tile('╔', false, ConsoleColor.White);
        public static readonly Tile MapBorderBottomLeft = new Tile('╚', false, ConsoleColor.White);
        public static readonly Tile MapBorderTopRight = new Tile('╗', false, ConsoleColor.White);
        public static readonly Tile MapBorderBottomRight = new Tile('╝', false, ConsoleColor.White);
        public static readonly Tile MapBorderVerticalRight = new Tile('╣', false, ConsoleColor.White);
        public static readonly Tile MapBorderVerticalLeft = new Tile('╠', false, ConsoleColor.White);
        public static readonly Tile MapBorderCenter = new Tile('╬', false, ConsoleColor.White);
        public static readonly Tile MapBorderTopDown = new Tile('╦', false, ConsoleColor.White);
        public static readonly Tile MapBorderBottomUp = new Tile('╩', false, ConsoleColor.White);
        public static readonly Tile MapBorderHorizontal = new Tile('═', false, ConsoleColor.White);
        public static readonly Tile MapBorderVertical = new Tile('║', false, ConsoleColor.White);
    }
}