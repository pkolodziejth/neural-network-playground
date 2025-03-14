using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;

namespace NNPlayground.Neurons;

public class NeuronFactory(IServiceProvider serviceProvider, SimulationContext context) : INeuronFactory
{
    public ISourceNeuron GetSourceNeuron(Type type, IAgent agent)
    {
        var sourceNeuron = serviceProvider.GetRequiredService(type) as ISourceNeuron ?? throw new InvalidOperationException();
        sourceNeuron.Initialize(agent, context);
        return sourceNeuron;
    }

    public ISinkNeuron GetSinkNeuron(Type type, IAgent agent)
    {
        var sourceNeuron = serviceProvider.GetRequiredService(type) as ISinkNeuron ?? throw new InvalidOperationException();
        sourceNeuron.Initialize(agent, context);
        return sourceNeuron;
    }
}