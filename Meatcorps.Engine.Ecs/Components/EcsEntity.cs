using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Components;

public struct EcsEntity
{
    public int Id { get; internal set; }
    public byte WorldId { get; internal set; }

    public EcsEntity(byte worldId, int id = 0)
    {
        Id = id;
        WorldId = worldId;
    }

    public bool Has<T>() where T : struct
    {
        if (!EcsComponentRegistry.TryGetComponent<T>(out var type))
            return false;
        
        return World.Registry.Has(Id, type);
    }

    public T AddComponent<T>(T component) where T : struct
    {
        if (!EcsComponentRegistry.TryGetComponent<T>(out var type))
            type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
     
        World.Registry.Register(Id, type, component);
        return component;
    }

    public ref T GetComponent<T>() where T : struct
    {
        if (!EcsComponentRegistry.TryGetComponent<T>(out var type))
            throw new ArgumentException($"Component {typeof(T)} not registered");
        try
        {
            return ref World.Registry.Get<T>(type)[Id];
        } catch (IndexOutOfRangeException)
        {
            throw new ArgumentException($"Entity {Id} does not have component {typeof(T)}");
        }
    }

    public void RemoveComponent<T>() where T : struct
    {
        if (!EcsComponentRegistry.TryGetComponent<T>(out var type))
            return;
        
        World.Registry.Remove(Id, type);
    }

    public EcsEntity Clone()
    {
        return World.CloningService.CloneEntity(ref this);
    }

    public EcsEntity Clone(EcsWorld otherWorld)
    {
        return otherWorld.CloningService.CloneEntity(ref this);
    }

    public void Remove()
    {
        World.Registry.Remove(Id);
    }
    
    public bool IsAlive => Id != 0 && World != null;
    
    public EcsWorld World => EcsWorldRegistry.Get(WorldId)!; 
}