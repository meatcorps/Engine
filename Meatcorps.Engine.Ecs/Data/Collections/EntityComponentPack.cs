using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data.Collections;

//START REPEAT=1-8
internal struct EntityComponentPack_TEMPLATE<T1> : IComponentPack //CHANGEINLINE: T1<>T_X_<>,
    //REPEAT_BLOCK: 1<>_X_
    where T1 : struct
    //END_REPEAT_BLOCK
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    //REPEAT_BLOCK: 1<>_X_
    public T1 Component1 { get; }
    //END_REPEAT_BLOCK
    
    private EntityComponentPack_TEMPLATE(EcsEntity entity, T1 component1) //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
    {
        Entity = entity;
        //REPEAT_BLOCK: 1<>_X_
        Component1 = component1;
        //END_REPEAT_BLOCK
    }
    
    private EntityComponentPack_TEMPLATE(EcsEntity entity, EcsEntity existingEntity, T1 component1) //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        //REPEAT_BLOCK: 1<>_X_
        Component1 = component1;
        //END_REPEAT_BLOCK
    }
    
    public static EntityComponentPack_TEMPLATE<T1> Create //CHANGEINLINE: T1<>T_X_<>,
        (EcsEntity entity, T1 component1) //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack_TEMPLATE<T1> //CHANGEINLINE: T1<>T_X_<>,
            (entity, component1); //CHANGEINLINE: component1<> component_X_<>,
    }
    
    public static EntityComponentPack_TEMPLATE<T1> Create //CHANGEINLINE: T1<>T_X_<>,
        (EcsWorld world, int id, T1 component1) //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
    {
        return new EntityComponentPack_TEMPLATE<T1> //CHANGEINLINE: T1<>T_X_<>,
            (new EcsEntity(world.Id, id), component1); //CHANGEINLINE: component1<> component_X_<>,
    }

    public static EntityComponentPack_TEMPLATE<T1> //CHANGEINLINE: T1<>T_X_<>, 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack_TEMPLATE<T1> //CHANGEINLINE: T1<>T_X_<>,
            (new EcsEntity(world.Id), entity, world.GetComponentOrDefault<T1>(entity)); //CHANGEINLINE: world.GetComponentOrDefault<T1>(entity)<> world.GetComponentOrDefault<T_X_>(entity)<>,
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity_TEMPLATE(Component1); //CHANGEINLINE: Component1<>Component_X_<>,
    }
}
//END REPEAT