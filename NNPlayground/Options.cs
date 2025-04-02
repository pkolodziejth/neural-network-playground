using CommandLine;

namespace NNPlayground;

public record Options
{
    [Option('w', "worldSize", Required = true)]
    public int WorldSize { get; set; }
    
    [Option('p', "population", Required = true)]
    public int Population { get; set; }

    [Option('n', "genomeSize", Required = true)]
    public int GenomeSize { get; set; }
    
    [Option('g', "generations", Required = true)]
    public int Generations { get; set; }

    [Option('c', "cycles", Required = true)]
    public int Cycles { get; set; }

    [Option('z', "zoom", Required = true)]
    public int Zoom { get; set; }

    [Option('m', "mutationChance", Required = true)]
    public int MutationChance { get; set; }

    [Option('t', "terrainProvider", Required = true)]
    public string TerrainProvider { get; set; } = null!;

    [Option("dp1", Required = false)]
    public string? DelayedProvider1 { get; set; } = null!;

    [Option("dp2", Required = false)]
    public string? DelayedProvider2 { get; set; } = null!;

    [Option("dpt", Required = false)]
    public int? DelayedProviderThreshold { get; set; } = null!;
    
    [Option('s', "fileStorage", Required = true)]
    public string FileStorage { get; set; } = null!;
    
    [Option('x', "artifactsPrefix", Required = false)]
    public string? ArtifactsPrefix { get; set; }
}