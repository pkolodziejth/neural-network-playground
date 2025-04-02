using CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NNPlayground;
using NNPlayground.Core;
using NNPlayground.Extensions;

await Parser.Default
    .ParseArguments<Options>(args)
    .WithParsedAsync(async o =>
    {
        var builder = Host.CreateApplicationBuilder(args);

        var context = new SimulationContext(
            WorldSize: o.WorldSize,
            Population: o.Population,
            GenomeSize: o.GenomeSize,
            Generations: o.Generations,
            Cycles: o.Cycles,
            Zoom: o.Zoom,
            MutationChance: o.MutationChance);

        builder.Services.RegisterServices(o, context);

        CancellationTokenSource cts = new();

        using IHost host = builder.Build();
        var simulation = host.Services.GetRequiredService<Simulation>();
        await simulation.RunAsync(cts);

        try
        {
            await host.RunAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Application stopped gracefully.");
        }
    });

