using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;

namespace NNPlayground.Neurons;

public class NeuronFactory(IServiceProvider serviceProvider, SimulationContext context) : INeuronFactory
{
    public ISourceNeuron GetSourceNeuron(Type type, IAgent agent) =>
        ActivatorUtilities.CreateInstance(serviceProvider, type, GetParameters(type, agent)) as ISourceNeuron ?? throw new InvalidOperationException();
    
    public ISinkNeuron GetSinkNeuron(Type type, IAgent agent) =>
        ActivatorUtilities.CreateInstance(serviceProvider, type, GetParameters(type, agent)) as ISinkNeuron ?? throw new InvalidOperationException();
    
    private object[] GetParameters(Type type, IAgent agent) => 
        type.GetConstructors()[0].GetParameters().Select(p => p.ParameterType == typeof(IAgent) ? agent : serviceProvider.GetRequiredService(p.ParameterType)).ToArray();
}