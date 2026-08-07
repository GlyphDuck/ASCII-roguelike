namespace ASCII_roguelike.Entites
{
    internal abstract class Entity
    {
        public char Symbol { get; protected set; }
        public ConsoleColor Color { get; protected set; }
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public void SetPosition(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }
        public void SetSymbol(char symbol)
        {
            this.Symbol = symbol;
        }
        public void SetColor(ConsoleColor color)
        {
            this.Color = color;
        }
        public Entity()
        {
            Symbol = ' ';
            Color = ConsoleColor.White;
            X = 0;
            Y = 0;
        }

        public Entity(int x, int y)
        {
            Symbol = ' ';
            Color = ConsoleColor.White;
            X = x;
            Y = y;
        }

        public Entity(char symbol, ConsoleColor color, int x, int y)
        {
            Symbol = symbol;
            Color = color;
            X = x;
            Y = y;
        }
    }
}
