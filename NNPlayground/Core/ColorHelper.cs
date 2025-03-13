using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace NNPlayground.Core
{
    public static class ColorHelper
    {
        public static Color[] palette = {
            Color.Red,
            Color.Green,
            Color.Blue,
            Color.Yellow,
            Color.Orange,
            Color.Brown,
            Color.Pink
        };
        
        public static Color FindClosestColor(Color target)
        {
            return palette.OrderBy(c => GetColorDistance(target, c)).First();
        }

        private static double GetColorDistance(Color c1, Color c2)
        {
            var rgb1 = c1.ToPixel<Rgba32>();
            var rgb2 = c2.ToPixel<Rgba32>();

            int rDiff = rgb1.R - rgb2.R;
            int gDiff = rgb1.G - rgb2.G;
            int bDiff = rgb1.B - rgb2.B;
            
            return Math.Sqrt(rDiff * rDiff + gDiff * gDiff + bDiff * bDiff);
        }
    }
}