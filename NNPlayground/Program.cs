using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NNPlayground.Core;
using NNPlayground.Extensions;

var builder = Host.CreateApplicationBuilder(args);

var context = new SimulationContext(
    WorldSize: 128,
    Population: 3000,
    GenomeSize: 1000,
    Generations: 10000,
    Cycles: 300,
    Zoom: 5,
    MutationChance: 10,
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

