using DungeonCore.Simulation.Content;
using DungeonCore.Simulation.World;
namespace DungeonCore.Simulation;

public sealed class Simulation
{
    
    public DungeonMap Map { get; } = DungeonMap.TestMap();
    public long Tick { get; private set; }

    public void Advance()
    {
        Tick++;
    }
}