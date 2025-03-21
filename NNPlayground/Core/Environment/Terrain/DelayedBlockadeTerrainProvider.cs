namespace NNPlayground.Core.Environment.Terrain;

public class DelayedBlockadeTerrainProvider : IWorldTerrainProvider
{
    private readonly World _world;
    
    private readonly int _threshold;

    private readonly TwoSidesTerrainProvider _twoSidesTerrainProvider;
    
    private readonly FourBlockadesTerrainProvider _blockadeProvider;

    private readonly WorldTerrain[] _terrain1;
    
    private readonly WorldTerrain[] _terrain2;
    
    public DelayedBlockadeTerrainProvider(World world, int threshold)
    {
        _world = world;
        _threshold = threshold;
        _twoSidesTerrainProvider = new TwoSidesTerrainProvider(world);
        _blockadeProvider = new FourBlockadesTerrainProvider(world);

        _terrain1 = _twoSidesTerrainProvider.GetWorldTerrain();
        _terrain2 = [.._terrain1, .._blockadeProvider.GetWorldTerrain()];
    }

    public WorldTerrain[] GetWorldTerrain() => _world.SimulationContext.CurrentGeneration switch
    {
        var x when x <= _threshold => _terrain1,
        var x when x > _threshold => _terrain2,
    };
}