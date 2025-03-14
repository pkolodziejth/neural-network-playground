using NNPlayground.Core;

namespace NNPlayground.Neurons;

using static Math;

public abstract class OutputNeuronBase : IOutputNeuron
{
    public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
    public abstract void Act(IWorld world, IAgent agent);
    protected bool IsActive(IAgent agent) => CalculateOutput(agent) > 0;
    private double CalculateOutput(IAgent agent) => Tanh(SourceConnections.Sum(c => c.Source.CalculateOutput(agent, c.Weight)));
}