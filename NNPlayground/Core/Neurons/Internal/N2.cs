namespace NNPlayground.Core.Neurons.Internal;

public class N2 : InternalNeuronBase
{
    public N2() : base(0b10000010)
    {
        LatchedOutput = 0.12;
    }
}