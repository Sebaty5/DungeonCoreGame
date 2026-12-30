namespace DungeonCore.Simulation.Content;

public interface IContentDefinition
{
    string Id { get; }
}

public sealed class Registry<T> where T : class, IContentDefinition
{
    private readonly Dictionary<string, T> _definitions = new(StringComparer.Ordinal);

    public IReadOnlyCollection<T> All => _definitions.Values;

    public void Register(T definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Id);

        _definitions.Add(definition.Id, definition);
    }

    public T Get(string id)
    {
        return _definitions[id];
    }

    public bool TryGet(string id, out T? definition)
    {
        return _definitions.TryGetValue(id, out definition);
    }
}

public sealed class ContentRegistry
{
    public static ContentRegistry Instance { get; } = new();

    public Registry<TerrainDefinition> Terrains { get; } = new();
    public Registry<CreatureDefinition> Creatures { get; } = new();

    private ContentRegistry()
    {
        ContentLoader.Load(this);
    }
}