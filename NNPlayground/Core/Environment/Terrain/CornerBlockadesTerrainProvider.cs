using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class CornerBlockadesTerrainProvider(World world) : IWorldTerrainProvider
{
    private static double _ratio = 4.5;
    
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new((int)(world.WorldBlock.Width / _ratio), (int)(world.WorldBlock.Height / (1.5 * _ratio)), 2, (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(0, (int)(world.WorldBlock.Height / _ratio), (int)(world.WorldBlock.Width / _ratio), 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio) - 2, 0, 2, (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio) - (int)(world.WorldBlock.Width / (1.5 * _ratio)), (int)(world.WorldBlock.Height / _ratio), (int)(world.WorldBlock.Width / _ratio), 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new((int)(world.WorldBlock.Width / (1.5 * _ratio)), world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio) - 2, (int)(world.WorldBlock.Width / _ratio), 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new((int)(world.WorldBlock.Width / _ratio), world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio), 2, (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio), world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio) - 2, (int)(world.WorldBlock.Width / _ratio), 2),
            RestrictionType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio) - 2, world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio) - (int)(world.WorldBlock.Height / (1.5 * _ratio)), 2, (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.Blocked,
            Color.DarkGray
        )
    ];

    public WorldTerrain[] GetWorldTerrain() => _terrain;
}