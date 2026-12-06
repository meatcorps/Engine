namespace Meatcorps.Engine.Ecs.Components;

public struct EcsUniqueComponent
{
    public readonly string Name; 
    
    public EcsUniqueComponent(string name)
    {
        Name = name;
    }
}