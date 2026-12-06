using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class RemoveEntityProvider: IEntityProvider, IDisposable
{
    private readonly EcsRegistry _registry;
    private FastUnorderedList<int> _entities = new FastUnorderedList<int>(256, true);
    private FastUnorderedList<int> _entitiesReadyToDispatch = new FastUnorderedList<int>(256, false);

    public RemoveEntityProvider(EcsRegistry registry)
    {
        _registry = registry;
    }
    
    public ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default)
    {
        return _entitiesReadyToDispatch.AsSpan;
    }

    public (int[], int) GetEntitiesAsArray((int[], int) array)
    {
        return (_entitiesReadyToDispatch.ToArray, _entitiesReadyToDispatch.Count);    
    }

    public void RemoveEntity(int entity)
    {
        _entities.Add(entity);
    }

    public void OnQueryExecuted()
    {
        // Nop   
    }

    public void Dispatch()
    {
        foreach (var id in _entitiesReadyToDispatch.AsSpan)
            _registry.Remove(id);
        
        _entitiesReadyToDispatch.Clear();
        
        if (_entities.Count == 0)
            return;
        
        _entitiesReadyToDispatch.EnsureCapacity(_entities.Count);
        _entitiesReadyToDispatch.CopyFrom(_entities);
        _entities.Clear();
    }
    
    public void Dispose()
    {
        _entities.Dispose();
        _entitiesReadyToDispatch.Dispose();
    }
}