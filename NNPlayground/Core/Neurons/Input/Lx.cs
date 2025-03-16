using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Lx(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput((double)agent.Position.x / (context.WorldSize - 1), weight);
}