using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons;

public interface IOutputNeuron : ISinkNeuron
{
    void Activate(IWorld world, IAgent agent, ref Span<double?> outputs);
}