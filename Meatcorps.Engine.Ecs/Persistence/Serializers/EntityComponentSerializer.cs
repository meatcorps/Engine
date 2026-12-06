using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;

namespace Meatcorps.Engine.Ecs.Persistence.Serializers;

public class EntityComponentSerializer: ISerializeDeserialize
{
    public int Priority => 1;
    
    public void Serialize(EcsWorld world, Stream stream)
    {
        foreach (var entity in world.Registry.Entities.EntitySet)
        {
            if (!world.CanBeSerialized(entity))
                continue;

            MessagePackSerializer.Typeless.Serialize(stream, new EntityDataStart { Id = entity });
            var ent = new EcsEntity(world.Id, entity);
            Console.WriteLine(ent.DebugInfo());
            world.Registry.EntityComponents.ComponentSparseSet[entity].GetAllFlags(id =>
            {
                var type = EcsComponentRegistry.GetComponentUnsafe(id);
                if (world.Registry.Get(type) is IComponentSparseSetInternal componentSparseSet)
                    MessagePackSerializer.Typeless.Serialize(stream, componentSparseSet.GetComponent(entity));
            });
            
            MessagePackSerializer.Typeless.Serialize(stream, new EntityDataStop());
        }
    }
    
    public object Deserialize(EcsWorld world, object obj, object? jobMetaData)
    {
        if (obj is EntityDataStart data)
        {
            var entity = new EcsEntity { Id = data.Id, WorldId = world.Id };
            world.Registry.AddEntityUnsafe(in entity);
            world.Registry.EntityComponents.RegistryOnOnEntityAdded(entity.Id);
            return new EntityDataStart { Id = entity.Id };
        }

        if (obj is EntityDataStop && jobMetaData is EntityDataStart info)
        {
            world.CommandBuffer.CustomAction(new SerializeTriggerEvent(info.Id));
            return new EntityDataStop();
        }

        if (jobMetaData is not EntityDataStart start)
            return jobMetaData;
        
        var componentType = obj.GetType();
        var type = EcsComponentRegistry.GetComponentUnsafe(componentType);
        if (world.Registry.Get(type) is IComponentSparseSetInternal componentSparseSet)
        {
            try
            {
                componentSparseSet.SetComponent(start.Id, obj);
            } 
            catch (Exception e)
            {
                var type2 = EcsComponentRegistry.GetComponentUnsafe(componentType);
                Console.WriteLine($"Error setting component {type} on entity {start.Id}: {e}");
            }

            world.Registry.EntityComponents.RegistryOnOnComponentAdded(start.Id, type);
            world.CommandBuffer.CustomAction(new SerializeTriggerEvent(start.Id, type));
        }
        return jobMetaData;   
    }
}

internal struct SerializeTriggerEvent: IComponentPack
{
    public int EntityId;
    public EcsComponentType? ComponentId;

    public SerializeTriggerEvent(int entityId, EcsComponentType? componentId = null)
    {
        EntityId = entityId;
        ComponentId = componentId;
    }
    
    public void Place(EcsWorld world)
    {
        if (ComponentId is not null)
        {
            if (world.Registry.Get(ComponentId.Value) is IComponentSparseSetInternal componentSparseSet)
                componentSparseSet.TriggerOnComponentAdded(EntityId);
            
            world.Registry.TriggerComponentAdded(EntityId, ComponentId.Value);
            return;
        }

        if (ComponentId is null)
        {
            world.Registry.TriggerEntityAdded(EntityId);
        }
    }
}

public struct EntityDataStart
{
    public int Id;
}
public struct EntityDataStop
{
    public int Id;
}