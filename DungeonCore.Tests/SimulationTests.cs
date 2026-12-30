using DungeonCore.Simulation.Content;
using DungeonCore.Simulation.World;

namespace DungeonCore.Tests;

public class SimulationTests
{
    static SimulationTests()
    {
        //static setup for entire test
    }
    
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
    
    [Fact]
    public void StartingMap_HasExpectedTerrain()
    {
        var map = DungeonMap.TestMap();

        Assert.Equal(9, map.Width);
        Assert.Equal(7, map.Height);

        Assert.Same(ContentRegistry.Instance.Terrains.Get("Wall"), map[new TilePosition(0, 0)].Terrain.Definition);
        Assert.Same(ContentRegistry.Instance.Terrains.Get("Floor"), map[new TilePosition(1, 1)].Terrain.Definition);
    }
}
