using NNPlayground.Core;

namespace NNPlayground.Neurons.Input;

public class Ly(IAgent agent, SimulationContext context) : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput((double)agent.Position.Y / (context.WorldSize - 1), weight);
}   