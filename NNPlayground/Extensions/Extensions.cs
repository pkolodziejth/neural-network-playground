using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Environment.Terrain;
using NNPlayground.Core.Environment.Terrain.Factories;
using NNPlayground.Core.Evolution.Crossover;
using NNPlayground.Core.Evolution.Selection;
using NNPlayground.Core.Neurons;

namespace NNPlayground.Extensions;

public static class ServiceCollectionExtensions
{
    public static void RegisterServices(this IServiceCollection services, SimulationContext simulationContext)
    {
        services.AddSingleton<SimulationContext>(_ => simulationContext);
        services.AddSingleton<Simulation>();
            
        var neuronTypes = Assembly.GetCallingAssembly().GetTypes().Where(t => !t.Name.Contains("Base") && t.IsClass && t.IsAssignableTo(typeof(INeuron)));
        foreach (Type type in neuronTypes) services.AddScoped(type);
        
        services.AddTransient<IAgentFactory, AgentFactory>();
        services.AddTransient<IGenomeFactory, GenomeFactory>();
        services.AddTransient<INeuronFactory, NeuronFactory>();
        services.AddSingleton<INeuronContext, NeuronContext>();

        services.AddSingleton<ITerrainProviderFactory, DelayedBlockadeTerrainProviderFactory>();

        services.AddSingleton<ISelection, DefaultSelection>();
        services.AddSingleton<ICrossover, DefaultCrossover>();
    }
}