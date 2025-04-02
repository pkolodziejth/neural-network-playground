using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDx(SimulationContext context) : InputNeuronBase(0b00000001)
{
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return 1 - Math.Abs(1 - 2d * agent.Position.x / (context.WorldSize - 1));
    }
}