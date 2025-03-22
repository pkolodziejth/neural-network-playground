using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDy(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs)
    {
        ref double? result = ref outputs[1];

        if (!result.HasValue)
        {
            result = 1 - Math.Abs(1 - 2 * agent.Position.y / (context.WorldSize - 1));
        }
        
        return CalculateOutput(result.Value, weight);
    }
}