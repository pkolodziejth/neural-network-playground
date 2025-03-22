using System.Runtime.CompilerServices;

namespace NNPlayground.Utils;

public class MathHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Tanh(double x)
    {
        return x * (27 + x * x) / (27 + 9 * x * x);
    }
}