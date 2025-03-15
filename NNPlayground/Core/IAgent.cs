using SixLabors.ImageSharp;

namespace NNPlayground.Core;

public interface IAgent : IGridObject
{
    Point Position { get; set; }
    bool HasCoffee { get; set; }
    bool HasSocks { get; set; }
}