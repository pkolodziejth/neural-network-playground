using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain.Factories;

public class FourBlockadesTerrainProviderFactory : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        return new FourBlockadesTerrainProvider(world);
    }
}