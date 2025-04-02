using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using NNPlayground.Core;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Environment.Terrain;
using NNPlayground.Core.Environment.Terrain.Factories;
using NNPlayground.Core.Evolution.Crossover;
using NNPlayground.Core.Evolution.Selection;
using NNPlayground.Core.Neurons;
using NNPlayground.Filesystem;

namespace NNPlayground.Extensions;

public static class ServiceCollectionExtensions
{
    private static readonly Dictionary<string, Type> _fileStorageServices = new()
    {
        ["null"] = typeof(NullFileStorage),
        ["azure"] = typeof(AzureBlobFileStorage)
    };
    
    private static readonly Dictionary<string, Type> _terrainProviderFactoryServices = new()
    {
        ["fc"] = typeof(FourCornersTerrainProviderFactory),
        ["fb"] = typeof(FourBlockadesTerrainProviderFactory),
        ["ts"] = typeof(TwoSidesTerrainProviderFactory),
        ["cb"] = typeof(CornerBlockadesTerrainProviderFactory),
        ["dt"] = typeof(DelayedBlockadeTerrainProviderFactory),
    };
    
    public static void RegisterServices(this IServiceCollection services, Options options, SimulationContext simulationContext)
    {
        services.AddSingleton(options);
        
        services.AddSingleton<SimulationContext>(_ => simulationContext);
        services.AddSingleton<Simulation>();
            
        var neuronTypes = Assembly.GetCallingAssembly().GetTypes().Where(t => !t.Name.Contains("Base") && t.IsClass && t.IsAssignableTo(typeof(INeuron)));
        foreach (Type type in neuronTypes) services.AddScoped(type);
        
        services.AddTransient<IAgentFactory, AgentFactory>();
        services.AddTransient<IGenomeFactory, GenomeFactory>();
        services.AddTransient<INeuronFactory, NeuronFactory>();
        services.AddSingleton<INeuronContext, NeuronContext>();

        services.AddSingleton<ISelection, DefaultSelection>();
        services.AddSingleton<ICrossover, DefaultCrossover>();

        services.AddSingleton(typeof(IFileStorage), _fileStorageServices[options.FileStorage]);
        
        services.AddSingleton(typeof(ITerrainProviderFactory), _terrainProviderFactoryServices[options.TerrainProvider]);

        if (_terrainProviderFactoryServices[options.TerrainProvider] == typeof(DelayedBlockadeTerrainProviderFactory))
        {
            services.AddKeyedSingleton(typeof(ITerrainProviderFactory),"df1",  _terrainProviderFactoryServices[options.DelayedProvider1!]);
            services.AddKeyedSingleton(typeof(ITerrainProviderFactory),"df2", _terrainProviderFactoryServices[options.DelayedProvider2!]);
        }
    }
}