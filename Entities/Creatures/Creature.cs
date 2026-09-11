namespace ASCII_roguelike.Entites.Creatures
{
    internal class Creature : Entity
    {
        public int HP { get; set; } = 100;
        public int Speed { get; protected set; } = 0;
        public void Move(int dx, int dy)
        {
            this.X += dx * Speed;
            this.Y += dy * Speed;
        }
        public void TakeDamage(int damage)
        {
            HP -= damage;
            if (HP < 0) HP = 0;
        }
        public Creature()
        {
            HP = 100;
            X = 0;
            Y = 0;
            Symbol = 'C';
            Color = ConsoleColor.Green;
            Speed = 1;
        }
        public Creature(
            int x,
            int y,
            int speed,
            int hp,
            char symbol,
            ConsoleColor color,
            ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            HP = hp;
            X = x;
            Y = y;
            Symbol = symbol;
            Color = color;
            BackgroundColor = backgroundColor;
            Speed = speed;
        }
    }
}
