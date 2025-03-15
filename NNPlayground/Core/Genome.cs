using System.Globalization;
using System.Text;
using SixLabors.ImageSharp;

namespace NNPlayground.Core;

public class Genome
{
    public required Gene[] Genes { get; init; }

    public Color Color
    {
        get
        {
            double totalR = 0, totalG = 0, totalB = 0;
            
            var colors = Genes.Select(x => x.Color).ToArray();
            
            foreach (var color in colors)
            {
                totalR += color.R;
                totalG += color.G;
                totalB += color.B;
            }
    
            byte avgR = (byte)(Math.Pow(totalR / Genes.Length, 2.2) * 255);
            byte avgG = (byte)(Math.Pow(totalG / Genes.Length, 2.2) * 255);
            byte avgB = (byte)(Math.Pow(totalB / Genes.Length, 2.2) * 255);
            
            var avgColor = Color.FromRgb(avgR, avgG, avgB);
            return ColorHelper.FindClosestColor(avgColor);
            return avgColor;
        }
    }

    public string ToGraphString()
    {
        var sb = new StringBuilder("digraph test {\n");
        foreach (var gene in Genes)
        {
            sb.Append($"\t{gene} [weight={gene.Weight.ToString("F6", CultureInfo.InvariantCulture)}]\n");
        }

        sb.Append('}');
        return sb.ToString();
    }
}