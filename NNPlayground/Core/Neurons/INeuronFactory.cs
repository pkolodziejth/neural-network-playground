using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons;

public interface INeuronFactory
{
    ISourceNeuron GetSourceNeuron(Type type, IAgent agent);
    ISinkNeuron GetSinkNeuron(Type type, IAgent agent);
}