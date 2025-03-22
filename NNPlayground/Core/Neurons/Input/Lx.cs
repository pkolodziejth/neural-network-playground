using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Lx : InputNeuronBase
{
    private readonly SimulationContext _context;

    public Lx(SimulationContext context)
    {
        _context = context;
        Id = 0b00000011;
    }
    
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return (double)agent.Position.x / (_context.WorldSize - 1);
    }
}