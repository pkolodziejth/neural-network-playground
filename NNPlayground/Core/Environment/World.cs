using System.Security.Cryptography;
using NNPlayground.Core.Objects;
using SixLabors.ImageSharp;
using UnityEngine;

namespace NNPlayground.Core.Environment;

public record World(SimulationContext SimulationContext, Rectangle WorldBlock, WorldTerrain[] Terrain) : IWorld
{
    public required Agent[] Agents { get; set; }
    public required Coffee[] Coffee { get; set; }
    public required Socks[] Socks { get; set; }
    private GridCell[,] Grid { get; set; } = new GridCell[WorldBlock.Width, WorldBlock.Height];
    
    public void DistributeObjects()
    {
        Grid = new GridCell[WorldBlock.Width, WorldBlock.Height];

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

        // Distribute coffee
        foreach (var coffee in Coffee)
        {
            var point = GetRandomAvailablePosition();
            Grid[point.x, point.y].AddObject(coffee);
        }

        // Distribute coffee
        foreach (var socks in Socks)
        {
            var point = GetRandomAvailablePosition();
            Grid[point.x, point.y].AddObject(socks);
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
        if (!WorldBlock.Contains(dest.x, dest.y) || Terrain.Any(t => t.Boundary.Contains(new Point(dest.x, dest.y)) && t.Restriction == RestrictionType.Blocked))
        {
            return false;
        }

        var source = Grid[agent.Position.x, agent.Position.y];
        var destination = Grid[dest.x, dest.y];
        
        if (destination.HasAgent) return false;

        if (agent.HasCoffee && SimulationContext.CurrentCycle > SimulationContext.CoffeeCyclesLimit) return false;

        source.RemoveObject(agent);
        destination.AddObject(agent);

        if (destination.HasCoffee)
        {
            var coffee = destination.GetCoffee();
            destination.RemoveObject(coffee);
            agent.HasCoffee = true;
        }

        if (destination.HasSocks)
        {
            var socks = destination.GetSocks();
            destination.RemoveObject(socks);
            agent.HasCoffee = true;
        }

        agent.Position = dest;

        return true;
    }
}