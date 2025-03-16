using NNPlayground.Core.Objects;

namespace NNPlayground.Core;

public interface IAgentFactory
{
    Agent CreateDefaultAgent();
    Agent CreateCrossoverAgent(Agent first, Agent second);
}