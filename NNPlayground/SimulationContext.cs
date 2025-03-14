namespace NNPlayground;

public record SimulationContext(int WorldSize, int GenomeSize, int Population, int Generations, int Cycles, int Socks, int Coffee, int Zoom)
{
    public int CurrentCycle { get; set; }
}