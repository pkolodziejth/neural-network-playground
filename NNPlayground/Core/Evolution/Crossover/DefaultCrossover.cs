using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Evolution.Crossover;

public class DefaultCrossover(IGenomeFactory genomeFactory, IServiceScopeFactory serviceScopeFactory) : ICrossover
{
    public Agent Produce(Agent first, Agent second)
    {
        var genome = genomeFactory.CreateCrossoverGenome(first.Genome, second.Genome);
        return new Agent(genome, serviceScopeFactory.CreateScope());
    }
}