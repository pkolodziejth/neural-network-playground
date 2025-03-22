using NNPlayground.Core.Objects;
using static NNPlayground.Utils.MathHelper;

namespace NNPlayground.Core.Neurons;

public abstract class InternalNeuronBase(byte id) : IInternalNeuron
{
    public byte Id { get; } = id;

    public double LatchedOutput { get; set; }

    public List<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
    
    private bool CycleGuard { get; set; }

    public double CalculateOutput(IAgent agent, double weight, ref Span<double?> outputs)
    {
        if (CycleGuard) return LatchedOutput;

        ref var cached = ref outputs[Id];
        
        if (cached is not null) return LatchedOutput;

        CycleGuard = true;

        foreach (var connection in SourceConnections)
        {
            LatchedOutput += connection.Source.CalculateOutput(agent, connection.Weight, ref outputs);
        }
        
        LatchedOutput = Tanh(LatchedOutput * weight);

        CycleGuard = false;
        
        cached = LatchedOutput;
        
        return LatchedOutput;
    }
}