using NNPlayground.Core;

namespace NNPlayground.Neurons
{
    public abstract class NeuronBase
    {
        public required IAgent Agent { get; set; }
        public required SimulationContext SimulationContext { get; set; }
        public bool IsInitialized { get; set; }
    
        public void Initialize(IAgent agent, SimulationContext context)
        {
            if(IsInitialized) return;
            Agent = agent;
            SimulationContext = context;
            IsInitialized = true;
        }
    }
}