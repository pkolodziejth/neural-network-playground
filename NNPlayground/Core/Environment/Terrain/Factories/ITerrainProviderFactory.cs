namespace NNPlayground.Core.Environment.Terrain.Factories;

public interface ITerrainProviderFactory
{
    IWorldTerrainProvider CreateTerrainProvider(World world);
}