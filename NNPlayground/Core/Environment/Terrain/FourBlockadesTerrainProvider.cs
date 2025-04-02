using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class FourBlockadesTerrainProvider(World world) : IWorldTerrainProvider
{
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 1 / 4 - 1, world.WorldBlock.Y + world.WorldBlock.Height / 15, 2, world.WorldBlock.Height * 6 / 15),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 1 / 4 - 1, world.WorldBlock.Y + world.WorldBlock.Height * 8 / 15, 2, world.WorldBlock.Height * 6 / 15),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4 - 1, world.WorldBlock.Y + world.WorldBlock.Height / 15, 2, world.WorldBlock.Height * 6 / 15),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4 - 1, world.WorldBlock.Y + world.WorldBlock.Height * 8 / 15, 2, world.WorldBlock.Height * 6 / 15),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
    ];
    
    public WorldTerrain[] GetWorldTerrain() => _terrain;
}