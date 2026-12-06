using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data.Collections;

public struct ComponentAddPack<T>: IComponentPack where T : struct
{
    public T Component;
    public EcsEntity Entity;
    
    public ComponentAddPack(EcsEntity entity, T component)
    {
        Entity = entity;
        Component = component;
    }
    
    public void Place(EcsWorld world)
    {
        Entity.AddComponent(Component);
    }
}


public struct ComponentRemovePack<T>: IComponentPack where T : struct
{
    public EcsEntity Entity;
    
    public ComponentRemovePack(EcsEntity entity)
    {
        Entity = entity;
    }
    
    public void Place(EcsWorld world)
    {
        Entity.RemoveComponent<T>();
    }
}

public interface IComponentPack
{
    void Place(EcsWorld world); 
}