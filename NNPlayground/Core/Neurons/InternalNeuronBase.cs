using NNPlayground.Core.Objects;
using static System.Math;

namespace NNPlayground.Core.Neurons;

public abstract class InternalNeuronBase : IInternalNeuron
{
    public abstract double LatchedOutput { get; set; }
    public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
    private bool CycleGuard { get; set; }
        
    public double CalculateOutput(IAgent agent, double weight)
    {
        if (CycleGuard) return LatchedOutput;
            
        CycleGuard = true;

        if (SourceConnections.Count != 0)
        {
            LatchedOutput = SourceConnections.Sum(c => c.Source.CalculateOutput(agent, c.Weight));
        }
        
        LatchedOutput = Tanh(LatchedOutput * weight);

        CycleGuard = false;
            
        return LatchedOutput;
    }
}