using NNPlayground.Core;
using static System.Math;

namespace NNPlayground.Neurons
{
    public abstract class InternalNeuronBase : IInternalNeuron
    {
        public abstract double LatchedOutput { get; set; }
        public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
        private bool CycleGuard { get; set; }
        
        public double CalculateOutput(IAgent agent, double weight)
        {
            if (CycleGuard) return LatchedOutput;
            
            CycleGuard = true;

            LatchedOutput = SourceConnections.DefaultIfEmpty((this, weight)).Sum(c => c.Source.CalculateOutput(agent, c.Weight));
            LatchedOutput = Tanh(LatchedOutput * weight);

            CycleGuard = false;
            
            return LatchedOutput;
        }
    }
}