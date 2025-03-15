using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace NNPlayground;

public sealed class Simulation(SimulationContext context, IAgentFactory agentFactory, IServiceProvider provider)
{
    public async Task RunAsync(CancellationTokenSource cts)
    {
        Random random = new();

        // Prepare the world
        var world = new World(
            WorldBlock: new Rectangle(0, 0, context.WorldSize, context.WorldSize),
            ExclusionZones: provider.GetRequiredKeyedService<IWorldExclusionZones>(context.ExclusionZone)
            )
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
                foreach (var exclusionZone in world.ExclusionZones.GetExclusionZones(world.WorldBlock)) image.Mutate(x => x.Fill(Color.Black, new Rectangle(exclusionZone.X * context.Zoom, exclusionZone.Y * context.Zoom, exclusionZone.Width * context.Zoom, exclusionZone.Height * context.Zoom)));
                foreach (var agent in world.Agents) image.Mutate(x => x.Fill(agent.Genome.Color, new Rectangle(agent.Position.X * context.Zoom, agent.Position.Y * context.Zoom, context.Zoom, context.Zoom)));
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
            var winners = world.Agents.Where(agent => agent.Position.X > context.WorldSize / 2).ToArray();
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