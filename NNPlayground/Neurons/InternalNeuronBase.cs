using static System.Math;

namespace NNPlayground.Neurons
{
    public abstract class InternalNeuronBase : NeuronBase, IInternalNeuron
    {
        public abstract double LatchedOutput { get; set; }
        public ICollection<(ISourceNeuron Source, double Weight)> SourceConnections { get; set; } = [];
        private bool CycleGuard { get; set; }
        
        public double CalculateOutput(Type sinkNeuronType, double weight)
        {
            if (CycleGuard) return LatchedOutput;
            
            CycleGuard = true;

            LatchedOutput = SourceConnections
                .DefaultIfEmpty((this, weight))
                .Sum(c => c.Source.CalculateOutput(this.GetType(), c.Weight));
            LatchedOutput = Tanh(LatchedOutput * weight);

            CycleGuard = false;
            
            return LatchedOutput;
        }
    }
}