using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core;

public class AgentFactory(IGenomeFactory genomeFactory, IServiceScopeFactory serviceScopeFactory) : IAgentFactory
{
    public Agent CreateDefaultAgent()
    {
        var genome = genomeFactory.CreateDefaultGenome();
        return new Agent(genome, serviceScopeFactory.CreateScope());
    }

    public Agent CreateCrossoverAgent(Agent first, Agent second)
    {
        var genome = genomeFactory.CreateCrossoverGenome(first.Genome, second.Genome);
        return new Agent(genome, serviceScopeFactory.CreateScope());
    }
}