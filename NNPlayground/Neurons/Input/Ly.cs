namespace NNPlayground.Neurons.Input;

public class Ly : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput((double)Agent.Position.Y / (SimulationContext.WorldSize - 1), weight);
}   