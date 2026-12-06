using System.Numerics;

namespace Meatcorps.Engine.Ecs.Components;

public struct EcsTransformComponent
{
    public Vector2 Position;
    public Vector2 Size;
    public float RotationDegrees;
    
    public EcsTransformComponent(Vector2 position, Vector2 size)
    {
        Position = position;
        Size = size;
    }
}