namespace NNPlayground.Neurons.Input;

public class Lx : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput((double)Agent.Position.X / (SimulationContext.WorldSize - 1), weight);
}