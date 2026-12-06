//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Extensions;

public static class EcsWorldExtensions
{
    public static EcsEntity CreateEntity(this EcsWorld world)
    {
        var entity = new EcsEntity();
        entity.WorldId = world.Id;
        world.Registry.AddEntity(ref entity);
        return entity;
    }
    
    public static EcsEntity CreateEntity<T1>(this EcsWorld world, 
        T1 component1 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2>(this EcsWorld world, 
        T1 component1,T2 component2 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3,T4>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3,T4 component4 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        world.Registry.Register(entity.Id, type4, component4);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3,T4,T5>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3,T4 component4,T5 component5 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        world.Registry.Register(entity.Id, type4, component4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        world.Registry.Register(entity.Id, type5, component5);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3,T4,T5,T6>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        world.Registry.Register(entity.Id, type4, component4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        world.Registry.Register(entity.Id, type5, component5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        world.Registry.Register(entity.Id, type6, component6);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3,T4,T5,T6,T7>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        world.Registry.Register(entity.Id, type4, component4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        world.Registry.Register(entity.Id, type5, component5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        world.Registry.Register(entity.Id, type6, component6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        world.Registry.Register(entity.Id, type7, component7);
        return entity;
    }
    //END REPEAT

    public static EcsEntity CreateEntity<T1,T2,T3,T4,T5,T6,T7,T8>(this EcsWorld world, 
        T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8 
        //END_REPEAT_BLOCK
        ) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
        where T8 : struct
    {
        var entity = world.CreateEntity();
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        world.Registry.Register(entity.Id, type1, component1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        world.Registry.Register(entity.Id, type2, component2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        world.Registry.Register(entity.Id, type3, component3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        world.Registry.Register(entity.Id, type4, component4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        world.Registry.Register(entity.Id, type5, component5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        world.Registry.Register(entity.Id, type6, component6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        world.Registry.Register(entity.Id, type7, component7);
        var type8 = EcsComponentRegistry.GetOrRegisterComponentType<T8>();
        world.Registry.Register(entity.Id, type8, component8);
        return entity;
    }
    //END REPEAT

    
    public static EcsQuery<T1> CreateQuery<T1>(this EcsWorld world) 
        where T1 : struct
    {
        return new EcsQuery<T1>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2> CreateQuery<T1,T2>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
    {
        return new EcsQuery<T1,T2>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3> CreateQuery<T1,T2,T3>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        return new EcsQuery<T1,T2,T3>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3,T4> CreateQuery<T1,T2,T3,T4>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
    {
        return new EcsQuery<T1,T2,T3,T4>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3,T4,T5> CreateQuery<T1,T2,T3,T4,T5>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
    {
        return new EcsQuery<T1,T2,T3,T4,T5>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3,T4,T5,T6> CreateQuery<T1,T2,T3,T4,T5,T6>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
    {
        return new EcsQuery<T1,T2,T3,T4,T5,T6>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3,T4,T5,T6,T7> CreateQuery<T1,T2,T3,T4,T5,T6,T7>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
    {
        return new EcsQuery<T1,T2,T3,T4,T5,T6,T7>(world); 
    }
    //END REPEAT

    public static EcsQuery<T1,T2,T3,T4,T5,T6,T7,T8> CreateQuery<T1,T2,T3,T4,T5,T6,T7,T8>(this EcsWorld world) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
        where T8 : struct
    {
        return new EcsQuery<T1,T2,T3,T4,T5,T6,T7,T8>(world); 
    }
    //END REPEAT

}
