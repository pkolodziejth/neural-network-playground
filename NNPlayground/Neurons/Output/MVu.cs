using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVd(SimulationContext context) : OutputNeuronBase
{
    public override void Act(IWorld world, IAgent agent)
    {
        if (!IsActive(agent) || world.Grid[agent.Position.X, agent.Position.Y] != agent || agent.Position.Y >= context.WorldSize - 1 || world.Grid[agent.Position.X, agent.Position.Y + 1] != null)
        {
            return;
        }

        world.Grid[agent.Position.X, agent.Position.Y] = null;
        world.Grid[agent.Position.X, agent.Position.Y + 1] = agent;
        agent.Position = agent.Position with { Y = agent.Position.Y + 1 };
    }
}