using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class Ly(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput((double)agent.Position.Y / (context.WorldSize - 1), weight);
}   