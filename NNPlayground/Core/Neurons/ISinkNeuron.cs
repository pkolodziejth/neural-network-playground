namespace NNPlayground.Core.Neurons;

public interface ISinkNeuron : INeuron
{
    List<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; }
}