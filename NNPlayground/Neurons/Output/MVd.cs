using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVd(IAgent agent, SimulationContext context) : OutputNeuronBase
{
    public override void Act(IWorld world)
    {
        if (!IsActive || world.Grid[agent.Position.X, agent.Position.Y] != (IAgent?)agent || agent.Position.Y == 0 || world.Grid[agent.Position.X, agent.Position.Y - 1] != null)
        {
            return;
        }

        world.Grid[agent.Position.X, agent.Position.Y] = null;
        world.Grid[agent.Position.X, agent.Position.Y - 1] = agent;
        agent.Position = agent.Position with { Y = agent.Position.Y - 1 };
    }
}