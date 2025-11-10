using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NNPlayground.Core;
using NNPlayground.Extensions;

var builder = Host.CreateApplicationBuilder(args);

var context = new SimulationContext(
    WorldSize: 128,
    Population: 2000,
    GenomeSize: 8,
    Generations: 1,
    Cycles: 300,
    Zoom: 5,
    MutationChance: 0,
    TerrainProvider: TerrainProviders.FourCorners);
builder.Services.RegisterServices(context);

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

