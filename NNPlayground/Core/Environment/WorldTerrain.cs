using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment;

public record WorldTerrain(Rectangle Boundary, TerrainType Terrain, Color Color);