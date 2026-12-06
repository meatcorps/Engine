using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Extensions;

public static class ComponentExtensions
{
    public static string GetName(this EcsEntity entity)
    {
        if (entity.Has<EcsNameComponent>())
            return entity.GetComponent<EcsNameComponent>().Name;
        
        if (entity.Has<EcsUniqueComponent>())
            return entity.GetComponent<EcsUniqueComponent>().Name;
        
        if (entity.Has<EcsPrefabComponent>())
            return entity.GetComponent<EcsPrefabComponent>().Name;
        
        return $"Entity {entity.Id}";
    }
    
    public static ComponentSparseSet<T> GetSparseSet<T>(this EcsWorld world) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        world.Registry.Register<T>(type);
        return world.Registry.Get<T>(type);
    }
}