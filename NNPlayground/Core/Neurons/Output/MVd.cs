using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Output;

public class MVd : OutputNeuronBase
{
    protected override void Fire(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { y = agent.Position.y + 1 });
}