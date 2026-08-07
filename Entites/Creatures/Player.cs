namespace ASCII_roguelike.Entites.Creatures
{
    internal class Player : Creature
    {
        public Player(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = 'ʘ';
            Color = ConsoleColor.Cyan;
        }
    } 
}