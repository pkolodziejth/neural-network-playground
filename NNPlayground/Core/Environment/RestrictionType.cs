namespace NNPlayground.Core.Environment;

[Flags]
public enum RestrictionType
{
    None = 1 << 0,
    Cold = 1 << 1,
    Hot = 1 << 2,
    Blocked = 1 << 3
}