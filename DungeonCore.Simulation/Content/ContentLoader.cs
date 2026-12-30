namespace DungeonCore.Simulation.Content;

public static class ContentLoader
{
    static ContentRegistry _registry = ContentRegistry.Instance;
    public static void Load(ContentRegistry registry)
    {
        
        
        LoadTerrains(registry.Terrains);
        LoadCreatures(registry.Creatures);
    }

    private static void LoadTerrains(Registry<TerrainDefinition> terrains)
    {
        terrains.Register(new TerrainDefinition("Floor", 1, 0, 1, []));
        terrains.Register(new TerrainDefinition("Wall", 0, 0, 0, []));
        terrains.Register(new TerrainDefinition("Water", 0, 1, 1, []));
        terrains.Register(new TerrainDefinition("Mud", 0.5, 0, 1, []));
        terrains.Register(new TerrainDefinition("Pit", 0, 0, 1, []));
        terrains.Register(new TerrainDefinition("Lava", 0, 0.4, 1, []));
    }

    private static void LoadCreatures(Registry<CreatureDefinition> creatures)
    {
        creatures.Register(new CreatureDefinition("Gabagoon", PreferredRadius: 0.6, ActualRadius: 0.4, MinimumRadius: 0.2,
            Attributes: []
        ));
    }
}