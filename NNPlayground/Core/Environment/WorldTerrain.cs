using SixLabors.ImageSharp;

namespace NNPlayground.Core.Environment;

public record WorldTerrain(Rectangle Boundary, RestrictionType Restriction, Color Color);