using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Evolution.Crossover;

public interface ICrossover
{
    Agent Produce(Agent parent1, Agent parent2);
}