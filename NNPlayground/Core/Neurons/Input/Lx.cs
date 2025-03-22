using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Lx(SimulationContext context) : InputNeuronBase(0b00000011)
{
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return (double)agent.Position.x / (context.WorldSize - 1);
    }
}