namespace NNPlayground.Core.Environment;

[Flags]
public enum TerrainType
{
    None = 1 << 0,
    Blocked = 1 << 1,
    Reproduce = 1 << 2
}