using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

/// <summary>
/// If agent has coffee outputs guaranteed probability
/// </summary>
public class CFN : InputNeuronBase
{
    public override double CalculateOutput(IAgent agent, double weight) => agent.HasCoffee ? 1 : 0;
}