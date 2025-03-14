using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVu : OutputNeuronBase
{
    public override void Act(IWorld world)
    {
        if (!IsActive || world.Grid[Agent.Position.X, Agent.Position.Y] != (IAgent?)Agent || Agent.Position.Y >= SimulationContext.WorldSize - 1 || world.Grid[Agent.Position.X, Agent.Position.Y + 1] != null)
        {
            return;
        }

        world.Grid[Agent.Position.X, Agent.Position.Y] = null;
        world.Grid[Agent.Position.X, Agent.Position.Y + 1] = Agent;
        Agent.Position = Agent.Position with { Y = Agent.Position.Y + 1 };
    }
}