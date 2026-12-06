using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Query;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsEventService : IEcsPreUpdate, IDisposable
{
    private readonly EcsWorld _world;
    private readonly EcsQuery<EcsFireOnceEvent> _cleanupQuery;
    private readonly ComponentSparseSet<EcsAcknowledgeEvent> _ackSparseSet;

    public EcsEventService(EcsWorld world)
    {
        _world = world;
        
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<EcsFireOnceEvent>();
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<EcsAcknowledgeEvent>();
        _world.Registry.Register<EcsFireOnceEvent>(type1);
        _world.Registry.Register<EcsAcknowledgeEvent>(type2);
        
        _cleanupQuery = _world.CreateQuery<EcsFireOnceEvent>();
        _world.CycleService.Register(this);

        _ackSparseSet = _world.Registry.Get<EcsAcknowledgeEvent>(type2);
        _ackSparseSet.OnComponentAdded += AckSparseSetOnOnComponentAdded;
    }

    private void AckSparseSetOnOnComponentAdded(int entityId, EcsComponentType arg2)
    {
        ref var data = ref _ackSparseSet[entityId];
        data.AcknowledgeId = new EcsEntity(_world.Id, entityId);
    }

    public void PreUpdate(float deltaTime)
    {
        _cleanupQuery.Query((ref EcsEntity entity, ref EcsFireOnceEvent evt) =>
        {
            entity.World.CommandBuffer.DestroyEntity(entity);
        });
    }
    
    public void Acknowledge(ref EcsAcknowledgeEvent evt)
    {
        if (!evt.AcknowledgeId.IsAlive)
            return;
        
        _world.CommandBuffer.DestroyEntity(evt.AcknowledgeId);
        evt.AcknowledgeId = default;
    }

    public void Dispose()
    {
        _world.CycleService.Unregister(this);
    }
}

public static class EcsEventServiceExtensions
{
    public static void Acknowledge(this EcsAcknowledgeEvent evt)
    {
        evt.AcknowledgeId.World.EventService?.Acknowledge(ref evt);
    }

    public static EcsQuery<T, EcsFireOnceEvent> QueryEventOnce<T>(this EcsWorld world) where T : struct
    {
        return world.CreateQuery<T, EcsFireOnceEvent>();
    }
    
    public static EcsQuery<T, EcsAcknowledgeEvent> QueryEventAcknowledge<T>(this EcsEntity entity) where T : struct
    {
        return entity.World.CreateQuery<T, EcsAcknowledgeEvent>();
    }
    
    public static void EmitEventOnce<T>(this EcsEntity entity, T component, EcsEntity target = default) where T : struct
    {
        entity.CommandBuffer().CreateEntity(component, new EcsFireOnceEvent
        {
            TargetEntity = target,
            SourceEntity = entity
        });
    }

    public static void EmitEventAcknowledge<T>(this EcsEntity entity, T component, EcsEntity target = default) where T : struct
    {
        entity.CommandBuffer().CreateEntity(component, new EcsAcknowledgeEvent()
        {
            TargetEntity = target,
            SourceEntity = entity
        });
    }

    public static bool HasNamedEvent(this EcsWorld world, string name, bool acknowledge = false, EcsEntity target = default)
    {
        if (world.UniqueEntityService is null)
            throw new Exception("UniqueEntityService is not registered in the world");
        
        if (target.IsAlive)
            name = $"{name}__{target.Id}__";
        
        var entity = world.UniqueEntityService.GetEntity(name);
        
        if (acknowledge && entity.Has<EcsAcknowledgeEvent>())
            entity.GetComponent<EcsAcknowledgeEvent>().Acknowledge();
        
        return entity.IsAlive;
    }

    public static EcsEntity GetNamedEventEntityUnsafe(this EcsWorld world, string name, EcsEntity target = default)
    {
        if (target.IsAlive)
            name = $"{name}__{target.Id}__";
        
        return world.UniqueEntityService!.GetEntity(name);
    }
    
    public static void EmitEventByNameOnce(this EcsEntity entity, string name, EcsEntity target = default)
    {
        if (entity.World.UniqueEntityService is null)
            throw new Exception("UniqueEntityService is not registered in the world");
        
        if (target.IsAlive)
            name = $"{name}__{target.Id}__";
        
        if (entity.World.UniqueEntityService.GetEntity(name).IsAlive)
            return;
        
        entity.CommandBuffer().CreateEntity(new EcsUniqueComponent(name), new EcsFireOnceEvent
        {
            TargetEntity = target,
            SourceEntity = entity
        });
    }

    public static void EmitGlobalEventByNameAcknowledge(this EcsEntity entity, string name, EcsEntity target = default)
    {
        if (entity.World.UniqueEntityService is null)
            throw new Exception("UniqueEntityService is not registered in the world");
        
        if (target.IsAlive)
            name = $"{name}__{target.Id}__";
        
        if (entity.World.UniqueEntityService.GetEntity(name).IsAlive)
            return;
        
        entity.CommandBuffer().CreateEntity(new EcsUniqueComponent(name), new EcsAcknowledgeEvent()
        {
            TargetEntity = target,
            SourceEntity = entity
        });
    }
}