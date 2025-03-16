using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public class DefaultTerrainProvider : IWorldTerrainProvider
{
    public WorldTerrain[] GetWorldTerrain(Rectangle world) => [];
}