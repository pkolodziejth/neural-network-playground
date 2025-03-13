using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface INeuronFactory
{
    ISourceNeuron GetSourceNeuron(Type type, IAgent agent);
    ISinkNeuron GetSinkNeuron(Type type, IAgent agent);
}