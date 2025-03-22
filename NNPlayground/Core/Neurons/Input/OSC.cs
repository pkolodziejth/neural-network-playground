using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

/// <summary>
/// Outputs oscillating probability
/// </summary>
public class OSC(SimulationContext context) : InputNeuronBase(0b00000101)
{
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return Math.Cos(2 * Math.PI * context.CurrentCycle / context.Cycles);
    }
}