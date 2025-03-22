using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class BDx : InputNeuronBase
{
    private readonly SimulationContext _context;

    public BDx(SimulationContext context)
    {
        _context = context;
        Id = 0b00000001;
    }
    
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return 1 - Math.Abs(1 - 2 * agent.Position.x / (_context.WorldSize - 1));
    }
}