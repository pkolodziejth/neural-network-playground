using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Environment.Terrain;
using NNPlayground.Core.Environment.Terrain.Factories;
using NNPlayground.Core.Evolution.Crossover;
using NNPlayground.Core.Evolution.Selection;
using NNPlayground.Core.Objects;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace NNPlayground.Core;

public sealed class Simulation(
    SimulationContext context,
    IAgentFactory agentFactory,
    ISelection selection,
    ICrossover crossover,
    ITerrainProviderFactory terrainFactory)
{
    public async Task RunAsync(CancellationTokenSource cts)
    {
        // Prepare the world
        var worldBlock = new Rectangle(0, 0, context.WorldSize, context.WorldSize);
        var world = new World(context, worldBlock, terrainFactory)
        {
            Agents = Enumerable.Range(0, context.Population).Select(_ => agentFactory.CreateDefaultAgent()).ToArray()
        };

        for (int g = 1; g <= context.Generations; g++)
        {
            context.CurrentGeneration = g;
            
            Console.WriteLine($"Generation: {g}");

            world.DistributeObjects();

            if(g < 10 || (g % 10 == 0 && g < 100) || g % 100 == 0) 
                Directory.CreateDirectory($"g{g}");

            var shuffledAgents = world.Agents.ToArray();
            
            // run cycles
            for (int c = 1; c <= context.Cycles; c++)
            {
                context.CurrentCycle = c;
                
                Random.Shared.Shuffle(shuffledAgents);
                
                foreach (var agent in shuffledAgents) agent.ProcessCycle(world);

                if (g < 10 || (g % 10 == 0 && g < 100) || g % 100 == 0)
                {
                    // Print
                    using var image = new Image<Rgba32>(context.WorldSize * context.Zoom, context.WorldSize * context.Zoom, Color.White);
                    foreach (var terrain in world.Terrain) image.Mutate(x => x.Fill(terrain.Color, new Rectangle(terrain.Boundary.X * context.Zoom, terrain.Boundary.Y * context.Zoom, terrain.Boundary.Width * context.Zoom, terrain.Boundary.Height * context.Zoom)));
                    foreach (var agent in world.Agents) image.Mutate(x => x.Fill(agent.Genome.Color, new Rectangle(agent.Position.x * context.Zoom, agent.Position.y * context.Zoom, context.Zoom, context.Zoom)));
                    await image.SaveAsPngAsync($"g{g}/cycle_{c}.png", cts.Token);
                }
            }
            
            if (g == context.Generations)
            {
                var popularGroups = world.Agents.GroupBy(x => x.Genome.ToGroupString()).OrderByDescending(x => x.Count()).ToList();
                
                for (int i = 0; i < popularGroups.Count || i == 10; i++)
                {
                    Agent agent = popularGroups[i].First();
                    await File.WriteAllTextAsync($"{i}.dot", agent.Genome.ToGraphString());
                }
            }

            // select winners and reproduce
            List<Agent> newPopulation = [];
            
            var winners = world.Agents.Where(a => selection.Select(world, a)).ToArray();

            while (newPopulation.Count < context.Population)
            {
                var p1 = Random.Shared.Next(0, winners.Length);
                var p2 = Random.Shared.Next(0, winners.Length);
                var child = crossover.Produce(winners[p1], winners[p2]);
                newPopulation.Add(child);
            }

            world.Agents = newPopulation.ToArray();
        }

        await cts.CancelAsync();
    }
}