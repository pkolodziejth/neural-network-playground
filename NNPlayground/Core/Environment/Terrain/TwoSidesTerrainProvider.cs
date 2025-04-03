using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class TwoSidesTerrainProvider : IWorldTerrainProvider
{
    public WorldTerrain[] GetWorldTerrain(Rectangle world) =>
    [
        new(
            new(0, 0, world.Width / 8, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
        new(
            new(world.Width - world.Width / 8, 0, world.Width, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
    ];
}