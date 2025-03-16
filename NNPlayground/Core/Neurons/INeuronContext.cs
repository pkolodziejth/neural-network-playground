using System.Collections.Immutable;

namespace NNPlayground.Core.Neurons;

public interface INeuronContext
{
    public uint InputNeuronsCount { get; }
    public uint InternalNeuronsCount { get; }
    public uint OutputNeuronsCount { get; }
    public IImmutableDictionary<uint, Type> InputNeurons { get; set; }
    public IImmutableDictionary<uint, Type> InternalNeurons { get; set; }
    public IImmutableDictionary<uint, Type> OutputNeurons { get; set; }
    public IImmutableDictionary<Type, double> RedCoefficients { get; set; }
    public IImmutableDictionary<Type, double> GreenCoefficients { get; set; }
    public IImmutableDictionary<Type, double> BlueCoefficients { get; set; }
}