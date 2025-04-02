namespace NNPlayground.Core.Environment.Terrain;

public class DelayedBlockadeTerrainProvider : IWorldTerrainProvider
{
    private readonly World _world;
    
    private readonly int _threshold;

    private readonly WorldTerrain[] _terrain1;
    
    private readonly WorldTerrain[] _terrain2;
    
    public DelayedBlockadeTerrainProvider(World world, IWorldTerrainProvider provider1, IWorldTerrainProvider provider2, int threshold)
    {
        _world = world;
        _threshold = threshold;

        _terrain1 = provider1.GetWorldTerrain();
        _terrain2 = [.._terrain1, ..provider2.GetWorldTerrain()];
    }

    public WorldTerrain[] GetWorldTerrain() => _world.SimulationContext.CurrentGeneration switch
    {
        var x when x <= _threshold => _terrain1,
        var x when x > _threshold => _terrain2,
    };
}