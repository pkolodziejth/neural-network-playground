using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVu : OutputNeuronBase
{
    protected override void Fire(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { Y = agent.Position.Y - 1 });
}