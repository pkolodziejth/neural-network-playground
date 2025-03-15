using System.Security.Cryptography;
using NNPlayground.Neurons;
using SixLabors.ImageSharp;

namespace NNPlayground.Core;

public record Gene
{
    public Type SourceNeuronType { get; }
    public Type SinkNeuronType { get; }
    public double Weight { get; }

    public (double R, double G, double B) Color { get; set; }
    
    public Gene(INeuronContext context)
    {
        var sequence = RandomNumberGenerator.GetHexString(8, true);
        var value = Convert.ToUInt32(sequence, 16);
        var sourceId = (value & 0x7F000000) >> 24;
        var sinkId = (value & 0x7F0000) >> 16;
        var sourceType = (SourceType)((value & 0x80000000) >> 31);
        var sinkType = (SinkType)((value & 0x800000) >> 23);
        
        Weight = Math.Tanh(((double)(value & 0xFFFF) - short.MaxValue - 1) / 10000);
        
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

        (double r, double g, double b) sourceColor = sourceType switch
        {
            SourceType.Input => (context.RedCoefficients[SourceNeuronType], 0, 0),
            SourceType.Internal => (0, context.GreenCoefficients[SourceNeuronType], 0)
        };
        
        (double r, double g, double b) sinkColor = sinkType switch
        {
            SinkType.Internal => (0, context.GreenCoefficients[SinkNeuronType], 0),
            SinkType.Output => (0, 0, context.BlueCoefficients[SinkNeuronType])
        };

        Color = (
            (sourceColor.r),
            (sourceColor.g + sinkColor.g) / 2,
            (sinkColor.b)
        );
    }
    
    public override string ToString() => $"{SourceNeuronType.Name} -> {SinkNeuronType.Name}";
}