namespace Meatcorps.Engine.Ecs.Components;

public struct EcsNameComponent
{
    public readonly string Name;
    
    public EcsNameComponent(string name)
    {
        Name = name;
    }

    public EcsNameComponent()
    {
        Name = string.Empty;
    }
}