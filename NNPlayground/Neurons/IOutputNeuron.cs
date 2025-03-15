using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface IOutputNeuron : ISinkNeuron
{
    void Act(IWorld world, IAgent agent);
}