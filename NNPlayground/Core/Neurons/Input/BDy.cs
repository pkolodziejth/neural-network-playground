using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDy(SimulationContext context) : InputNeuronBase(0b00000010)
{
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return 1 - Math.Abs(1 - 2d * agent.Position.y / (context.WorldSize - 1));
    }
}