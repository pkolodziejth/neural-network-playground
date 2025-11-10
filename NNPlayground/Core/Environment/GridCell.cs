using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Environment;

public record GridCell(TerrainType Terrains)
{
    private List<IGridObject> Objects { get; } = [];
    
    public void AddObject(IGridObject obj)
    {
        if (Objects.Any(x => x is IAgent)) throw new Exception("Tile already occupied.");
        Objects.Add(obj);
    }

    public void RemoveObject(IGridObject obj) => Objects.Remove(obj);
    public bool HasAgent => Objects.Any(x => x is IAgent);
}