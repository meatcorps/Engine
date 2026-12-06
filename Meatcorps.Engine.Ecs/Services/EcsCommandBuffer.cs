using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;

namespace Meatcorps.Engine.Ecs.Services;

internal class EcsCommandBuffer_TEMPLATE : IDisposable
{
    private readonly EcsWorld _world;
    private FastUnorderedList<IComponentPack> _commands;
    private FastUnorderedList<IComponentPack> _commandsRemove;
    private FastUnorderedList<EcsEntity> _destroyCommands;
    private FastUnorderedList<EcsEntity> _cloneCommands;

    public EcsCommandBuffer_TEMPLATE(EcsWorld world)
    {
        _world = world;
        _commands    = new FastUnorderedList<IComponentPack>(256, true);
        _commandsRemove = new FastUnorderedList<IComponentPack>(256, true);
        _destroyCommands   = new FastUnorderedList<EcsEntity>(256, true);
        _cloneCommands     = new FastUnorderedList<EcsEntity>(256, true);
    }
    
    //START REPEAT=1-8
    public void CreateEntity<T1> //CHANGEINLINE: T1<>T_X_<>,
        (T1 component1) //CHANGEINLINE: T1 component1<>T_X_ component_X_<>,
        //REPEAT_BLOCK: 1<>_X_
        where T1 : struct
        //END_REPEAT_BLOCK
        => _commands.Add(EntityComponentPack<T1> //CHANGEINLINE: T1<>T_X_<>,
            .Create(new EcsEntity(_world.Id), component1)); //CHANGEINLINE: component1<> component_X_<>,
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

internal static class EcsCommandBufferExtensions_TEMPLATE
{
    public static void AddComponentJob_TEMPLATE<T>(this EcsEntity entity, T component) where T : struct
    {
        entity.World.CommandBuffer.AddComponent<T>(entity, component);
    }
    
    public static void RemoveComponentJob_TEMPLATE<T>(this EcsEntity entity) where T : struct
    {
        entity.World.CommandBuffer.RemoveComponent<T>(entity);
    }
    
    public static void DestroyEntityJob_TEMPLATE(this EcsEntity entity)
    {
        entity.World.CommandBuffer.DestroyEntity(entity);
    }

    public static EcsCommandBuffer CommandBuffer_TEMPLATE(this EcsEntity entity)
    {
        return entity.World.CommandBuffer;
    }
}