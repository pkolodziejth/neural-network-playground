using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class BDx(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput(1 - Math.Abs(1 - 2 * agent.Position.X / (context.WorldSize - 1)), weight);
}