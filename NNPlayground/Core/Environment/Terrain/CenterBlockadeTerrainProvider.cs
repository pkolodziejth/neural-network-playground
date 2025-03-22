using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class CenterBlockadeTerrainProvider(World world) : IWorldTerrainProvider
{
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width / 2 - 1, world.WorldBlock.Y + world.WorldBlock.Height / 4, 2, world.WorldBlock.Height / 2),
            RestrictionType.Blocked,
            Color.DarkGray
        )
    ];
    
    public WorldTerrain[] GetWorldTerrain() => _terrain;
}