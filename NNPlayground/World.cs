using System.Drawing;
using System.Security.Cryptography;
using NNPlayground.Core;

namespace NNPlayground;

public interface IWorld
{
    IAgent?[,] Grid { get; }
}

public record World(int WorldSize) : IWorld
{
    public required Agent[] Agents { get; set; }
    public IAgent?[,] Grid { get; set; } = new IAgent?[WorldSize, WorldSize];

    public void DistributeAgents()
    {
        Grid = new IAgent?[WorldSize, WorldSize];

        foreach (var agent in Agents)
        {
            var point = GetRandomAvailablePosition();
            Grid[point.X, point.Y] = agent;
            agent.Position = point;
        }
    }

    private Point GetRandomAvailablePosition()
    {
        while (true)
        {
            (int x, int y) = (RandomNumberGenerator.GetInt32(WorldSize), RandomNumberGenerator.GetInt32(WorldSize));
            if (Grid[x, y] == null) return new Point(x, y);
        }
    }
}