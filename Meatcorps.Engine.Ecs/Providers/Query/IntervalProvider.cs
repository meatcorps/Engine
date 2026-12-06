using Meatcorps.Engine.Core.Utilities;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class IntervalProvider: IQueryGateProvider, IEntityProvider, IEcsPreUpdate, IDisposable
{
    private readonly EcsWorld _world;
    private FixedTimer _timer;
    
    public IntervalProvider(EcsWorld world, float intervalMs)
    {
        _timer = new FixedTimer(intervalMs);
        _world = world;
        _world.CycleService.Register(this);
    }

    public void ChangeInterval(float intervalMs)
    {
        _timer.ChangeSpeed(intervalMs);
    }
    
    public ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default)
    {
        if (!_timer.Output)
            return default;
        return span;
    }

    public (int[], int) GetEntitiesAsArray((int[], int) array)
    {
        if (!_timer.Output)
            return (Array.Empty<int>(), 0);
        return array;
    }

    public void OnQueryExecuted()
    {
    }

    public void PreUpdate(float deltaTime)
    {
        _timer.Update(deltaTime);
    }

    public void Dispose()
    {
        _world.CycleService.Unregister(this);
    }
}