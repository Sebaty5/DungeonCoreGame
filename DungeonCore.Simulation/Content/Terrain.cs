namespace DungeonCore.Simulation.Content;

public sealed record TerrainDefinition(
    string Id,
    double WalkingSpeedModifier,
    double SwimSpeedModifier,
    double FlightSpeedModifier,
    IAttribute[] Attributes
) : IContentDefinition;

public class Terrain(TerrainDefinition definition)
{
    public TerrainDefinition Definition { get; } = definition;
}