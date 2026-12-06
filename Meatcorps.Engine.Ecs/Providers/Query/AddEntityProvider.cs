using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class AddEntityProvider: IEntityProvider, IDisposable
{
    private FastUnorderedList<int> _entities = new FastUnorderedList<int>(256, true);
    private FastUnorderedList<int> _entitiesReadyToDispatch = new FastUnorderedList<int>(256, false);

    public AddEntityProvider(EcsWorld world)
    {
        
    }
    
    public ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default)
    {
        return _entitiesReadyToDispatch.AsSpan;
    }

    public (int[], int) GetEntitiesAsArray((int[], int) array)
    {
        return (_entitiesReadyToDispatch.ToArray, _entitiesReadyToDispatch.Count);
    }
    
    public void AddEntity(int entity)
    {
        _entities.Add(entity);
    }

    public void OnQueryExecuted()
    {
        // Nop   
    }

    public void Dispatch()
    {
        if (_entities.Count == 0)
        {
            _entitiesReadyToDispatch.Clear();
            return;
        }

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