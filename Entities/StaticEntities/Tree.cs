using ASCII_roguelike.Entites.StaticEntities;

namespace ASCII_roguelike.Entites.StaticEntities
{
    internal class Tree : StaticEntity
    {
        public Tree(int x, int y)
        {
            Symbol = '♣';
            Color = ConsoleColor.DarkGreen;
            BackgroundColor = ConsoleColor.Green;
            X = x;
            Y = y;
        }
    }
}
