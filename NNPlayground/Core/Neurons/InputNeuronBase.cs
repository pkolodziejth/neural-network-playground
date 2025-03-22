using NNPlayground.Core.Objects;
using static NNPlayground.Utils.MathHelper;

namespace NNPlayground.Core.Neurons;

public abstract class InputNeuronBase : IInputNeuron
{
    public abstract double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs);
    
    protected double CalculateOutput(double input, double weight) => Tanh(input * weight);
}