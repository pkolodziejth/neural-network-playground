using UnityEngine;

namespace NNPlayground.Core.Objects;

public interface IAgent : IGridObject
{
    Vector2Int Position { get; set; }
    Vector2Int Direction { get; set; }
    bool HasCoffee { get; set; }
    bool HasSocks { get; set; }
}