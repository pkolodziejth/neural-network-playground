namespace NNPlayground.Core.Environment.Terrain.Factories;

public class DelayedBlockadeTerrainProviderFactory : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        return new DelayedBlockadeTerrainProvider(world, 5000);
    }
}