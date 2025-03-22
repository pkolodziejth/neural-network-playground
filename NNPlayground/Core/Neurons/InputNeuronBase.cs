using NNPlayground.Core.Objects;
using static NNPlayground.Utils.MathHelper;

namespace NNPlayground.Core.Neurons;

public abstract class InputNeuronBase : IInputNeuron
{
    public byte Id { get; protected set; }
    
    protected abstract double CalculateOutputInternal(IAgent agent);

    public double CalculateOutput(IAgent agent, double weight,  ref Span<double?> outputs)
    {
        ref var cached = ref outputs[Id];

        if (cached is not null)
        {
            return cached.Value;
        }
        
        double output = CalculateOutputInternal(agent);
        output =  Tanh(output * weight);
        
        cached = output;
        
        return output;
    }
}