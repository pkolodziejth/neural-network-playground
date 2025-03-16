namespace NNPlayground.Core.Neurons;

public interface ISinkNeuron : INeuron
{
    ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; }
}