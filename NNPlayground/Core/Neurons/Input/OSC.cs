using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

/// <summary>
/// Outputs oscillating probability
/// </summary>
public class OSC(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        Math.Cos(2 * Math.PI * context.CurrentCycle / context.Cycles);
}