using System.Collections.Immutable;
using System.Reflection;
using SixLabors.ImageSharp;

namespace NNPlayground.Neurons;

public class NeuronContext : INeuronContext
{
    public uint InputNeuronsCount { get; }
    public uint InternalNeuronsCount { get; }
    public uint OutputNeuronsCount { get; }

    public IImmutableDictionary<uint, Type> InputNeurons { get; set; } 
    
    public IImmutableDictionary<uint, Type> InternalNeurons { get; set; } 
    
    public IImmutableDictionary<uint, Type> OutputNeurons { get; set; }
    
    public IImmutableDictionary<Type, double> RedCoefficients { get; set; } 
    
    public IImmutableDictionary<int, double> GreenCoefficients { get; set; } 
    
    public IImmutableDictionary<Type, double> BlueCoefficients { get; set; } 

    public NeuronContext()
    {
        InputNeurons = GetNeuronsLookup<IInputNeuron>();
        InternalNeurons = GetNeuronsLookup<IInternalNeuron>();
        OutputNeurons = GetNeuronsLookup<IOutputNeuron>();
        
        InputNeuronsCount = (uint)InputNeurons.Count;
        InternalNeuronsCount = (uint)InternalNeurons.Count;
        OutputNeuronsCount = (uint)OutputNeurons.Count;

        int[] greens = [0, 1, 2, 3, 4, 5,6,7,8,9]; 
        
        RedCoefficients = InputNeurons.ToImmutableDictionary(n => n.Value, n => (n.Key + 1.0d) / InputNeuronsCount);
        GreenCoefficients = greens.ToImmutableDictionary(n => n, n => (n + 1.0d) / greens.Length);
        BlueCoefficients = OutputNeurons.ToImmutableDictionary(n => n.Value, n => (n.Key + 1.0d) / OutputNeuronsCount);
    }

    private IImmutableDictionary<uint, Type> GetNeuronsLookup<T>() where T : INeuron
    {
        return Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(T).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
            .OrderBy(x => x.Name)
            .Select((t,i) => (Type: t, Index: i))
            .ToImmutableDictionary(tuple => (uint)tuple.Index, tuple => tuple.Type);
    }
}