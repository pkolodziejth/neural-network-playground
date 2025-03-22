using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

/// <summary>
/// Outputs oscillating probability
/// </summary>
public class OSC : InputNeuronBase
{
    private readonly SimulationContext _context;

    public OSC(SimulationContext context)
    {
        _context = context;
        Id = 0b00000101;
    }


    protected override double CalculateOutputInternal(IAgent agent)
    {
        return Math.Cos(2 * Math.PI * _context.CurrentCycle / _context.Cycles);
    }
}