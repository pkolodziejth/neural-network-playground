using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Environment.Terrain;
using NNPlayground.Core.Objects;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace NNPlayground.Core;

public sealed class Simulation(SimulationContext context, IAgentFactory agentFactory, IServiceProvider provider)
{
    public async Task RunAsync(CancellationTokenSource cts)
    {
        Random random = new();

        // Prepare the world
        var worldBlock = new Rectangle(0, 0, context.WorldSize, context.WorldSize);
        var terrainProvider = provider.GetRequiredKeyedService<IWorldTerrainProvider>(context.TerrainProvider);
        var world = new World(SimulationContext: context, WorldBlock: worldBlock, Terrain: terrainProvider.GetWorldTerrain(worldBlock))
        {
            Agents = Enumerable.Range(0, context.Population).Select(_ => agentFactory.CreateDefaultAgent()).ToArray(),
            Coffee = Enumerable.Range(0, context.Coffee).Select(_ => new Coffee()).ToArray(),
            Socks = Enumerable.Range(0, context.Coffee).Select(_ => new Socks()).ToArray()
        };

        for (int g = 1; g <= context.Generations; g++)
        {
            Console.WriteLine($"Generation: {g}");

            world.DistributeObjects();

            Directory.CreateDirectory($"g{g}");

            // run cycles
            for (int c = 1; c <= context.Cycles; c++)
            {
                context.CurrentCycle = c;

                foreach (var agent in world.Agents) agent.ProcessCycle(world);

                // Print
                using var image = new Image<Rgba32>(context.WorldSize * context.Zoom, context.WorldSize * context.Zoom, Color.White);
                foreach (var terrain in world.Terrain) image.Mutate(x => x.Fill(terrain.Color, new Rectangle(terrain.Boundary.X * context.Zoom, terrain.Boundary.Y * context.Zoom, terrain.Boundary.Width * context.Zoom, terrain.Boundary.Height * context.Zoom)));
                foreach (var agent in world.Agents) image.Mutate(x => x.Fill(agent.Genome.Color, new Rectangle(agent.Position.x * context.Zoom, agent.Position.y * context.Zoom, context.Zoom, context.Zoom)));
                await image.SaveAsPngAsync($"g{g}/cycle_{c}.png", cts.Token);
            }

            // TODO: find the most popular genes
            if (g == context.Generations)
            {
                for (int index = 0; index < world.Agents.Length; index++)
                {
                    Agent agent = world.Agents[index];
                    await File.WriteAllTextAsync($"{index}.dot", agent.Genome.ToGraphString());
                }
            }

            // select winners and reproduce
            List<Agent> newPopulation = [];
            var winners = world.Agents.Where(agent => agent.Position.x > context.WorldSize / 2).ToArray();
            while (newPopulation.Count < context.Population)
            {
                var p1 = random.Next(0, winners.Length - 1);
                var p2 = random.Next(0, winners.Length - 1);
                var child = agentFactory.CreateCrossoverAgent(winners[p1], winners[p2]);
                newPopulation.Add(child);
            }

            world.Agents = newPopulation.ToArray();
        }

        await cts.CancelAsync();
    }
}