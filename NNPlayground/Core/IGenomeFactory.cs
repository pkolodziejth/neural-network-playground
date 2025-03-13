namespace NNPlayground.Core;

public interface IGenomeFactory
{
    Genome CreateDefaultGenome();
    Genome CreateCrossoverGenome(Genome first, Genome second);
}