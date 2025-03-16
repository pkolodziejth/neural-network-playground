using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Environment;

public record GridCell(RestrictionType Restrictions)
{
    private List<IGridObject> Objects { get; } = [];
    
    public void AddObject(IGridObject obj)
    {
        if (Objects.Any(x => x is IAgent)) throw new Exception("Tile already occupied.");
        Objects.Add(obj);
    }

    public void RemoveObject(IGridObject obj) => Objects.Remove(obj);
    public bool HasAgent => Objects.Any(x => x is IAgent);
    public bool HasCoffee => Objects.Any(x => x is Coffee);
    public bool HasSocks => Objects.Any(x => x is Socks);
    public IAgent GetAgent() => Objects.First(x => x is IAgent) as IAgent ?? throw new ArgumentNullException();
    public Coffee GetCoffee() => Objects.First(x => x is Coffee) as Coffee ?? throw new ArgumentNullException();
    public Socks GetSocks() => Objects.First(x => x is Socks) as Socks ?? throw new ArgumentNullException();
}