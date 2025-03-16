using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Ly(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput((double)agent.Position.y / (context.WorldSize - 1), weight);
}   