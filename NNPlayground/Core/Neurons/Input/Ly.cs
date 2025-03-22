using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Ly(SimulationContext context) : InputNeuronBase(0b00000100)
{
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return (double)agent.Position.y / (context.WorldSize - 1);
    }
}