using System.Security.Cryptography;
using NNPlayground.Core.Environment.Terrain;
using NNPlayground.Core.Environment.Terrain.Factories;
using NNPlayground.Core.Objects;
using SixLabors.ImageSharp;
using UnityEngine;

namespace NNPlayground.Core.Environment;

public record World : IWorld
{
    public SimulationContext SimulationContext { get; }
    public Rectangle WorldBlock { get; }
    public WorldTerrain[] Terrain { get; private set; }
    
    public required Agent[] Agents { get; set; }
    
    private GridCell[,] Grid { get; }
 
    private readonly IWorldTerrainProvider _terrainProvider;

    public World(SimulationContext simulationContext, Rectangle worldBlock, ITerrainProviderFactory terrainProviderFactory)
    {
        SimulationContext = simulationContext;
        WorldBlock = worldBlock;
        Grid = new GridCell[WorldBlock.Width, WorldBlock.Height];
        
        _terrainProvider = terrainProviderFactory.CreateTerrainProvider(this);
    }
    
    public void DistributeObjects()
    {
        Terrain = _terrainProvider.GetWorldTerrain();
        
        for (int x = 0; x < WorldBlock.Width; x++)
        {
            for (int y = 0; y < WorldBlock.Height; y++)
            {
                var restrictions = Terrain.Where(t => t.Boundary.Contains(new Point(x, y))).Select(t => t.Restriction).DefaultIfEmpty(RestrictionType.None).Aggregate((r, a) => a | r);
                Grid[x, y] = new GridCell(restrictions);
            }
        }
        
        // Distribute agents
        foreach (var agent in Agents)
        {
            var point = GetRandomAvailablePosition();
            agent.Position = point;
            Move(agent, point);
        }
    }

    private Vector2Int GetRandomAvailablePosition()
    {
        while (true)
        {
            (int x, int y) = (
                RandomNumberGenerator.GetInt32(WorldBlock.Width), 
                RandomNumberGenerator.GetInt32(WorldBlock.Height));
            if (
                !Grid[x, y].HasAgent &&
                Terrain.All(t => !t.Boundary.Contains(new Point(x,y)) || t.Restriction != RestrictionType.Blocked))
            {
                return new Vector2Int(x, y);
            }
        }
    }
    
    public bool Move(IAgent agent, Vector2Int dest)
    {
        if (!WorldBlock.Contains(dest.x, dest.y))
        {
            return false;
        }

        foreach (var terrain in Terrain)
        {
            if (terrain.Boundary.Contains(new Point(dest.x, dest.y)) && terrain.Restriction == RestrictionType.Blocked)
            {
                return false;
            }
        }
        
        var source = Grid[agent.Position.x, agent.Position.y];
        var destination = Grid[dest.x, dest.y];
        
        if (destination.HasAgent) return false;
        
        source.RemoveObject(agent);
        destination.AddObject(agent);

        agent.Position = dest;

        return true;
    }
}