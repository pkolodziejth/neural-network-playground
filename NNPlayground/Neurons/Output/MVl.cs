using System.Drawing;
using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVl(IAgent agent, SimulationContext context) : OutputNeuronBase
{
    public override void Act(IWorld world)
    {
        if (!IsActive || world.Grid[agent.Position.X, agent.Position.Y] != (IAgent?)agent || agent.Position.X == 0 || world.Grid[agent.Position.X - 1, agent.Position.Y] != null)
        {
            return;
        }

        world.Grid[agent.Position.X, agent.Position.Y] = null;
        world.Grid[agent.Position.X - 1, agent.Position.Y] = agent;
        agent.Position = agent.Position with { X = agent.Position.X - 1 };
    }
}