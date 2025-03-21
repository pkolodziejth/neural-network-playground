using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons;

using static Math;

public abstract class OutputNeuronBase : IOutputNeuron
{
    public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];

    protected abstract void Fire(IWorld world, IAgent agent);
    
    public void Activate(IWorld world, IAgent agent)
    {
        if (IsActive(agent))
        {
            Fire(world, agent);
        }
    }
    
    private double CalculateOutput(IAgent agent)
    {
        double sum = 0;

        foreach (var connection in SourceConnections)
        {
            sum += connection.Source.CalculateOutput(agent, connection.Weight);
        }
        
        return Tanh(sum);
    }

    private bool IsActive(IAgent agent) => CalculateOutput(agent) > 0;
}