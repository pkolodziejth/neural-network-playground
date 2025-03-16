using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Output;

public class MVl : OutputNeuronBase
{
    protected override void Fire(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { x = agent.Position.x - 1 });
}