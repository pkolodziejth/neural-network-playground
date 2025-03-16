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
            if (!genes.Any(g => g.SourceNeuronType == gene.SourceNeuronType && g.SinkNeuronType == gene.SinkNeuronType))
            {
                genes.Add(gene);
            }
        }
        
        return new Genome
        {
            Genes = genes.ToArray()
        };
    }

    // TODO: Add support for strategies
    // TODO: Add support for random child size
    public Genome CreateCrossoverGenome(Genome first, Genome second)
    {
        // var random = new Random();
        // var genomeSize = simulationContext.GenomeSize;
        // int parentTake = random.Next(1, genomeSize - 1);
        // int partnerTake = genomeSize - parentTake;
        // var offspringGenes = first.Genes.Take(parentTake).Concat(second.Genes.Skip(parentTake).Take(partnerTake)).ToArray();
        //
        // var genome = new Genome { Genes = offspringGenes };
        //
        // return genome;
        
        var random = new Random();
        var genomeSize = simulationContext.GenomeSize;
        Genome[] parentGenomes = [first, second];

        ICollection<Gene> offspringGenes = [];

        for (int i = 0; offspringGenes.Count < simulationContext.GenomeSize; i++)
        {
            var randomParentIndex = random.Next(0, 1);
            var randomParentGene = random.Next(0, simulationContext.GenomeSize - 1);

            var gene = parentGenomes[randomParentIndex].Genes[randomParentGene];
            if (i > 15 || !offspringGenes.Any(g => g.SourceNeuronType == gene.SourceNeuronType && g.SinkNeuronType == gene.SinkNeuronType))
            {
                offspringGenes.Add(gene);
            }
        }

        return new Genome { Genes = offspringGenes.ToArray() };
    }
}