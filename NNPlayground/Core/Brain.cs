using NNPlayground.Neurons;

namespace NNPlayground.Core;

public class Brain
{
    public ICollection<IOutputNeuron> OutputNeurons { get; } = [];
}