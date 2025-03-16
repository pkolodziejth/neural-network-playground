using NNPlayground.Core.Objects;
using static System.Math;

namespace NNPlayground.Core.Neurons;

public abstract class InputNeuronBase : IInputNeuron
{
    public abstract double CalculateOutput(IAgent agent, double weight);
    protected double CalculateOutput(double input, double weight) => Tanh(input * weight);
}