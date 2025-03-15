using System.Security.Cryptography;
using NNPlayground.Core;
using SixLabors.ImageSharp;

namespace NNPlayground;

public interface IWorld
{
    bool Move(IAgent agent, Point point);
}

public enum ExclusionZones
{
    Default,
    Middle
}

public interface IWorldExclusionZones
{
    Rectangle[] GetExclusionZones(Rectangle worldBlock);
}

public class DefaultExclusionZones : IWorldExclusionZones
{
    public Rectangle[] GetExclusionZones(Rectangle worldBlock) => [];
}

public class MiddleExclusionZones : IWorldExclusionZones
{
    Rectangle[] IWorldExclusionZones.GetExclusionZones(Rectangle worldBlock) =>
    [
        new(
            worldBlock.X + worldBlock.Width / 2 - 1,
            worldBlock.Y + worldBlock.Height / 4,
            2,
            worldBlock.Height / 2
        )
    ];
}

public interface IGridObject;

public record Coffee : IGridObject;

public record Socks : IGridObject;

public record GridCell
{
    private List<IGridObject> Objects { get; } = [];

    public void AddObject(IGridObject obj)
    {
        if (Objects.Any(x => x is IAgent)) throw new Exception("occupied");
        Objects.Add(obj);
    }

    public void RemoveObject(IGridObject obj) => Objects.Remove(obj);
    public bool HasAgent => Objects.Any(x => x is IAgent);
    public bool HasCoffee => Objects.Any(x => x is Coffee);
    public bool HasSocks => Objects.Any(x => x is Socks);
    public IAgent GetAgent() => Objects.First(x => x is IAgent) as IAgent ?? throw new ArgumentNullException();
    public Coffee GetCoffee() => Objects.First(x => x is Coffee) as Coffee ?? throw new ArgumentNullException();
    public Socks GetSocks() => Objects.First(x => x is Socks) as Socks ?? throw new ArgumentNullException();
}

public record World(Rectangle WorldBlock, IWorldExclusionZones ExclusionZones) : IWorld
{
    public required Agent[] Agents { get; set; }
    public required Coffee[] Coffee { get; set; }
    public required Socks[] Socks { get; set; }
    private GridCell[,] Grid { get; set; } = new GridCell[WorldBlock.Width, WorldBlock.Height];

    public void DistributeObjects()
    {
        Grid = new GridCell[WorldBlock.Width, WorldBlock.Height];

        Enumerable.Range(0, WorldBlock.Width).ToList().ForEach(i =>
            Enumerable.Range(0, WorldBlock.Height).ToList().ForEach(j =>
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
            (int x, int y) = (RandomNumberGenerator.GetInt32(WorldBlock.Width), RandomNumberGenerator.GetInt32(WorldBlock.Height));
            var point = new Point(x, y);
            if (!Grid[x, y].HasAgent && ExclusionZones.GetExclusionZones(WorldBlock).All(r => !r.Contains(point))) return point;
        }
    }

    //TODO: where am I going to check the coffee? Instead of passing point, should I just call method right, left etc...?
    public bool Move(IAgent agent, Point point)
    {
        if (!WorldBlock.Contains(point) ||ExclusionZones.GetExclusionZones(WorldBlock).Any(r => r.Contains(point))) return false;

        var source = Grid[agent.Position.X, agent.Position.Y];
        var destination = Grid[point.X, point.Y];

        if (destination.HasAgent) return false;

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