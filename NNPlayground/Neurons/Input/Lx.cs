using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class Lx(IAgent agent, SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput((double)agent.Position.X / (context.WorldSize - 1), weight);
}