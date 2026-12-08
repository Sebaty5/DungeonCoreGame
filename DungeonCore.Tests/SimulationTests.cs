namespace DungeonCore.Tests;

public class SimulationTests
{
    [Fact]
    public void Advance_IncrementsTickByOnePerCall()
    {
        var simulation = new DungeonCore.Simulation.Simulation();
        Assert.Equal(0L, simulation.Tick);

        simulation.Advance();
        Assert.Equal(1L, simulation.Tick);

        simulation.Advance();
        Assert.Equal(2L, simulation.Tick);
    }
}
