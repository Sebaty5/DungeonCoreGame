using DungeonCore.Simulation.Content;

namespace DungeonCore.Simulation.World;

public class Tile(TilePosition position, Terrain terrain)
{
    public TilePosition Position{ get; } = position;
    public Terrain Terrain { get; } = terrain;
}