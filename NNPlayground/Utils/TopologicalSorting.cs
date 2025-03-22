using NNPlayground.Core;

namespace NNPlayground.Utils;

public static class TopologicalSorting
{
    public static int Sort(Gene[] genes, Dictionary<Type, HashSet<Type>> graph, Span<Type> output)
    {
        Dictionary<Type, int> inDegree = [];
        
        foreach (var gene in genes)
        {
            inDegree[gene.SourceNeuronType] = 0;
            inDegree[gene.SinkNeuronType] = 0;
            
            inDegree[gene.SinkNeuronType]++;
        }
        
        Queue<Type> queue = [];
        int outputIndex = 0;

        foreach (var (type, degree) in inDegree)
        {
            if (degree == 0)
            {
                queue.Enqueue(type);
            }
        }
        
        while (queue.Count > 0)
        {
            Type neuron = queue.Dequeue();
            
            output[outputIndex++] = neuron;

            if (graph[neuron] is not { } outgoing)
            {
                continue;
            }
            
            foreach (var gene in outgoing)
            {
                inDegree[gene]--;

                if (inDegree[gene] == 0)
                {
                    queue.Enqueue(gene);
                }
            }
        }

        return outputIndex;
    }
}
