using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface ISourceNeuron : INeuron
{
    double CalculateOutput(Type sinkNeuronType, double weight);
}