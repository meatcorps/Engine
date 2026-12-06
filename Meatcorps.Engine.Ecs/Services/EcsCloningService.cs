using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsCloningService
{
    private readonly EcsWorld _world;
    private readonly EcsRegistry _registry;
    private EntityCopySameWorld _copyCallSameWorld;
    private EntityCopyOtherWorld _copyCallOtherWorld;
    private TriggerEvents _trigger;
    public event Action<int, int>? OnEntityCloned;

    public EcsCloningService(EcsWorld world)
    {
        _world = world;
        _registry = world.Registry;
        _copyCallSameWorld = new EntityCopySameWorld(_registry);
        _copyCallOtherWorld = new EntityCopyOtherWorld(_registry);
        _trigger = new TriggerEvents(_registry);
    }

    public EcsEntity CloneEntity(ref EcsEntity entity)
    {
        var result = entity.WorldId == _world.Id ? CloneEntityInternalSameWorld(ref entity) : CloneEntityFromOtherWorld(ref entity);
        OnEntityCloned?.Invoke(entity.Id, result.Id);
        
        _trigger.SetTargetEntity(result);
        ValidateEntityForSerializeComponent(result);
        SendEntityCloneEvents(in entity, in result);
        return result;
    }

    internal EcsEntity CloneEntityNoEvents(ref EcsEntity entity)
    {
        var result = entity.WorldId == _world.Id ? CloneEntityInternalSameWorld(ref entity) : CloneEntityFromOtherWorld(ref entity);
        ValidateEntityForSerializeComponent(result);
        return result;
    }

    internal void SendEntityCloneEvents(in EcsEntity originalEntity, in EcsEntity entity)
    {
        entity.World.Registry.TriggerEntityAdded(entity.Id);
        _trigger.SetTargetEntity(entity);
        entity.World.Registry.EntityComponents.GetAllComponents(entity.Id, ref _trigger);
        OnEntityCloned?.Invoke(originalEntity.Id, entity.Id);
    }

    private void ValidateEntityForSerializeComponent(EcsEntity entity)
    {
        if (!EcsComponentRegistry.TryGetComponent<EcsDoNotSerialize>(out var type))
            return;
        var registry = entity.World.Registry.Get<EcsDoNotSerialize>(type);
        registry.Remove(entity.Id);
        entity.World.Registry.EntityComponents.ComponentSparseSet[entity.Id].Unset(type.Index);
    }

    private EcsEntity CloneEntityInternalSameWorld(ref EcsEntity entity)
    {
        var newEntity = new EcsEntity(_world.Id);
        _world.Registry.AddEntityNoEvents(ref newEntity);
        _world.Registry.EntityComponents.RegistryOnOnEntityAdded(newEntity.Id);
        _copyCallSameWorld.SetTargetEntity(entity.Id, newEntity.Id);
        _registry.EntityComponents.GetAllComponents(entity.Id, ref _copyCallSameWorld);
        return newEntity;
    }
    
    private struct TriggerEvents: IGetAllFlagsReturnable
    {
        private readonly EcsRegistry _registry;
        public EcsEntity TargetEntity;
        
        public void SetTargetEntity(EcsEntity targetEntity)
        {
            TargetEntity = targetEntity;
        }

        public TriggerEvents(EcsRegistry registry)
        {
            _registry = registry;
        }
        
        public void NextFlag(int index)
        {
            var type = EcsComponentRegistry.GetComponentUnsafe(index);
            ((IComponentSparseSetInternal)_registry.Get(type)).TriggerOnComponentAdded(TargetEntity.Id);
            TargetEntity.World.Registry.TriggerComponentAdded(TargetEntity.Id, type);
        }
    }
    
    private struct EntityCopySameWorld: IGetAllFlagsReturnable
    {
        private readonly EcsRegistry _registry;
        private int _sourceEntity;
        private int _targetEntity;
        
        public void SetTargetEntity(int sourceEntity, int targetEntity)
        {
            _sourceEntity = sourceEntity;
            _targetEntity = targetEntity;
        }

        public EntityCopySameWorld(EcsRegistry registry)
        {
            _registry = registry;
        }
        
        public void NextFlag(int index)
        {
            var type = EcsComponentRegistry.GetComponentUnsafe(index);
            _registry.Get(type).CopyTo(_sourceEntity, _targetEntity, false);
            _registry.EntityComponents.RegistryOnOnComponentAdded(_targetEntity, type);
        }
    }

    private EcsEntity CloneEntityFromOtherWorld(ref EcsEntity entity)
    {
        var newEntity = new EcsEntity(_world.Id);
        _world.Registry.AddEntityNoEvents(ref newEntity);
        _world.Registry.EntityComponents.RegistryOnOnEntityAdded(newEntity.Id);
        _copyCallOtherWorld.SourceRegistry = entity.World.Registry;
        _copyCallOtherWorld.SetTargetEntity(entity.Id, newEntity.Id);
        _copyCallOtherWorld.SourceRegistry.EntityComponents.GetAllComponents(entity.Id, ref _copyCallOtherWorld);
        return newEntity;
    }
    
    private struct EntityCopyOtherWorld: IGetAllFlagsReturnable
    {
        private readonly EcsRegistry _registry;
        public EcsRegistry? SourceRegistry;
        private int _sourceEntity;
        private int _targetEntity;
        
        public void SetTargetEntity(int sourceEntity, int targetEntity)
        {
            _sourceEntity = sourceEntity;
            _targetEntity = targetEntity;
        }

        public EntityCopyOtherWorld(EcsRegistry registry)
        {
            _registry = registry;
        }
        
        public void NextFlag(int index)
        {
            var type = EcsComponentRegistry.GetComponentUnsafe(index);
            SourceRegistry?.Get(type).CopyTo(_sourceEntity, _targetEntity, _registry, false);
            _registry.EntityComponents.RegistryOnOnComponentAdded(_targetEntity, type);
        }
    }
}