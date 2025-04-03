using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class CenterBlockadeTerrainProvider : IWorldTerrainProvider
{
    public WorldTerrain[] GetWorldTerrain(Rectangle world) =>
    [
        new(
            new(world.X + world.Width / 2 - 1, world.Y + world.Height / 4, 2, world.Height / 2),
            TerrainType.Blocked,
            Color.DarkGray
        ),
        new(
            new(world.Width / 2, 0, world.Width, world.Height),
            TerrainType.Reproduce,
            Color.LightGreen
        )
    ];
}