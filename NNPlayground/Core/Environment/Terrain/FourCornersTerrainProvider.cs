using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class FourCornersTerrainProvider(World world) : IWorldTerrainProvider
{
    private static double _ratio = 4.5;
    
    private readonly WorldTerrain[] _terrain =
    [
        new(
            new(0, 0, (int)(world.WorldBlock.Width / _ratio), (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio), 0, world.WorldBlock.Width, (int)(world.WorldBlock.Height / _ratio)),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(0, world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio), (int)(world.WorldBlock.Width / _ratio), world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
        new(
            new(world.WorldBlock.Width - (int)(world.WorldBlock.Width / _ratio), world.WorldBlock.Height - (int)(world.WorldBlock.Height / _ratio), world.WorldBlock.Width, world.WorldBlock.Height),
            RestrictionType.None,
            Color.LightGreen
        ),
        
        // new(
        //     new(world.WorldBlock.Width / 2 - world.WorldBlock.Width / (2 * _ratio), 0, world.WorldBlock.Width / _ratio, world.WorldBlock.Height / _ratio),
        //     RestrictionType.None,
        //     Color.LightGreen
        // ),
        // new(
        //     new(world.WorldBlock.Width / 2 - world.WorldBlock.Width / (2 * _ratio), world.WorldBlock.Height - world.WorldBlock.Height / _ratio, world.WorldBlock.Width / _ratio, world.WorldBlock.Height / _ratio),
        //     RestrictionType.None,
        //     Color.LightGreen
        // ),
        // new(
        //     new(0, world.WorldBlock.Height / 2 - world.WorldBlock.Height / (2 * _ratio), world.WorldBlock.Width / _ratio, world.WorldBlock.Height / _ratio),
        //     RestrictionType.None,
        //     Color.LightGreen
        // ),
        // new(
        //     new(world.WorldBlock.Width - world.WorldBlock.Width / _ratio, world.WorldBlock.Height / 2 - world.WorldBlock.Height / (2 * _ratio), world.WorldBlock.Width / _ratio, world.WorldBlock.Height / _ratio),
        //     RestrictionType.None,
        //     Color.LightGreen
        // ),
    ];

    public WorldTerrain[] GetWorldTerrain() => _terrain;
}