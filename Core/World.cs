using ASCII_roguelike.Entites.Creatures;
using ASCII_roguelike.Entites.StaticEntities;
using ASCII_roguelike.Entites;

namespace ASCII_roguelike.Core
{
    // Мир игры: хранит карту, сущности, игрока и правила перемещения.
    // Вся игровая логика опирается на этот класс: проверка тайлов, столкновений и взаимодействий между объектами.
    internal class World
    {
        public List<Creature> Creatures { get; private set; } = new List<Creature>();
        public List<StaticEntity> StaticEntities { get; private set; } = new List<StaticEntity>();
        public int Difficulty { get; private set; }
        public string Name { get; private set; }
        public Map WorldMap { get; private set; } = new Map();

        // Создаёт новый мир: добавляет игрока, генерирует окружение и строит карту.
        public World(Player player, string name, int difficulty, int height, int width)
        {
            Creatures.Add(player);
            StaticEntities.AddRange(StaticEntitiesGenerator.GenerateTrees(width, height, Random.Shared.Next(Math.Min(width, height), width * height / 10), width / 2, height / 2));
            Name = name;
            Difficulty = difficulty;
            WorldMap.Generate(height, width);
        }

        // Попытка переместить любую сущность на dx/dy, но только если новая клетка доступна.
        public void TryMoveCreature(Creature creature, int dx, int dy)
        {
            int newX = creature.X + dx * creature.Speed;
            int newY = creature.Y + dy * creature.Speed;
            if (CanMove(newX, newY))
            {
                creature.Move(dx, dy);
            }
        }

        // Проверяет, можно ли встать в указанную клетку:
        // 1) не выходит за границы карты,
        // 2) тайл проходимый,
        // 3) на клетке нет непроходимого объекта или другого существа.
        public bool CanMove(int x, int y)
        {
            var (width, height) = WorldMap.GetMapSize();

            if (x < 0 || x >= width || y < 0 || y >= height - 3)
                return false;

            var tile = WorldMap.GetTile(x, y);
            if (!tile.IsWalkable)
                return false;

            var staticEntity = StaticEntities.FirstOrDefault(e => e.X == x && e.Y == y);
            if (staticEntity != null && !staticEntity.IsPassable())
                return false;

            var creature = Creatures.FirstOrDefault(c => c.X == x && c.Y == y);
            if (creature != null)
                return false;

            return true;
        }

        public char GetTileSymbol(int x, int y)
        {
            return WorldMap.GetTile(x, y).Symbol;
        }
        public ConsoleColor GetTileColor(int x, int y)
        {
            return WorldMap.GetTile(x, y).Color;
        }
        public ConsoleColor GetTileBackgroundColor(int x, int y)
        {
            return WorldMap.GetTile(x, y).BackgroundColor;
        }
        public void AddCreature(Creature creature)
        {
            Creatures.Add(creature);
        }
        public void RemoveCreature(Creature creature)
        {
            Creatures.Remove(creature);
        }
        public void AddStaticEntity(StaticEntity entity)
        {
            StaticEntities.Add(entity);
        }
        public void RemoveStaticEntity(StaticEntity entity)
        {
            StaticEntities.Remove(entity);
        }
    }
}
