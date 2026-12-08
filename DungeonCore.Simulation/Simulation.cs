namespace DungeonCore.Simulation;

public sealed class Simulation
{
    public long Tick { get; private set; }

    public void Advance()
    {
        Tick++;
    }
}