namespace NNPlayground.Neurons.Output;

public class MVr : OutputNeuronBase
{
    public override void Act(IWorld world)
    {
        if (!IsActive || world.Grid[Agent.Position.X, Agent.Position.Y] != Agent || Agent.Position.X >= SimulationContext.WorldSize - 1 || world.Grid[Agent.Position.X + 1, Agent.Position.Y] != null)
        {
            return;
        }

        world.Grid[Agent.Position.X, Agent.Position.Y] = null;
        world.Grid[Agent.Position.X + 1, Agent.Position.Y] = Agent;
        Agent.Position = Agent.Position with { X = Agent.Position.X + 1 };
    }
}