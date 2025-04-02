using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class TwoSidesTerrainProvider(World world) : IWorldTerrainProvider
{
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(0, 0, world.WorldBlock.Width / 10, world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(world.WorldBlock.Width - world.WorldBlock.Width / 10, 0, world.WorldBlock.Width, world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
    ];

    public WorldTerrain[] GetWorldTerrain() => _terrain;
}