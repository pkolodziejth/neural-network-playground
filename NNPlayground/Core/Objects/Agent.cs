using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Neurons;
using NNPlayground.Core.Neurons.Input;
using UnityEngine;
using Random = System.Random;

namespace NNPlayground.Core.Objects;

public record Agent : IAgent, IDisposable
{
    private readonly Random _random = new();
    
    public Genome Genome { get; set; }
    public Vector2Int Position { get; set; }
    public Vector2Int Direction { get; set; }

    private IServiceScope ServiceScope { get; set; }
    private Brain Brain { get; set; } = new();
    
    public Agent(Genome genome, IServiceScope serviceScope)
    {
        ServiceScope = serviceScope;
        Genome = genome;

        var neuronFactory = ServiceScope.ServiceProvider.GetRequiredService<INeuronFactory>();
        
        foreach (var gene in genome.Genes)
        {
            var sourceNeuron = neuronFactory.GetSourceNeuron(gene.SourceNeuronType, this);
            var sinkNeuron = neuronFactory.GetSinkNeuron(gene.SinkNeuronType, this);

            if (!sinkNeuron.SourceConnections.Select(x => x.Source).Contains(sourceNeuron))
            {
                sinkNeuron.SourceConnections.Add((sourceNeuron, gene.Weight));
            }

            if (sinkNeuron is IOutputNeuron outputNeuron && !Brain.OutputNeurons.Contains(sinkNeuron))
            {
                Brain.OutputNeurons.Add(outputNeuron);
            }
        }
    }
    
    public void ProcessCycle(IWorld world)
    {
        foreach (var neuron in Brain.OutputNeurons.OrderBy(_ => _random.Next())) neuron.Activate(world, this);
    }

    public void Dispose() => ServiceScope.Dispose();
}