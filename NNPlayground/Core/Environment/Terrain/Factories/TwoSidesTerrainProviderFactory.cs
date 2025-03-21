namespace NNPlayground.Core.Environment.Terrain.Factories;

public class TwoSidesTerrainProviderFactory : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        return new TwoSidesTerrainProvider(world);
    }
}