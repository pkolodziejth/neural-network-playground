namespace NNPlayground.Core;

public record SimulationContext(
    int WorldSize, 
    int GenomeSize, 
    int Population, 
    int Generations, 
    int Cycles,
    int Zoom,
    int MutationChance)
{
    public int CurrentGeneration { get; set; }

    public int CurrentCycle { get; set; }
}