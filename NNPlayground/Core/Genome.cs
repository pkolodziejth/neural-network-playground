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
            byte totalR = 0, totalG = 0, totalB = 0;
            
            var colors = Genes.Select(x => x.Color).ToArray();

            foreach (var color in colors)
            {
                totalR = (byte)(~(color.R ^ totalR) & 0x000000FF);
                totalG = (byte)(~(color.G ^ totalG) & 0x000000FF);
                totalB = (byte)(~(color.B ^ totalB) & 0x000000FF);
            }
            
            var avgColor = Color.FromRgb(totalR, totalG, totalB);
            // return ColorHelper.FindClosestColor(avgColor);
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

    public string ToGroupString()
    {
        return string.Join("|", Genes.Select(x => x.ToString().Replace(" -> ", "")).Distinct().Order());
    }
}