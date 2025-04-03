using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class FourCornersTerrainProvider : IWorldTerrainProvider
{
    private static int _ratio = 6;
    
    public WorldTerrain[] GetWorldTerrain(Rectangle world) =>
    [
        new(
            new(0, 0, world.Width / _ratio, world.Height / _ratio),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
        new(
            new(world.Width - world.Width / _ratio, 0, world.Width, world.Height / _ratio),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
        new(
            new(0, world.Height - world.Height / _ratio, world.Width / _ratio, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
        new(
            new(world.Width - world.Width / _ratio, world.Height - world.Height / _ratio, world.Width, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        ),
    ];
}