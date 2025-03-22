namespace NNPlayground.Core.Environment.Terrain.Factories;

public class FourCornersTerrainProviderFactory : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        return new FourCornersTerrainProvider(world);
    }
}