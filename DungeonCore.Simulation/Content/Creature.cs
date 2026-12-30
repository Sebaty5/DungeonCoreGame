namespace DungeonCore.Simulation.Content;

public sealed record CreatureDefinition(
    string Id,
    double PreferredRadius,
    double ActualRadius,
    double MinimumRadius,
    IAttribute[] Attributes
) : IContentDefinition;

public class Creature
{
    
}