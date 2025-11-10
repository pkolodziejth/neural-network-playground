using System.Globalization;
using System.Text;
using SixLabors.ImageSharp;

namespace NNPlayground.Core;

public class Genome
{
    public required Gene[] Genes { get; init; }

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