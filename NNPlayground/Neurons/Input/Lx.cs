using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class Lx(SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => 
        CalculateOutput((double)agent.Position.X / (context.WorldSize - 1), weight);
}