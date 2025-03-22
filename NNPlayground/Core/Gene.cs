using System.Security.Cryptography;
using NNPlayground.Core.Neurons;
using NNPlayground.Core.Neurons.Input;
using NNPlayground.Core.Neurons.Internal;
using NNPlayground.Core.Neurons.Output;

namespace NNPlayground.Core;

public record Gene
{
    public Type SourceNeuronType { get; }
    public Type SinkNeuronType { get; }
    public double Weight { get; }

    public (byte R, byte G, byte B) Color { get; set; }

    private static Dictionary<Type, int> _sourceMasks = new()
    {
        [typeof(BDx)] = 0b_11000000_00000000_00000000,
        [typeof(Lx)]  = 0b_10100000_00000000_00000000,
        [typeof(BDy)] = 0b_10010000_00000000_00000000,
        [typeof(Ly)]  = 0b_10001000_00000000_00000000,
        [typeof(OSC)] = 0b_10000100_00000000_00000000,
        
        [typeof(N1)]  = 0b_00000000_11000000_00000000,
        [typeof(N2)]  = 0b_00000000_10100000_00000000,
        [typeof(N3)]  = 0b_00000000_10010000_00000000,
    };
    
    
    private static Dictionary<Type, int> _sinkMasks = new()
    {
        [typeof(N1)]  = 0b_00000000_10001000_00000000,
        [typeof(N2)]  = 0b_00000000_10000100_00000000,
        [typeof(N3)]  = 0b_00000000_10000010_00000000,
        
        [typeof(MVu)] = 0b_00000000_00000000_11000000,
        [typeof(MVl)] = 0b_00000000_00000000_10010000,
        [typeof(MVd)] = 0b_00000000_00000000_10000100,
        [typeof(MVr)] = 0b_00000000_00000000_10000001,
    };
    
    public Gene(INeuronContext context)
    {
        var sequence = RandomNumberGenerator.GetHexString(8, true);
        var value = Convert.ToUInt32(sequence, 16);
        var sourceId = (value & 0x7F000000) >> 24;
        var sinkId = (value & 0x7F0000) >> 16;
        var sourceType = (SourceType)((value & 0x80000000) >> 31);
        var sinkType = (SinkType)((value & 0x800000) >> 23);

        SourceNeuronType = sourceType switch
        {
            SourceType.Input => context.InputNeurons[sourceId % context.InputNeuronsCount],
            SourceType.Internal => context.InternalNeurons[sourceId % context.InternalNeuronsCount],
            _ => throw new ArgumentOutOfRangeException()
        };

        SinkNeuronType = sinkType switch
        {
            SinkType.Output => context.OutputNeurons[sinkId % context.OutputNeuronsCount],
            SinkType.Internal => context.InternalNeurons[sinkId % context.InternalNeuronsCount],
            _ => throw new ArgumentOutOfRangeException()
        };
        
        Weight = Math.Tanh(((double)(value & 0xFFFF) - short.MaxValue - 1) / 10000);

        int color = _sourceMasks[SourceNeuronType] | _sinkMasks[SinkNeuronType];
        
        Color = (
            (byte)((color & 0xFF0000) >> 16),
            (byte)((color & 0x00FF00) >> 8),
            (byte)((color & 0x0000FF) >> 0)
        );
    }
    
    public override string ToString() => $"{SourceNeuronType.Name} -> {SinkNeuronType.Name}";
}