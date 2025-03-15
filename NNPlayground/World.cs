using System.Drawing;
using System.Security.Cryptography;
using NNPlayground.Core;

namespace NNPlayground;

public interface IWorld
{
    bool Move(IAgent agent, Point point);
}

public interface IGridObject;

public record Coffee : IGridObject;
public record Socks : IGridObject;

public record GridCell
{
    public List<IGridObject> Objects { get; } = [];
    
    public void AddObject(IGridObject obj) => Objects.Add(obj);
    public void RemoveObject(IGridObject obj) => Objects.Remove(obj);
    public bool HasAgent => Objects.Any(x => x is IAgent);
    public bool HasCoffee => Objects.Any(x => x is Coffee);
    public bool HasSocks => Objects.Any(x => x is Socks);
    public IAgent GetAgent() => Objects.First(x => x is IAgent) as IAgent ?? throw new ArgumentNullException();
    public Coffee GetCoffee() => Objects.First(x => x is Coffee) as Coffee ?? throw new ArgumentNullException();
    public Socks GetSocks() => Objects.First(x => x is Socks) as Socks ?? throw new ArgumentNullException();
}


public record World(int WorldSize) : IWorld
{
    public required Agent[] Agents { get; set; }
    public required Coffee[] Coffee { get; set; }
    public required Socks[] Socks { get; set; }
    
    private GridCell[,] Grid { get; set; } = new GridCell[WorldSize, WorldSize];

    public void DistributeObjects()
    {
        Grid = new GridCell[WorldSize, WorldSize];
        
        Enumerable.Range(0, WorldSize).ToList().ForEach(i => 
            Enumerable.Range(0, WorldSize).ToList().ForEach(j => 
                Grid[i, j] = new GridCell()));
        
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
            Grid[point.X, point.Y].AddObject(coffee);
        }
        
        // Distribute coffee
        foreach (var socks in Socks)
        {
            var point = GetRandomAvailablePosition();
            Grid[point.X, point.Y].AddObject(socks);
        }
    }

    private Point GetRandomAvailablePosition()
    {
        while (true)
        {
            (int x, int y) = (RandomNumberGenerator.GetInt32(WorldSize), RandomNumberGenerator.GetInt32(WorldSize));
            if (!Grid[x, y].HasAgent) return new Point(x, y);
        }
    }

    public bool Move(IAgent agent, Point point)
    {
        if (point.X >= WorldSize || point.Y >= WorldSize || point.X < 0 || point.Y < 0) return false;
        
        var source = Grid[agent.Position.X, agent.Position.Y];
        var destination = Grid[point.X, point.Y];
        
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
        
        agent.Position = point;

        return true;
    }
}