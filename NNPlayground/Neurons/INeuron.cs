using NNPlayground.Core;

namespace NNPlayground.Neurons;

public interface INeuron
{
    IAgent Agent { get; set; }
    SimulationContext SimulationContext { get; set; }
    bool IsInitialized { get; set; }
    void Initialize(IAgent agent, SimulationContext context);
}