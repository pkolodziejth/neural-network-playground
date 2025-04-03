namespace NNPlayground.Core.Environment;

[Flags]
public enum TerrainType
{
    SweetSpot = 1 << 0,
    Blocked = 1 << 1
}