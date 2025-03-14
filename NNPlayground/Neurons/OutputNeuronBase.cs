namespace NNPlayground.Neurons;

using static Math;

public abstract class OutputNeuronBase : NeuronBase, IOutputNeuron
{
    public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
    public abstract void Act(IWorld world);
    protected bool IsActive => CalculateOutput() > 0;
    private double CalculateOutput() => Tanh(SourceConnections.Sum(c => c.Source.CalculateOutput(this.GetType(), c.Weight)));
}