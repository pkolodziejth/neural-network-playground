using NNPlayground.Core.Objects;
using UnityEngine;

namespace NNPlayground.Core.Environment;

public interface IWorld
{
    bool Move(IAgent agent, Vector2Int point);
}