using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;
using SixLabors.ImageSharp;

namespace NNPlayground.Core.Evolution.Selection;

public class DefaultSelection : ISelection
{
    public bool Select(World world, Agent agent)
    {
        foreach (var terrain in world.Terrain)
        {
            if (terrain.Boundary.Contains(new Point(agent.Position.x, agent.Position.y)))
            {
                return true;
            }
        }

        return false;
    }
}