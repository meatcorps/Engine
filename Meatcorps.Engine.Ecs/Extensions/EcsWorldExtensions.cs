using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Extensions;

internal static class EcsWorldExtensions_TEMPLATE
{
    public static EcsEntity CreateEntity_TEMPLATE(this EcsWorld world)
    {
        var entity = new EcsEntity();
        entity.WorldId = world.Id;
        world.Registry.AddEntity(ref entity);
        return entity;
    }
    
    //START REPEAT=1-8
    public static EcsEntity CreateEntity_TEMPLATE<T1>(this EcsWorld world, //CHANGEINLINE: T1<>T_X_<>,
        T1 component1 //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
        //END_REPEAT_BLOCK
        ) 
        //REPEAT_BLOCK: 1<>_X_
        where T1 : struct
        //END_REPEAT_BLOCK
    {
        var entity = world.CreateEntity_TEMPLATE();
        //REPEAT_BLOCK: 1<>_X_
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        //END_REPEAT_BLOCK
        return entity;
    }
    //END REPEAT
    
    //START REPEAT=1-8
    public static EcsQuery_TEMPLATE<T1> CreateQuery_TEMPLATE<T1>(this EcsWorld world) //CHANGEINLINE: T1<>T_X_<>,
        //REPEAT_BLOCK: 1<>_X_
        where T1 : struct
        //END_REPEAT_BLOCK
    {
        return new EcsQuery_TEMPLATE<T1>(world); //CHANGEINLINE: T1<>T_X_<>,
    }
    //END REPEAT
}