namespace ASCII_roguelike.Entites.StaticEntities
{
    internal class StaticEntity : Entity
    {
        public void Interact()
        {
            // Define interaction logic here
        }

        public bool IsPassable()
        {
            // Define passability logic here
            return false; // Example: static entities are not passable by default
        }

        public StaticEntity() { }
    }
}
