using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class TriggerProvider: IQueryGateProvider, IEntityProvider, IDisposable
{
    private bool _trigger;
    private readonly List<Action> _unsubscribers = new();

    public void Trigger()
    {
        _trigger = true;
    }

    public TriggerProvider TriggerOnComponentAdded<T>(EcsWorld world) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        var sparseSet = world.Registry.Get<T>(type);

        void Handler(int entityId, EcsComponentType componentType)
        {
            _trigger = true;
        }

        sparseSet.OnComponentAdded += Handler;
        _unsubscribers.Add(() => sparseSet.OnComponentAdded -= Handler);

        return this;
    }
    
    public TriggerProvider TriggerOnComponentRemoved<T>(EcsWorld world) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        var sparseSet = world.Registry.Get<T>(type);

        void Handler(int entityId, EcsComponentType componentType)
        {
            _trigger = true;
        }

        sparseSet.OnComponentRemoved += Handler;
        _unsubscribers.Add(() => sparseSet.OnComponentRemoved -= Handler);

        return this;
    }

    public ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default)
    {
        if (!_trigger)
            return default;
        return span;
    }

    public (int[], int) GetEntitiesAsArray((int[], int) array)
    {
        if (!_trigger)
            return (Array.Empty<int>(), 0);
        return array;
    }

    public void OnQueryExecuted()
    {
        _trigger = false;
    }

    public void Dispose()
    {
        foreach (var unsubscribe in _unsubscribers)
            unsubscribe();
        _unsubscribers.Clear();
    }
}