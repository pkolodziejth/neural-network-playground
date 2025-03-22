using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Ly(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs)
    {
        ref double? result = ref outputs[3];

        if (!result.HasValue)
        {
            result = (double)agent.Position.y / (context.WorldSize - 1);
        }
        
        return CalculateOutput(result.Value, weight);
    }
}   