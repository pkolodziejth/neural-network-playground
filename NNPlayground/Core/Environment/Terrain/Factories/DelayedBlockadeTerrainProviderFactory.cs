using Microsoft.Extensions.DependencyInjection;

namespace NNPlayground.Core.Environment.Terrain.Factories;

public class DelayedBlockadeTerrainProviderFactory(
    Options options,
    [FromKeyedServices("df1")] ITerrainProviderFactory factory1,
    [FromKeyedServices("df2")] ITerrainProviderFactory factory2
    ) : ITerrainProviderFactory
{
    public IWorldTerrainProvider CreateTerrainProvider(World world)
    {
        var provider1 = factory1.CreateTerrainProvider(world);
        var provider2 = factory2.CreateTerrainProvider(world);
        
        return new DelayedBlockadeTerrainProvider(world, provider1, provider2, options.DelayedProviderThreshold!.Value);
    }
}