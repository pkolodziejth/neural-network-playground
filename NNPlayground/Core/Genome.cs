using System.Globalization;
using System.Text;
using NNPlayground.Core.Neurons.Input;
using NNPlayground.Core.Neurons.Internal;
using NNPlayground.Core.Neurons.Output;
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
            
            totalR |= Genes[0].Color.R;
            totalG |= Genes[0].Color.G;
            totalB |= Genes[0].Color.B;
            
            totalR |= Genes[^1].Color.R;
            totalG |= Genes[^1].Color.G;
            totalB |= Genes[^1].Color.B;
            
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