using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NNPlayground;
using NNPlayground.Extensions;

var builder = Host.CreateApplicationBuilder(args);

var context = new SimulationContext(
    WorldSize: 128, 
    Population: 1000, 
    GenomeSize: 2, 
    Generations: 100, 
    Cycles: 300, 
    Socks: 50, 
    Coffee: 50, 
    Zoom: 5, 
    ExclusionZone: ExclusionZones.Middle);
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

