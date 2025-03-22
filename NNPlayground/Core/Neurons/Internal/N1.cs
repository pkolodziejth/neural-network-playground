namespace NNPlayground.Core.Neurons.Internal;

public class N1 : InternalNeuronBase
{
    public N1() : base(0b10000001)
    {
        LatchedOutput = 0.11;
    }
}