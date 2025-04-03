using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDy(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput(1 - Math.Abs(1 - 2 * (double)agent.Position.y / (context.WorldSize - 1)), weight);
}