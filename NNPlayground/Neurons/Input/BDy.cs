using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class BDy(IAgent agent, SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput(1 - Math.Abs(1 - 2 * agent.Position.Y / (context.WorldSize - 1)), weight);
}