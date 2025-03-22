using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

/// <summary>
/// Outputs oscillating probability
/// </summary>
public class OSC(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs)
    {
        ref double? result = ref outputs[4];

        if (!result.HasValue)
        {
            result = Math.Cos(2 * Math.PI * context.CurrentCycle / context.Cycles);
        }
        
        return CalculateOutput(result.Value, weight);
    }
}