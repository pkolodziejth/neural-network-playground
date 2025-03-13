namespace NNPlayground.Neurons;

public interface IInternalNeuron : ISinkNeuron, ISourceNeuron
{
    double LatchedOutput { get; set; }
}