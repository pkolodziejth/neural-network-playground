using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface IOutputNeuron : ISinkNeuron
{
    void Activate(IWorld world, IAgent agent);
}