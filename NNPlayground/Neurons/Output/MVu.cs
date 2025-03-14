using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVu : OutputNeuronBase
{
    public override void Act(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { Y = agent.Position.Y - 1 });
}