using DungeonCore.Simulation.Content;

namespace DungeonCore.Simulation.World;

public class DungeonMap
{
    private readonly Tile[,] _tiles;

    public int Width { get; }
    public int Height { get; }

    public DungeonMap(
        int width,
        int height,
        Func<TilePosition, Terrain> terrainAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Width = width;
        Height = height;

        _tiles = new Tile[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var position = new TilePosition(x, y);
                _tiles[x, y] = new Tile(position, terrainAt(position));
            }
        }
    }

    public bool IsInBounds(TilePosition position)
    {
        return position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;
    }

    public Tile this[TilePosition position]
    {
        get
        {
            if (!IsInBounds(position))
            {
                throw new ArgumentOutOfRangeException(nameof(position));
            }

            return _tiles[position.X, position.Y];
        }
    }
    
    public static DungeonMap TestMap()
    {
        string[] layout =
        [
            "#########",
            "#..#....#",
            "#..###..#",
            "#...#...#",
            "#.#####.#",
            "#.......#",
            "#########"
        ];

        return new DungeonMap(
            layout[0].Length,
            layout.Length,
            position => layout[position.Y][position.X] switch
            {
                '#' => new Terrain(ContentRegistry.Instance.Terrains.Get("Wall")),
                '.' => new Terrain(ContentRegistry.Instance.Terrains.Get("Floor")),
                _ => throw new InvalidOperationException(
                    "Unknown terrain symbol.")
            });
    }
}