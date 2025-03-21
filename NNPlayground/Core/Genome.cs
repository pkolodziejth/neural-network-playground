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

            totalR |= colors[0].R;
            totalG |= colors[0].G;
            totalB |= colors[0].B;
            
            totalR |= colors[^1].R;
            totalG |= colors[^1].G;
            totalB |= colors[^1].B;

            // byte avgR = (byte)(totalR / colors.Count());
            // byte avgG = (byte)(totalG / colors.Count());
            // byte avgB = (byte)(totalB / colors.Count());
            //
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