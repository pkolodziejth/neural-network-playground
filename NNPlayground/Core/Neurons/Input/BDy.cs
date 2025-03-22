using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDy : InputNeuronBase
{
    private readonly SimulationContext _context;

    public BDy(SimulationContext context)
    {
        _context = context;
        Id = 0b00000010;
    }
    
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return 1 - Math.Abs(1 - 2 * agent.Position.y / (_context.WorldSize - 1));
    }
}