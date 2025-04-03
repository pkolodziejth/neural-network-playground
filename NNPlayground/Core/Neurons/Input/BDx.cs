using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDx(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput(1 - Math.Abs(1 - 2 * (double )agent.Position.x / (context.WorldSize - 1)), weight);
}