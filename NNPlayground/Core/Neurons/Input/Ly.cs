using System.Runtime.InteropServices;
using NNPlayground.Core.Objects;

namespace NNPlayground.Core.Neurons.Input;

public class Ly : InputNeuronBase
{
    private readonly SimulationContext _context;

    public Ly(SimulationContext context)
    {
        _context = context;
        Id = 0b00000100;
    }
    
    protected override double CalculateOutputInternal(IAgent agent)
    {
        return (double)agent.Position.y / (_context.WorldSize - 1);
    }
}