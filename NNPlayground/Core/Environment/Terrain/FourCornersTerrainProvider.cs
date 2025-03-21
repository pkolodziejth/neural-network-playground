using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class FourCornersTerrainProvider(World world) : IWorldTerrainProvider
{
    private static int _ratio = 4;
    
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(0, 0, world.WorldBlock.Width / _ratio, world.WorldBlock.Height / _ratio),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(world.WorldBlock.Width - world.WorldBlock.Width / _ratio, 0, world.WorldBlock.Width, world.WorldBlock.Height / _ratio),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(0, world.WorldBlock.Height - world.WorldBlock.Height / _ratio, world.WorldBlock.Width / _ratio, world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(world.WorldBlock.Width - world.WorldBlock.Width / _ratio, world.WorldBlock.Height - world.WorldBlock.Height / _ratio, world.WorldBlock.Width, world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
    ];

    public WorldTerrain[] GetWorldTerrain() => _terrain;
}