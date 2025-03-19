namespace NNPlayground.Core;

public record SimulationContext(
    int WorldSize, 
    int GenomeSize, 
    int Population, 
    int Generations, 
    int Cycles, 
    int Socks, 
    int Coffee,
    int CoffeeCyclesLimit,
    int Zoom,
    int MutationChance,
    TerrainProviders TerrainProvider)
{
    public int CurrentCycle { get; set; }
}