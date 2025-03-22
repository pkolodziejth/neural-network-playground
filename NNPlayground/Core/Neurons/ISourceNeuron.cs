using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons;

public interface ISourceNeuron : INeuron
{
    byte Id { get; }

    double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs);
}