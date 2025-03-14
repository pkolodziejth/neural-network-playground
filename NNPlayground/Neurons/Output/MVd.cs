using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

// TODO: need to check if is active
public class MVd : OutputNeuronBase
{
    public override void Act(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { Y = agent.Position.Y + 1 });
}