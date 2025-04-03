using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class DefaultTerrainProvider : IWorldTerrainProvider
{
    public WorldTerrain[] GetWorldTerrain(Rectangle world) => [
        new(
            new(world.Width / 2, 0, world.Width, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        )
    ];
}