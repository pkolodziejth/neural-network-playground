using NNPlayground.Core;

namespace NNPlayground.Neurons.Output;

public class MVl : OutputNeuronBase
{
    protected override void ActEx(IWorld world, IAgent agent) => 
        world.Move(agent, agent.Position with { X = agent.Position.X - 1 });
}