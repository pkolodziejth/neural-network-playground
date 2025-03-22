using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;
using NNPlayground.Utils;

namespace NNPlayground.Core.Neurons;

using static MathHelper;

public abstract class OutputNeuronBase : IOutputNeuron
{
    public List<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];

    protected abstract void Fire(IWorld world, IAgent agent);
    
    public void Activate(IWorld world, IAgent agent, ref Span<double?> outputs)
    {
        if (IsActive(agent, ref outputs))
        {
            Fire(world, agent);
        }
    }
    
    private double CalculateOutput(IAgent agent, ref Span<double?> outputs)
    {
        double sum = 0;

        foreach (var connection in SourceConnections)
        {
            sum += connection.Source.CalculateOutput(agent, connection.Weight, ref outputs);
        }
        
        return Tanh(sum);
    }

    private bool IsActive(IAgent agent, ref Span<double?> outputs) => CalculateOutput(agent, ref outputs) > 0;
}