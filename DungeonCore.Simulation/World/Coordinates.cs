namespace DungeonCore.Simulation.World;

public readonly record struct TilePosition(int X, int Y)
{
    public WorldPosition GetCenter()
        => new(X + 0.5, Y + 0.5);
}

public readonly record struct WorldPosition(double X, double Y)
{
    public TilePosition GetContainingTile()
        => new((int)Math.Floor(X), (int)Math.Floor(Y));
}