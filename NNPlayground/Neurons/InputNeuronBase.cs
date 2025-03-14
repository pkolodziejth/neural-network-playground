using static System.Math;

namespace NNPlayground.Neurons
{
    public abstract class InputNeuronBase : NeuronBase, IInputNeuron
    {
        public abstract double CalculateOutput(Type sinkNeuronType, double weight);
        protected double CalculateOutput(double input, double weight) => Tanh(input * weight);
    }
}