//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsCommandBuffer : IDisposable
{
    private readonly EcsWorld _world;
    private FastUnorderedList<IComponentPack> _commands;
    private FastUnorderedList<IComponentPack> _commandsRemove;
    private FastUnorderedList<EcsEntity> _destroyCommands;
    private FastUnorderedList<EcsEntity> _cloneCommands;

    public EcsCommandBuffer(EcsWorld world)
    {
        _world = world;
        _commands    = new FastUnorderedList<IComponentPack>(256, true);
        _commandsRemove = new FastUnorderedList<IComponentPack>(256, true);
        _destroyCommands   = new FastUnorderedList<EcsEntity>(256, true);
        _cloneCommands     = new FastUnorderedList<EcsEntity>(256, true);
    }
    
    public void CreateEntity<T1> 
        (T1 component1) 
        where T1 : struct
        => _commands.Add(EntityComponentPack<T1> 
            .Create(new EcsEntity(_world.Id),  component1)); 
    //END REPEAT

    public void CreateEntity<T1,T2> 
        (T1 component1,T2 component2) 
        where T1 : struct
        where T2 : struct
        => _commands.Add(EntityComponentPack<T1,T2> 
            .Create(new EcsEntity(_world.Id),  component1, component2)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3> 
        (T1 component1,T2 component2,T3 component3) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3,T4> 
        (T1 component1,T2 component2,T3 component3,T4 component4) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3,T4> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3, component4)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3,T4,T5> 
        (T1 component1,T2 component2,T3 component3,T4 component4,T5 component5) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3,T4,T5> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3, component4, component5)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3,T4,T5,T6> 
        (T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3,T4,T5,T6> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3, component4, component5, component6)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3,T4,T5,T6,T7> 
        (T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3,T4,T5,T6,T7> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3, component4, component5, component6, component7)); 
    //END REPEAT

    public void CreateEntity<T1,T2,T3,T4,T5,T6,T7,T8> 
        (T1 component1,T2 component2,T3 component3,T4 component4,T5 component5,T6 component6,T7 component7,T8 component8) 
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        where T5 : struct
        where T6 : struct
        where T7 : struct
        where T8 : struct
        => _commands.Add(EntityComponentPack<T1,T2,T3,T4,T5,T6,T7,T8> 
            .Create(new EcsEntity(_world.Id),  component1, component2, component3, component4, component5, component6, component7, component8)); 
    //END REPEAT

    
    public void AddComponent<T>(EcsEntity entity, T component) where T : struct
        => _commands.Add(new ComponentAddPack<T>(entity, component));
    
    public void RemoveComponent<T>(EcsEntity entity) where T : struct
        => _commands.Add(new ComponentRemovePack<T>(entity));

    public void DestroyEntity(EcsEntity entity)
        => _destroyCommands.Add(entity);

    public void CloneEntity(EcsEntity entity)
        => _cloneCommands.Add(entity);

    public void CustomAction<T>(T pack) where T : struct, IComponentPack
    {
        _commands.Add(pack);
    }

    public void CustomActionRemove<T>(T pack) where T : struct, IComponentPack
    {
        _commandsRemove.Add(pack);
    }

    public void Flush()
    {
        foreach (var pack in _commands.AsSpan)
            pack.Place(_world);

        foreach (ref var entity in _cloneCommands.AsSpan)
            entity.Clone(_world);

        foreach (var pack in _commandsRemove.AsSpan)
            pack.Place(_world);
        
        foreach (ref var entity in _destroyCommands.AsSpan)
            entity.Remove();
        

        _commands.Clear();
        _commandsRemove.Clear();
        _cloneCommands.Clear();
        _destroyCommands.Clear();
    }

    public void Dispose()
    {
        _commands.Dispose();
        _commandsRemove.Dispose();
        _destroyCommands.Dispose();
        _cloneCommands.Dispose();
    }
}

public static class EcsCommandBufferExtensions
{
    public static void AddComponentJob<T>(this EcsEntity entity, T component) where T : struct
    {
        entity.World.CommandBuffer.AddComponent<T>(entity, component);
    }
    
    public static void RemoveComponentJob<T>(this EcsEntity entity) where T : struct
    {
        entity.World.CommandBuffer.RemoveComponent<T>(entity);
    }
    
    public static void DestroyEntityJob(this EcsEntity entity)
    {
        entity.World.CommandBuffer.DestroyEntity(entity);
    }

    public static EcsCommandBuffer CommandBuffer(this EcsEntity entity)
    {
        return entity.World.CommandBuffer;
    }
}
