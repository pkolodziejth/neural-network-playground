namespace NNPlayground.Core.Environment;

[Flags]
public enum RestrictionType
{
    None = 1 << 0,
    Blocked = 1 << 1
}