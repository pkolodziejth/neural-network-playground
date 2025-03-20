using System.Drawing;
using NNPlayground.Core.Environment;
using NNPlayground.Core.Objects;
using UnityEngine;

namespace NNPlayground.Core.Neurons.Output;

public class MVl : OutputNeuronBase
{
    protected override void Fire(IWorld world, IAgent agent) => 
        world.Move(agent, new Vector2Int { x = agent.Position.x - 1, y = agent.Position.y });
}