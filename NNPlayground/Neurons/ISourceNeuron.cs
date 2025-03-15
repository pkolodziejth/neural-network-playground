using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface ISourceNeuron : INeuron
{
    double CalculateOutput(IAgent agent, double weight);
}