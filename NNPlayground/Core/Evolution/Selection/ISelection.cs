using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Evolution.Selection;

public interface ISelection
{
    bool Select(World world, Agent agent);
}