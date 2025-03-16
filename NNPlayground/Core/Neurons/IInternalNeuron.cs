namespace NNPlayground.Core.Neurons;

public interface IInternalNeuron : ISinkNeuron, ISourceNeuron
{
    double LatchedOutput { get; set; }
}