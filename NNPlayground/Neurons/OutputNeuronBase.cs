using NNPlayground.Core;

namespace NNPlayground.Neurons;

using static Math;

public abstract class OutputNeuronBase : IOutputNeuron
{
    public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];

    protected abstract void ActEx(IWorld world, IAgent agent);
    
    public void Act(IWorld world, IAgent agent)
    {
        if (IsActive(agent))
        {
            ActEx(world, agent);
        }
    }
    
    private double CalculateOutput(IAgent agent) => Tanh(SourceConnections.Sum(c => c.Source.CalculateOutput(agent, c.Weight)));
    
    private bool IsActive(IAgent agent) => CalculateOutput(agent) > 0;
}