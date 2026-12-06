//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data.Collections;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data.Collections;

public struct EntityComponentPack<T1> : IComponentPack 
    where T1 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1) 
    {
        Entity = entity;
        Component1 = component1;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
    }
    
    public static EntityComponentPack<T1> Create 
        (EcsEntity entity, T1 component1) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1> 
            (entity,  component1); 
    }
    
    public static EntityComponentPack<T1> Create 
        (EcsWorld world, int id, T1 component1) 
    {
        return new EntityComponentPack<T1> 
            (new EcsEntity(world.Id, id),  component1); 
    }

    public static EntityComponentPack<T1> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2> : IComponentPack 
    where T1 : struct
    where T2 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
    }
    
    public static EntityComponentPack<T1,T2> Create 
        (EcsEntity entity, T1 component1,T2 component2) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2> 
            (entity,  component1, component2); 
    }
    
    public static EntityComponentPack<T1,T2> Create 
        (EcsWorld world, int id, T1 component1,T2 component2) 
    {
        return new EntityComponentPack<T1,T2> 
            (new EcsEntity(world.Id, id),  component1, component2); 
    }

    public static EntityComponentPack<T1, T2> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
    }
    
    public static EntityComponentPack<T1,T2,T3> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3> 
            (entity,  component1, component2, component3); 
    }
    
    public static EntityComponentPack<T1,T2,T3> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3) 
    {
        return new EntityComponentPack<T1,T2,T3> 
            (new EcsEntity(world.Id, id),  component1, component2, component3); 
    }

    public static EntityComponentPack<T1, T2, T3> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3,T4> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    public T4 Component4 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3,T4 component4) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
    }
    
    public static EntityComponentPack<T1,T2,T3,T4> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3,T4> 
            (entity,  component1, component2, component3, component4); 
    }
    
    public static EntityComponentPack<T1,T2,T3,T4> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3,T4 component4) 
    {
        return new EntityComponentPack<T1,T2,T3,T4> 
            (new EcsEntity(world.Id, id),  component1, component2, component3, component4); 
    }

    public static EntityComponentPack<T1, T2, T3, T4> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3,T4> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity), world.GetComponentOrDefault<T4>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3,Component4); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3,T4,T5> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
    where T5 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    public T4 Component4 { get; }
    public T5 Component5 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3,T4,T5> 
            (entity,  component1, component2, component3, component4, component5); 
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5> 
            (new EcsEntity(world.Id, id),  component1, component2, component3, component4, component5); 
    }

    public static EntityComponentPack<T1, T2, T3, T4, T5> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity), world.GetComponentOrDefault<T4>(entity), world.GetComponentOrDefault<T5>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3,Component4,Component5); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3,T4,T5,T6> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
    where T5 : struct
    where T6 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    public T4 Component4 { get; }
    public T5 Component5 { get; }
    public T6 Component6 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6> 
            (entity,  component1, component2, component3, component4, component5, component6); 
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6> 
            (new EcsEntity(world.Id, id),  component1, component2, component3, component4, component5, component6); 
    }

    public static EntityComponentPack<T1, T2, T3, T4, T5, T6> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity), world.GetComponentOrDefault<T4>(entity), world.GetComponentOrDefault<T5>(entity), world.GetComponentOrDefault<T6>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3,Component4,Component5,Component6); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
    where T5 : struct
    where T6 : struct
    where T7 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    public T4 Component4 { get; }
    public T5 Component5 { get; }
    public T6 Component6 { get; }
    public T7 Component7 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
        Component7 = component7;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
        Component7 = component7;
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> 
            (entity,  component1, component2, component3, component4, component5, component6, component7); 
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> 
            (new EcsEntity(world.Id, id),  component1, component2, component3, component4, component5, component6, component7); 
    }

    public static EntityComponentPack<T1, T2, T3, T4, T5, T6, T7> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity), world.GetComponentOrDefault<T4>(entity), world.GetComponentOrDefault<T5>(entity), world.GetComponentOrDefault<T6>(entity), world.GetComponentOrDefault<T7>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3,Component4,Component5,Component6,Component7); 
    }
}
//END REPEAT

public struct EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> : IComponentPack 
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
    where T5 : struct
    where T6 : struct
    where T7 : struct
    where T8 : struct
{ 
    public EcsEntity Entity { get; private set; }
    public EcsEntity ExistingEntity { get; }
    public T1 Component1 { get; }
    public T2 Component2 { get; }
    public T3 Component3 { get; }
    public T4 Component4 { get; }
    public T5 Component5 { get; }
    public T6 Component6 { get; }
    public T7 Component7 { get; }
    public T8 Component8 { get; }
    
    private EntityComponentPack(EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8) 
    {
        Entity = entity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
        Component7 = component7;
        Component8 = component8;
    }
    
    private EntityComponentPack(EcsEntity entity, EcsEntity existingEntity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8) 
    {
        Entity = entity;
        ExistingEntity = existingEntity;
        Component1 = component1;
        Component2 = component2;
        Component3 = component3;
        Component4 = component4;
        Component5 = component5;
        Component6 = component6;
        Component7 = component7;
        Component8 = component8;
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> Create 
        (EcsEntity entity, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8) 
    {
        if (entity.World is null)
            throw new InvalidOperationException("Entity must be registered towards a world");
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> 
            (entity,  component1, component2, component3, component4, component5, component6, component7, component8); 
    }
    
    public static EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> Create 
        (EcsWorld world, int id, T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> 
            (new EcsEntity(world.Id, id),  component1, component2, component3, component4, component5, component6, component7, component8); 
    }

    public static EntityComponentPack<T1, T2, T3, T4, T5, T6, T7, T8> 
        FromExisting(EcsWorld world, EcsEntity entity) 
    {
        return new EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> 
            (new EcsEntity(world.Id), entity,  world.GetComponentOrDefault<T1>(entity), world.GetComponentOrDefault<T2>(entity), world.GetComponentOrDefault<T3>(entity), world.GetComponentOrDefault<T4>(entity), world.GetComponentOrDefault<T5>(entity), world.GetComponentOrDefault<T6>(entity), world.GetComponentOrDefault<T7>(entity), world.GetComponentOrDefault<T8>(entity)); 
    }
    
    public void Place(EcsWorld world)
    {
        Entity.World.CreateEntity(Component1,Component2,Component3,Component4,Component5,Component6,Component7,Component8); 
    }
}
//END REPEAT

