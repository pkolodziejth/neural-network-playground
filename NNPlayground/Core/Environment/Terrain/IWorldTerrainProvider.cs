using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment.Terrain;

public interface IWorldTerrainProvider
{
    WorldTerrain[] GetWorldTerrain(Rectangle world);
}