using ASCII_roguelike.Entites.StaticEntities;

namespace ASCII_roguelike.Entites
{
    internal static class StaticEntitiesGenerator
    {
        public static List<StaticEntity> GenerateTrees(int width, int height, int numberOfTrees, int playerX, int playerY)
        {
            List<StaticEntity> staticEntities = new List<StaticEntity>();
            for (int i = 0; i < numberOfTrees; i++)
            {
                int x = Random.Shared.Next(1, width-1);
                int y = Random.Shared.Next(1, height-3);
                if (staticEntities.Exists(e => e.X == x && e.Y == y) || (x == playerX && y == playerY))
                {
                    i--;
                    continue;
                }
                staticEntities.Add(new Tree(x, y));
            }
            return staticEntities;
        }
    }
}
