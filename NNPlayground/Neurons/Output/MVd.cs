using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

// TODO: need to check if is active
public class MVd : OutputNeuronBase
{
    protected override void ActEx(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { Y = agent.Position.Y + 1 });
}