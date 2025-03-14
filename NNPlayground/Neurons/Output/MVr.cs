using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVr(SimulationContext context) : OutputNeuronBase
{
    public override void Act(IWorld world, IAgent agent)
    {
        if (!IsActive(agent) || world.Grid[agent.Position.X, agent.Position.Y] != agent || agent.Position.X >= context.WorldSize - 1 || world.Grid[agent.Position.X + 1, agent.Position.Y] != null)
        {
            return;
        }

        world.Grid[agent.Position.X, agent.Position.Y] = null;
        world.Grid[agent.Position.X + 1, agent.Position.Y] = agent;
        agent.Position = agent.Position with { X = agent.Position.X + 1 };
    }
}