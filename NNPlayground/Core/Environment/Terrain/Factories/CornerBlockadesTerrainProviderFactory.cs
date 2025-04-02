namespace NNPlayground.Core.Environment.Terrain.Factories;

public class CornerBlockadesTerrainProviderFactory : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        return new CornerBlockadesTerrainProvider(world);
    }
}