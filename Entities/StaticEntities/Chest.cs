namespace ASCII_roguelike.Entites.StaticEntities
{
    internal class Chest : StaticEntity
    {
        public bool IsOpened { get; set; } = false;
        public string Loot { get; set; } = "Gold";
        public Chest(int x, int y)
        {
            Symbol = '■';
            Color = ConsoleColor.Yellow;
            X = x;
            Y = y;
        }

        public new void Interact()
        {
            if (!IsOpened)
            {
                IsOpened = true;
                Symbol = '□';
                Color = ConsoleColor.DarkYellow;
            }
        }
    }
}
