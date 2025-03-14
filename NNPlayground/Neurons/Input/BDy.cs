namespace NNPlayground.Neurons.Input;

public class BDy : InputNeuronBase
{
    public override double CalculateOutput(Type sinkNeuronType, double weight) => 
        CalculateOutput(1 - Math.Abs(1 - 2 * Agent.Position.Y / (SimulationContext.WorldSize - 1)), weight);
}