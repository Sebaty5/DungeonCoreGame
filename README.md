# DungeonCoreGame

A game about being a dungeon core.

## Design decisions

Dungeon Core is a dungeon management game in which the player shapes the environment to influence autonomous creatures.

### Simulation and modularity

The fixed-tick simulation owns world state and gameplay rules. It runs independently of Godot so that xUnit tests can exercise the same rules as the game. Godot handles input, presentation and rendering.

Features should be composable so that mods can reuse existing behavior. Use the Strategy pattern where a feature needs interchangeable algorithms.

### Terrain and coordinates

Each tile has one `TilePosition`, one terrain and one natural biome. It can belong to at most one room and any number of zones, including none. Room and zone membership can overlap on the same tile.

Each tile can hold individual state.

Terrain definitions specify three independent movement permissions. `Walkable` allows walking on the surface, `Swimmable` allows swimming through it, and `Flyable` allows flying over it. These permissions let the map distinguish solid walls, open pits and liquid pools such as water, lava and acid.

| Coordinate type | Purpose | Example |
| --- | --- | --- |
| `TilePosition` | Integer grid coordinates for terrain and area membership | `(3, 5)` |
| `WorldPosition` | Continuous coordinates for creature movement | `(3.27, 5.84)` |

One world unit equals one tile edge. Tile `(3, 5)` has its center at `(3.5, 5.5)`. Rounding each world coordinate down gives the tile containing that point.

### Map generation

A seed should reproduce the same starting map for a given generator version, settings and content set. Designers should be able to export the generated layout, edit it and load it directly as a story map. The exported layout preserves the chosen terrain even as the generator evolves.

The first generator treats the entire map as one default biome. It carves caves of varying sizes and can leave areas disconnected. Caves may contain pillars, ravines and liquid features.

Later, a biome layer will influence local terrain selection and feature placement. Planned features include ore clusters, lakes and streams of water or other liquids.

### Biomes, rooms and spawning

A biome groups tiles. A room is a specialized biome that can overlap a natural biome. Room bonuses can depend on the number of tiles in the room, and some rooms require a particular natural biome for construction.

The active type of each tile determines which creatures can spawn there. Building a room replaces the biome type with the room type while preserving the natural biome and the underlying terrain of each tile. Demolition restores each tile's original type.

| Example             | Natural biome | Active Type | Spawning that requires fungal floor |
|---------------------|---------------|--------------|-------------------------------------|
| Before construction | Fungal        | Fungal       | Allowed                             |
| Barracks in place   | Fungal        | Barracks     | Blocked                             |
| Sporehive in place  | Fungal   | FungalHive   | Modified                            |
| After demolition    | Fungal        | Fungal       | Allowed                             |

### Creature movement

Creatures move continuously across the grid. Several creatures can share a tile, and a single creature can span multiple tiles. A route must provide enough space for the creature's body along the entire path.

Each creature has three space requirements.

- **Preferred space** is the separation the creature tries to maintain around itself.
- **Physical space** is the clearance the creature needs to move at full speed.
- **Minimum space** is the compression limit at which movement speed reaches zero.

Between the physical and minimum thresholds, speed decreases linearly as clearance shrinks. Halfway between them, the creature moves at half speed. Pathfinding accounts for this slowdown so a longer, wider route can be faster than a narrow shortcut.

<details>

<summary>Commit convention:</summary>

| Prefix      | Purpose             |
|-------------|---------------------|
| `feat:`     | New functionality   |
| `fix:`      | Bug fix             |
| `refactor:` | Code restructuring  | 
| `test:`     | Automated tests     |     
| `docs:`     | Documentation       |     
| `build:`    | Build configuration | 
| `chore:`    | General maintenance | 
</details>

