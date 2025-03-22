using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class FourBlockadesTerrainProvider(World world) : IWorldTerrainProvider
{
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width / 4, world.WorldBlock.Y, 2, world.WorldBlock.Height / 4),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width / 8 + 1, world.WorldBlock.Y + world.WorldBlock.Height / 4, world.WorldBlock.Width / 4, 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4 - 2, world.WorldBlock.Y + world.WorldBlock.Height / 8 + 1, 2, world.WorldBlock.Height / 4),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4, world.WorldBlock.Y + world.WorldBlock.Height / 4, world.WorldBlock.Width / 4, 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width / 4, world.WorldBlock.Y + world.WorldBlock.Height * 3 / 4 - world.WorldBlock.Height / 8 - 2, 2, world.WorldBlock.Height / 4),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X, world.WorldBlock.Y + world.WorldBlock.Height * 3 / 4 - 2, world.WorldBlock.Width / 4, 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4 - 2, world.WorldBlock.Y + world.WorldBlock.Height * 3 / 4, 2, world.WorldBlock.Height / 4),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.X + world.WorldBlock.Width * 3 / 4 - world.WorldBlock.Width / 8 - 1, world.WorldBlock.Y + world.WorldBlock.Height * 3 / 4 - 2, world.WorldBlock.Width / 4, 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
    ];
    
    public WorldTerrain[] GetWorldTerrain() => _terrain;
}