using ASCII_roguelike.Entites.Creatures;
using ASCII_roguelike.Entites.StaticEntities;
using ASCII_roguelike.Entites;

namespace ASCII_roguelike.Core
{
    internal class World
    {
        public List<Creature> Creatures { get; private set; } = new List<Creature>();
        public List<StaticEntity> StaticEntities { get; private set; } = new List<StaticEntity>();
        private readonly InputHandler _inputHandler;
        public int Difficulty { get; private set; }
        public string Name { get; private set; }
        public Map WorldMap { get; private set; } = new Map();

        public World(string name, int difficulty, int height, int width)
        {
            Creatures.Add(new Player(width / 2, height / 2));
            StaticEntities.AddRange(StaticEntitiesGenerator.GenerateTrees(width, height, Random.Shared.Next(Math.Min(width, height), width * height / 10), width / 2, height / 2));
            _inputHandler = new InputHandler();
            Name = name;
            Difficulty = difficulty;
            WorldMap.Generate(height, width);
        }

        public bool Update(ConsoleKey key)
        {
            var action = _inputHandler.GetAction(key);
            switch (action)
            {
                case InputHandler.InputAction.MoveUp:
                    TryMoveCreature(Creatures[0], 0, -1);
                    return true;
                case InputHandler.InputAction.MoveDown:
                    TryMoveCreature(Creatures[0], 0, 1);
                    return true;
                case InputHandler.InputAction.MoveLeft:
                    TryMoveCreature(Creatures[0], -1, 0);
                    return true;
                case InputHandler.InputAction.MoveRight:
                    TryMoveCreature(Creatures[0], 1, 0);
                    return true;
                case InputHandler.InputAction.Escape:
                    return false;
                default: return false;
            }
        }

        public void TryMoveCreature(Creature creature, int dx, int dy)
        {
            int newX = creature.X + dx * creature.Speed;
            int newY = creature.Y + dy * creature.Speed;
            if (CanMove(newX, newY))
            {
                creature.Move(dx, dy);
            }
        } 

        public bool CanMove(int x, int y)
        {
            var (width, height) = WorldMap.GetMapSize();
            if (x < 0 || x >= width || y < 0 || y >= height)
                return false;
            var tile = WorldMap.GetTile(x, y);
            var staticEntity = StaticEntities.FirstOrDefault(e => e.X == x && e.Y == y);
            if (staticEntity != null && !staticEntity.IsPassable())
                return false;
            return tile.IsWalkable;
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
