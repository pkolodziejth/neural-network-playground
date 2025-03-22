using NNPlayground.Core.Neurons;

namespace NNPlayground.Core;

public class GenomeFactory(SimulationContext simulationContext, INeuronContext neuronContext) : IGenomeFactory
{
    // TODO: Add support for strategies
    public Genome CreateDefaultGenome()
    {
        ICollection<Gene> genes = [];

        while (genes.Count < simulationContext.GenomeSize)
        {
            var gene = new Gene(neuronContext);
            // if (!genes.Any(g => g.SourceNeuronType == gene.SourceNeuronType && g.SinkNeuronType == gene.SinkNeuronType))
            // {
                genes.Add(gene);
            // }
        }
        
        return new Genome
        {
            Genes = genes.ToArray()
        };
    }
    
    public Genome CreateCrossoverGenome(Genome first, Genome second)
    {
        var random = new Random();
        var genomeSize = simulationContext.GenomeSize;

        ICollection<Gene> offspringGenes = [];

        for (int i = 0; offspringGenes.Count < simulationContext.GenomeSize; i++)
        {
            var randomParent = random.Next(0, 2) switch
            {
                0 => first,
                1 => second,
            };
            
            var randomParentGene = random.Next(0, simulationContext.GenomeSize);

            var gene = randomParent.Genes[randomParentGene];
            // if (i > 15 || !offspringGenes.Any(g => g.SourceNeuronType == gene.SourceNeuronType && g.SinkNeuronType == gene.SinkNeuronType))
            // {
                offspringGenes.Add(gene);
            // }
        }

        var result = offspringGenes.ToArray();
        
        if (random.Next(0, 1000) < int.Min(simulationContext.MutationChance, 1000))
        {
            var randomGeneIndex = random.Next(0, simulationContext.GenomeSize);
            result[randomGeneIndex] = new Gene(neuronContext);
        }

        return new Genome { Genes = result };
    }
}