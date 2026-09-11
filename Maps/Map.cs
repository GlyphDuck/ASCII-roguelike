using ASCII_roguelike.Tiles;

namespace ASCII_roguelike
{
    internal class Map
    {
        public Tile[,] Tiles { get; private set; } = new Tile[0, 0];

        private Tile[,] CreateMap(int height, int width)
        {
            Tile[,] generatedMap = new Tile[height, width];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                    {
                        generatedMap[y, x] = TileCatalog.Water;
                    }
                    else
                    {
                        generatedMap[y, x] = TileCatalog.Field;
                    }
                }
            }

            return generatedMap;
        }

        public void Generate(int height, int width)
        {
            Tiles = CreateMap(height, width);
        }

        public (int, int) GetMapSize()
        {
            return (Tiles.GetLength(1), Tiles.GetLength(0));
        }     

        public Tile GetTile(int x, int y)
        {
            if (x < 0 || x >= Tiles.GetLength(1) || y < 0 || y >= Tiles.GetLength(0))
                throw new ArgumentOutOfRangeException("Coordinates are out of map bounds.");
            return Tiles[y, x];
        }
    }
}
