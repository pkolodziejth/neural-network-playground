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
                totalR += color.R * 255;
                totalG += color.G * 255;
                totalB += color.B * 255;
            }
    
            byte avgR = (byte)(totalR / colors.Count());
            byte avgG = (byte)(totalG / colors.Count());
            byte avgB = (byte)(totalB / colors.Count());
            
            var avgColor = Color.FromRgb(avgR, avgG, avgB);
            // return ColorHelper.FindClosestColor(avgColor);
            return avgColor;
        }
    }

    public string ToGraphString()
    {
        var sb = new StringBuilder("digraph test {\n");
        sb.Append($"label=\"{this.ToGenomeSequence()}\"\n");
        foreach (var gene in Genes)
        {
            sb.Append($"\t{gene} [weight={gene.Weight.ToString("F6", CultureInfo.InvariantCulture)}]\n");
        }

        sb.Append('}');
        return sb.ToString();
    }

    public string ToGenomeSequence()
    {
        var b = new StringBuilder();
        foreach (Gene gene in Genes)
        {
            b.Append(gene.Sequence);
            b.Append(" ");
        }

        return b.ToString();
    }

    public string ToGroupString()
    {
        return string.Join("|", Genes.Select(x => x.ToString().Replace(" -> ", "")).Distinct().Order());
    }
}