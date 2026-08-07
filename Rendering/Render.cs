using ASCII_roguelike.Entites;
using ASCII_roguelike.Entites.Creatures;
using ASCII_roguelike.Entites.StaticEntities;

namespace ASCII_roguelike.Rendering
{
    internal class Render
    {
        public Render () { }
        Camera RenderCamera { get; set; } = new Camera();
        private ConsoleColor PrevColor;
        public void DrawEntity(Entity entity)
        {
            PrevColor = Console.ForegroundColor;
            Console.SetCursorPosition(entity.X, entity.Y);
            Console.ForegroundColor = entity.Color;
            Console.Write(entity.Symbol);
            Console.ForegroundColor = PrevColor;
        }

        public void DrawFirst(Map map, List<Creature> creatures, List<StaticEntity> staticEntities)
        {
            int rows = map.Tiles.GetLength(0);
            int columns = map.Tiles.GetLength(1);
            char[] rowBuf = new char[columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.ForegroundColor = map.Tiles[i, j].Color;
                    Console.SetCursorPosition(j, i);
                    Console.Write(map.Tiles[i, j].Symbol);
                }
                if (i < rows - 1)
                    Console.WriteLine();
            }
            Console.Write(rowBuf);
            foreach (var creature in creatures)
                DrawEntity(creature);
            foreach (var staticEntity in staticEntities)
                DrawEntity(staticEntity);
        }

        public void DrawUpdate(Map map, Creature creature, int prevX, int prevY)
        {
            Console.SetCursorPosition(prevX, prevY);
            Console.ForegroundColor = map.GetTile(prevX, prevY).Color;
            Console.Write(map.GetTile(prevX, prevY).Symbol);
            Console.SetCursorPosition(creature.X, creature.Y);
            Console.ForegroundColor = creature.Color;
            DrawEntity(creature);
        }
    }
}
