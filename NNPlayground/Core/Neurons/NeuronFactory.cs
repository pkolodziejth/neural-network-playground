using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons;

public class NeuronFactory(IServiceProvider serviceProvider, SimulationContext context) : INeuronFactory
{
    public ISourceNeuron GetSourceNeuron(Type type, IAgent agent) =>
        serviceProvider.GetRequiredService(type) as ISourceNeuron ?? throw new InvalidOperationException();

    public ISinkNeuron GetSinkNeuron(Type type, IAgent agent) => 
        serviceProvider.GetRequiredService(type) as ISinkNeuron ?? throw new InvalidOperationException();
}